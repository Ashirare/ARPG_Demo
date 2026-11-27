using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;

namespace FrameEventTools
{
    internal static class FrameEventXlsxReader
    {
        private static readonly XNamespace MainNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace RelationshipNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        public static List<FrameEventRow> Read(string path, out List<string> warnings)
        {
            warnings = new List<string>();
            if (!string.Equals(Path.GetExtension(path), ".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("仅支持 .xlsx 文件。请先将工作簿另存为 .xlsx 格式。");

            using (FileStream file = File.OpenRead(path))
            using (ZipArchive archive = new ZipArchive(file, ZipArchiveMode.Read))
            {
                List<string> sharedStrings = ReadSharedStrings(archive);
                XDocument workbook = LoadXml(archive, "xl/workbook.xml");
                XDocument relationships = LoadXml(archive, "xl/_rels/workbook.xml.rels");

                XElement firstSheet = workbook.Root
                    .Element(MainNamespace + "sheets")
                    .Elements(MainNamespace + "sheet")
                    .FirstOrDefault();
                if (firstSheet == null)
                    throw new InvalidDataException("工作簿中没有工作表。");

                string relationshipId = (string)firstSheet.Attribute(RelationshipNamespace + "id");
                XElement relationship = relationships.Root
                    .Elements()
                    .FirstOrDefault(item => string.Equals((string)item.Attribute("Id"), relationshipId, StringComparison.Ordinal));
                if (relationship == null)
                    throw new InvalidDataException("无法解析工作簿中的第一个工作表。");

                string worksheetPath = ResolveWorksheetPath((string)relationship.Attribute("Target"));
                XDocument worksheet = LoadXml(archive, worksheetPath);
                List<XElement> rows = worksheet.Root
                    .Element(MainNamespace + "sheetData")
                    .Elements(MainNamespace + "row")
                    .ToList();
                if (rows.Count == 0)
                    throw new InvalidDataException("第一个工作表为空。");

                Dictionary<int, string> headers = ReadCells(rows[0], sharedStrings);
                string[] requiredHeaders = { "名称", "事件名", "帧数", "参数string", "参数int", "参数float" };
                for (int column = 0; column < requiredHeaders.Length; column++)
                {
                    string actual = Cell(headers, column).Trim();
                    StringComparison comparison = column >= 3 ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                    if (!string.Equals(actual, requiredHeaders[column], comparison))
                        throw new InvalidDataException("表头不匹配。第一行应为：名称、事件名、帧数、参数string、参数int、参数float。");
                }

                List<FrameEventRow> result = new List<FrameEventRow>();
                for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
                {
                    XElement rowElement = rows[rowIndex];
                    Dictionary<int, string> cells = ReadCells(rowElement, sharedStrings);
                    if (cells.Values.All(string.IsNullOrWhiteSpace))
                        continue;

                    int excelRow = ParseRowNumber((string)rowElement.Attribute("r"), rowIndex + 1);
                    FrameEventRow row = new FrameEventRow
                    {
                        ExcelRow = excelRow,
                        AnimationName = Cell(cells, 0).Trim(),
                        EventName = Cell(cells, 1).Trim(),
                        FrameText = Cell(cells, 2).Trim(),
                        StringParameter = Cell(cells, 3),
                        IntParameter = Cell(cells, 4).Trim(),
                        FloatParameter = Cell(cells, 5).Trim()
                    };
                    if (string.IsNullOrWhiteSpace(row.AnimationName))
                        warnings.Add("Excel 第 " + excelRow.ToString(CultureInfo.InvariantCulture) + " 行名称为空，应用时会跳过该行。");
                    result.Add(row);
                }
                return result;
            }
        }

        private static List<string> ReadSharedStrings(ZipArchive archive)
        {
            ZipArchiveEntry entry = archive.GetEntry("xl/sharedStrings.xml");
            if (entry == null)
                return new List<string>();

            XDocument document = LoadXml(entry);
            return document.Root.Elements(MainNamespace + "si")
                .Select(item => string.Concat(item.Descendants(MainNamespace + "t").Select(text => text.Value)))
                .ToList();
        }

        private static Dictionary<int, string> ReadCells(XElement row, List<string> sharedStrings)
        {
            Dictionary<int, string> cells = new Dictionary<int, string>();
            foreach (XElement cell in row.Elements(MainNamespace + "c"))
            {
                string reference = (string)cell.Attribute("r");
                int column = ColumnIndex(reference);
                string type = (string)cell.Attribute("t");
                string value;

                if (string.Equals(type, "inlineStr", StringComparison.Ordinal))
                {
                    XElement inlineString = cell.Element(MainNamespace + "is");
                    value = inlineString == null
                        ? string.Empty
                        : string.Concat(inlineString.Descendants(MainNamespace + "t").Select(text => text.Value));
                }
                else
                {
                    XElement valueElement = cell.Element(MainNamespace + "v");
                    value = valueElement == null ? string.Empty : valueElement.Value;
                    if (string.Equals(type, "s", StringComparison.Ordinal))
                    {
                        int sharedIndex;
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out sharedIndex)
                            && sharedIndex >= 0 && sharedIndex < sharedStrings.Count)
                            value = sharedStrings[sharedIndex];
                        else
                            value = string.Empty;
                    }
                }
                cells[column] = value;
            }
            return cells;
        }

        private static string Cell(Dictionary<int, string> cells, int column)
        {
            string value;
            return cells.TryGetValue(column, out value) ? value : string.Empty;
        }

        private static int ColumnIndex(string cellReference)
        {
            int result = 0;
            foreach (char character in cellReference)
            {
                if (character < 'A' || character > 'Z')
                    break;
                result = result * 26 + (character - 'A' + 1);
            }
            return Math.Max(0, result - 1);
        }

        private static int ParseRowNumber(string value, int fallback)
        {
            int result;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : fallback;
        }

        private static string ResolveWorksheetPath(string target)
        {
            if (string.IsNullOrEmpty(target))
                throw new InvalidDataException("工作表路径为空。");

            string normalized = target.Replace('\\', '/');
            if (normalized.StartsWith("/", StringComparison.Ordinal))
                normalized = normalized.Substring(1);
            else if (!normalized.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                normalized = "xl/" + normalized;

            List<string> parts = new List<string>();
            foreach (string part in normalized.Split('/'))
            {
                if (part == "..")
                {
                    if (parts.Count > 0)
                        parts.RemoveAt(parts.Count - 1);
                }
                else if (part != "." && part.Length > 0)
                {
                    parts.Add(part);
                }
            }
            return string.Join("/", parts.ToArray());
        }

        private static XDocument LoadXml(ZipArchive archive, string path)
        {
            ZipArchiveEntry entry = archive.GetEntry(path);
            if (entry == null)
                throw new InvalidDataException("工作簿缺少文件：" + path);
            return LoadXml(entry);
        }

        private static XDocument LoadXml(ZipArchiveEntry entry)
        {
            using (Stream stream = entry.Open())
                return XDocument.Load(stream);
        }
    }
}
