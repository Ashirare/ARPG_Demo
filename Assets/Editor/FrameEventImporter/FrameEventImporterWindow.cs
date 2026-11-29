using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FrameEventTools
{
    [Serializable]
    internal sealed class FrameEventRow
    {
        public int ExcelRow;
        public string AnimationName;
        public string EventName;
        public string FrameText;
        public string StringParameter;
        public string IntParameter;
        public string FloatParameter;
    }

    [Serializable]
    internal sealed class FrameEventTable
    {
        public string SourcePath;
        public string DisplayName;
        public string RootFolder = "Assets";
        public List<FrameEventRow> Rows = new List<FrameEventRow>();
        public List<string> ImportWarnings = new List<string>();
    }

    internal sealed class FrameEventApplyReport
    {
        public int ChangedAssetCount;
        public int AddedEventCount;
        public int ErrorCount;
        public readonly List<string> Messages = new List<string>();
    }

    public sealed class FrameEventImporterWindow : EditorWindow
    {
        private const string LastWorkbookDirectoryKey = "FrameEventTools.LastWorkbookDirectory";
        private const string LastAnimationRootKey = "FrameEventTools.LastAnimationRoot";

        [SerializeField] private List<FrameEventTable> tables = new List<FrameEventTable>();
        [SerializeField] private Vector2 tableScroll;
        [SerializeField] private Vector2 resultScroll;
        [SerializeField] private List<string> resultMessages = new List<string>();
        [SerializeField] private List<string> importMessages = new List<string>();
        [SerializeField] private string resultSummary = "尚未应用。";

        [MenuItem("Tools/Frame Event Importer")]
        private static void OpenWindow()
        {
            FrameEventImporterWindow window = GetWindow<FrameEventImporterWindow>();
            window.titleContent = new GUIContent("帧事件导入");
            window.minSize = new Vector2(560f, 420f);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("批量导入 Excel 帧事件", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("支持 .xlsx。每个表格单独指定搜索起点，应用时会替换匹配动画的现有事件。", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("添加 Excel", GUILayout.Height(28f)))
                    AddSingleWorkbook();
                if (GUILayout.Button("批量导入文件夹中的 Excel", GUILayout.Height(28f)))
                    AddWorkbookFolder();
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("已导入表格", EditorStyles.boldLabel);
            DrawTables();

            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = tables != null && tables.Count > 0;
                if (GUILayout.Button("应用", GUILayout.Height(32f)))
                    ApplyTables();
                GUI.enabled = true;
                if (GUILayout.Button("清空列表", GUILayout.Width(90f), GUILayout.Height(32f)))
                {
                    tables.Clear();
                    resultMessages.Clear();
                    importMessages.Clear();
                    resultSummary = "列表已清空。";
                }
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("处理结果", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(resultSummary, MessageType.Info);
            DrawResults();
        }

        private void DrawTables()
        {
            if (tables == null || tables.Count == 0)
            {
                EditorGUILayout.HelpBox("添加一个或多个 .xlsx 文件，或选择包含 .xlsx 文件的文件夹。", MessageType.None);
                return;
            }

            float height = Mathf.Clamp(position.height * 0.32f, 120f, 250f);
            tableScroll = EditorGUILayout.BeginScrollView(tableScroll, GUILayout.Height(height));
            for (int i = 0; i < tables.Count; i++)
            {
                FrameEventTable table = tables[i];
                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    if (GUILayout.Button("选择起点文件夹", GUILayout.Width(112f), GUILayout.Height(32f)))
                        SelectRootFolder(table);

                    using (new EditorGUILayout.VerticalScope())
                    {
                        EditorGUILayout.LabelField(table.DisplayName, EditorStyles.boldLabel);
                        EditorGUILayout.LabelField("起点：" + table.RootFolder + "    事件行：" + (table.Rows == null ? 0 : table.Rows.Count), EditorStyles.miniLabel);
                    }

                    if (GUILayout.Button("移除", GUILayout.Width(48f)))
                    {
                        tables.RemoveAt(i);
                        GUIUtility.ExitGUI();
                    }
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void DrawResults()
        {
            List<string> allMessages = new List<string>();
            if (importMessages != null)
                allMessages.AddRange(importMessages);
            if (resultMessages != null)
                allMessages.AddRange(resultMessages);
            if (allMessages.Count == 0)
                return;

            resultScroll = EditorGUILayout.BeginScrollView(resultScroll, GUILayout.MinHeight(100f), GUILayout.ExpandHeight(true));
            foreach (string message in allMessages)
                EditorGUILayout.SelectableLabel(message, EditorStyles.wordWrappedLabel, GUILayout.MinHeight(EditorGUIUtility.singleLineHeight));
            EditorGUILayout.EndScrollView();
        }

        private void AddSingleWorkbook()
        {
            importMessages.Clear();
            string path = EditorUtility.OpenFilePanel("选择帧事件 Excel", GetRememberedWorkbookDirectory(), "xlsx");
            if (!string.IsNullOrEmpty(path))
            {
                EditorPrefs.SetString(LastWorkbookDirectoryKey, Path.GetDirectoryName(Path.GetFullPath(path)));
                bool imported = ImportWorkbook(path);
                if (imported)
                    resultSummary = "已导入 1 张表格。";
                else if (importMessages.Count == 0)
                    resultSummary = "该表格已在列表中。";
            }
        }

        private void AddWorkbookFolder()
        {
            importMessages.Clear();
            string folder = EditorUtility.OpenFolderPanel("选择包含 Excel 的文件夹", GetRememberedWorkbookDirectory(), string.Empty);
            if (string.IsNullOrEmpty(folder))
                return;

            EditorPrefs.SetString(LastWorkbookDirectoryKey, Path.GetFullPath(folder));

            string[] files;
            try
            {
                files = Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
                    .Where(path => string.Equals(Path.GetExtension(path), ".xlsx", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
            catch (Exception exception)
            {
                importMessages.Add("[错误] 扫描文件夹失败：" + exception.Message);
                resultSummary = "文件夹扫描失败。";
                return;
            }

            if (files.Length == 0)
            {
                importMessages.Add("[提示] 所选文件夹及其子文件夹中没有 .xlsx 文件。");
                resultSummary = "未导入新表格。";
                return;
            }

            int imported = 0;
            foreach (string file in files)
            {
                if (ImportWorkbook(file))
                    imported++;
            }
            int failures = importMessages.Count(message => message.StartsWith("[导入失败]", StringComparison.Ordinal));
            resultSummary = "批量导入完成：新增 " + imported + " 张表格，共发现 " + files.Length + " 个 .xlsx 文件，导入失败 " + failures + " 个。";
        }

        private bool ImportWorkbook(string path)
        {
            string fullPath = Path.GetFullPath(path);
            if (tables.Any(item => string.Equals(Path.GetFullPath(item.SourcePath), fullPath, StringComparison.OrdinalIgnoreCase)))
                return false;

            try
            {
                List<string> warnings;
                List<FrameEventRow> rows = FrameEventXlsxReader.Read(fullPath, out warnings);
                tables.Add(new FrameEventTable
                {
                    SourcePath = fullPath,
                    DisplayName = Path.GetFileName(fullPath),
                    RootFolder = GetRememberedAnimationRootRelative(),
                    Rows = rows,
                    ImportWarnings = warnings
                });
                return true;
            }
            catch (Exception exception)
            {
                if (importMessages == null)
                    importMessages = new List<string>();
                importMessages.Add("[导入失败] " + Path.GetFileName(fullPath) + "：" + exception.Message);
                resultSummary = "部分 Excel 未能导入。";
                return false;
            }
        }

        private void SelectRootFolder(FrameEventTable table)
        {
            string initialPath = GetRememberedAnimationRootAbsolute();
            if (string.IsNullOrEmpty(initialPath) && !string.IsNullOrEmpty(table.RootFolder))
            {
                string tablePath = Path.GetFullPath(Path.Combine(Directory.GetParent(Application.dataPath).FullName, table.RootFolder));
                if (Directory.Exists(tablePath))
                    initialPath = tablePath;
            }
            if (string.IsNullOrEmpty(initialPath))
                initialPath = Application.dataPath;

            string selected = EditorUtility.OpenFolderPanel("选择项目内的动画搜索起点", initialPath, string.Empty);
            if (string.IsNullOrEmpty(selected))
                return;

            string assetsRoot = Path.GetFullPath(Application.dataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string fullSelected = Path.GetFullPath(selected).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            bool isAssetsRoot = string.Equals(fullSelected, assetsRoot, StringComparison.OrdinalIgnoreCase);
            bool isInsideAssets = fullSelected.StartsWith(assetsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || fullSelected.StartsWith(assetsRoot + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            if (!isAssetsRoot && !isInsideAssets)
            {
                EditorUtility.DisplayDialog("起点文件夹无效", "请选择当前 Unity 项目的 Assets 文件夹或其子文件夹。", "确定");
                return;
            }

            string relative = isAssetsRoot ? "Assets" : "Assets/" + fullSelected.Substring(assetsRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Replace('\\', '/');
            table.RootFolder = relative;
            EditorPrefs.SetString(LastAnimationRootKey, fullSelected);
        }

        private static string GetRememberedWorkbookDirectory()
        {
            string remembered = EditorPrefs.GetString(LastWorkbookDirectoryKey, string.Empty);
            return Directory.Exists(remembered) ? remembered : string.Empty;
        }

        private static string GetRememberedAnimationRootAbsolute()
        {
            string remembered = EditorPrefs.GetString(LastAnimationRootKey, string.Empty);
            if (!Directory.Exists(remembered))
                return string.Empty;

            string assetsRoot = Path.GetFullPath(Application.dataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string fullRemembered = Path.GetFullPath(remembered).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            bool isAssetsRoot = string.Equals(fullRemembered, assetsRoot, StringComparison.OrdinalIgnoreCase);
            bool isInsideAssets = fullRemembered.StartsWith(assetsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || fullRemembered.StartsWith(assetsRoot + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            return isAssetsRoot || isInsideAssets ? fullRemembered : string.Empty;
        }

        private static string GetRememberedAnimationRootRelative()
        {
            string remembered = GetRememberedAnimationRootAbsolute();
            if (string.IsNullOrEmpty(remembered))
                return "Assets";

            string assetsRoot = Path.GetFullPath(Application.dataPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (string.Equals(remembered, assetsRoot, StringComparison.OrdinalIgnoreCase))
                return "Assets";
            return "Assets/" + remembered.Substring(assetsRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Replace('\\', '/');
        }

        private void ApplyTables()
        {
            FrameEventApplyReport report = FrameEventApplyService.Apply(tables);
            resultMessages = report.Messages;
            int importFailures = importMessages == null ? 0 : importMessages.Count(message => message.StartsWith("[导入失败]", StringComparison.Ordinal));
            resultSummary = string.Format("处理完成：修改 {0} 个动画资源，新增 {1} 个事件，记录 {2} 个异常/提示。", report.ChangedAssetCount, report.AddedEventCount, report.ErrorCount + importFailures);
            resultScroll = Vector2.zero;
        }
    }
}
