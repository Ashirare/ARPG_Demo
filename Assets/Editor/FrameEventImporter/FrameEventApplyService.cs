using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FrameEventTools
{
    internal static class FrameEventApplyService
    {
        public static FrameEventApplyReport Apply(IList<FrameEventTable> tables)
        {
            FrameEventApplyReport report = new FrameEventApplyReport();
            if (tables == null)
                return report;

            HashSet<string> changedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            foreach (FrameEventTable table in tables)
            {
                if (table == null)
                    continue;

                foreach (string warning in table.ImportWarnings ?? new List<string>())
                    AddMessage(report, "[提示] " + table.DisplayName + "：" + warning, false);

                if (table.Rows == null || table.Rows.Count == 0)
                {
                    AddMessage(report, "[提示] " + table.DisplayName + "：没有可应用的事件行。", false);
                    continue;
                }

                string absoluteRoot = Path.GetFullPath(Path.Combine(projectRoot, table.RootFolder ?? "Assets"));
                if (!Directory.Exists(absoluteRoot))
                {
                    AddMessage(report, "[错误] " + table.DisplayName + "：搜索起点不存在：" + table.RootFolder, true);
                    continue;
                }

                Dictionary<string, List<string>> assetsByName;
                try
                {
                    assetsByName = Directory.GetFiles(absoluteRoot, "*", SearchOption.AllDirectories)
                        .Where(path => IsSupportedAnimation(path))
                        .GroupBy(path => Path.GetFileNameWithoutExtension(path), StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);
                }
                catch (Exception exception)
                {
                    AddMessage(report, "[错误] " + table.DisplayName + "：扫描起点失败：" + exception.Message, true);
                    continue;
                }

                IEnumerable<IGrouping<string, FrameEventRow>> groups = (table.Rows ?? new List<FrameEventRow>())
                    .Where(row => row != null && !string.IsNullOrWhiteSpace(row.AnimationName))
                    .GroupBy(row => NormalizeAnimationName(row.AnimationName), StringComparer.OrdinalIgnoreCase);

                foreach (IGrouping<string, FrameEventRow> group in groups)
                {
                    List<string> paths;
                    if (!assetsByName.TryGetValue(group.Key, out paths) || paths.Count == 0)
                    {
                        int firstRow = group.Min(row => row.ExcelRow);
                        AddMessage(report, "[错误] " + table.DisplayName + " 第 " + firstRow + " 行：未找到动画文件“" + group.Key + ".fbx 或 .anim”。", true);
                        continue;
                    }

                    foreach (string absoluteAssetPath in paths.OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                    {
                        string assetPath = ToAssetPath(projectRoot, absoluteAssetPath);
                        if (assetPath == null)
                        {
                            AddMessage(report, "[错误] " + table.DisplayName + "：匹配文件不在 Unity Assets 内：" + absoluteAssetPath, true);
                            continue;
                        }
                        if (changedPaths.Contains(assetPath))
                        {
                            AddMessage(report, "[提示] 多张表格匹配到同一动画资源，已跳过后续覆盖：" + assetPath, true);
                            continue;
                        }

                        try
                        {
                            int added;
                            if (string.Equals(Path.GetExtension(assetPath), ".anim", StringComparison.OrdinalIgnoreCase))
                                added = ApplyToAnimationClip(table, group.Key, assetPath, group.ToList(), report);
                            else
                                added = ApplyToModel(table, group.Key, assetPath, group.ToList(), report);

                            if (added >= 0)
                            {
                                changedPaths.Add(assetPath);
                                report.ChangedAssetCount++;
                                report.AddedEventCount += added;
                            }
                        }
                        catch (Exception exception)
                        {
                            AddMessage(report, "[错误] " + assetPath + "：应用失败：" + exception.Message, true);
                        }
                    }
                }
            }

            AssetDatabase.SaveAssets();
            return report;
        }

        private static int ApplyToAnimationClip(FrameEventTable table, string animationName, string assetPath, List<FrameEventRow> rows, FrameEventApplyReport report)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath);
            if (clip == null)
            {
                AddMessage(report, "[错误] " + table.DisplayName + "：找到文件但无法读取 AnimationClip：" + assetPath, true);
                return -1;
            }

            AnimationUtility.SetAnimationEvents(clip, new AnimationEvent[0]);
            List<AnimationEvent> events = BuildEvents(table, animationName, clip, rows, report);
            AnimationUtility.SetAnimationEvents(clip, events.ToArray());
            EditorUtility.SetDirty(clip);
            AddMessage(report, "[完成] " + assetPath + "：已清除原事件，新增 " + events.Count + " 个事件。" + FormatClipDetails(clip, events), false);
            return events.Count;
        }

        private static int ApplyToModel(FrameEventTable table, string animationName, string assetPath, List<FrameEventRow> rows, FrameEventApplyReport report)
        {
            ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                AddMessage(report, "[错误] " + table.DisplayName + "：找到 FBX 但无法读取 ModelImporter：" + assetPath, true);
                return -1;
            }

            AnimationClip[] importedClips = AssetDatabase.LoadAllAssetsAtPath(assetPath)
                .OfType<AnimationClip>()
                .ToArray();
            ModelImporterClipAnimation[] clipSettings = importer.clipAnimations;
            if (clipSettings == null || clipSettings.Length == 0)
                clipSettings = importer.defaultClipAnimations;
            if (clipSettings == null || clipSettings.Length == 0)
            {
                AddMessage(report, "[错误] " + table.DisplayName + "：FBX 中没有可编辑的动画片段：" + assetPath, true);
                return -1;
            }

            int totalAdded = 0;
            List<string> clipDetails = new List<string>();
            for (int i = 0; i < clipSettings.Length; i++)
            {
                ModelImporterClipAnimation setting = clipSettings[i];
                setting.events = new AnimationEvent[0];
                AnimationClip clip = importedClips.FirstOrDefault(candidate => string.Equals(candidate.name, setting.name, StringComparison.OrdinalIgnoreCase));
                if (clip == null && i < importedClips.Length && importedClips.Length == clipSettings.Length)
                    clip = importedClips[i];

                if (clip == null)
                {
                    AddMessage(report, "[错误] " + assetPath + "：无法读取片段“" + setting.name + "”的帧率与总帧数，已清除该片段原事件。", true);
                    clipDetails.Add(setting.name + "（帧率/时长不可读）");
                    continue;
                }

                int settingFrameCount = Mathf.RoundToInt(setting.lastFrame - setting.firstFrame) + 1;
                if (settingFrameCount <= 0)
                    settingFrameCount = 0;
                List<AnimationEvent> clipEvents = BuildEvents(table, animationName + "/" + setting.name, clip, rows, report, settingFrameCount);
                setting.events = clipEvents.ToArray();
                totalAdded += clipEvents.Count;
                clipDetails.Add(setting.name + "（源帧范围 " + setting.firstFrame.ToString("0.###", CultureInfo.InvariantCulture)
                    + "-" + setting.lastFrame.ToString("0.###", CultureInfo.InvariantCulture) + "；"
                    + FormatClipDetails(clip, clipEvents) + "）");
            }

            importer.clipAnimations = clipSettings;
            importer.SaveAndReimport();
            AddMessage(report, "[完成] " + assetPath + "：已清除原事件，处理 " + clipSettings.Length + " 个动画片段，新增 " + totalAdded + " 个事件。片段信息：" + string.Join("；", clipDetails.ToArray()), false);
            return totalAdded;
        }

        private static string FormatClipDetails(AnimationClip clip, List<AnimationEvent> events)
        {
            float frameRate = clip.frameRate;
            int totalFrames = frameRate > 0f ? Mathf.RoundToInt(clip.length * frameRate) : 0;
            string eventTimes = events.Count == 0
                ? "无有效事件时间"
                : string.Join(", ", events.Select(item => item.functionName + "@" + item.time.ToString("0.####", CultureInfo.InvariantCulture) + "s").ToArray());
            return "帧率 " + frameRate.ToString("0.###", CultureInfo.InvariantCulture) + " fps，时长 "
                + clip.length.ToString("0.####", CultureInfo.InvariantCulture) + " s，按 AnimationClip 帧率计算总帧数 "
                + totalFrames + "，事件时间 " + eventTimes;
        }

        private static List<AnimationEvent> BuildEvents(FrameEventTable table, string animationName, AnimationClip clip, List<FrameEventRow> rows, FrameEventApplyReport report, int frameCountOverride = 0)
        {
            List<AnimationEvent> events = new List<AnimationEvent>();
            float frameRate = clip.frameRate;
            int totalFrames = frameCountOverride > 0 ? frameCountOverride : (frameRate > 0f ? Mathf.RoundToInt(clip.length * frameRate) : 0);
            if (frameRate <= 0f || totalFrames <= 0)
            {
                AddMessage(report, "[错误] " + table.DisplayName + "：动画“" + animationName + "”无法取得有效帧率或总帧数。", true);
                return events;
            }

            foreach (FrameEventRow row in rows)
            {
                int frame;
                if (!TryReadFrame(row.FrameText, out frame))
                {
                    AddMessage(report, "[错误] " + table.DisplayName + " 第 " + row.ExcelRow + " 行：帧数“" + row.FrameText + "”不是正整数。", true);
                    continue;
                }
                if (frame < 1 || frame > totalFrames)
                {
                    AddMessage(report, "[错误] " + table.DisplayName + " 第 " + row.ExcelRow + " 行：动画“" + animationName + "”的帧数 " + frame + " 超出总帧数 " + totalFrames + "。", true);
                    continue;
                }
                if (string.IsNullOrWhiteSpace(row.EventName))
                {
                    AddMessage(report, "[错误] " + table.DisplayName + " 第 " + row.ExcelRow + " 行：事件名为空。", true);
                    continue;
                }

                int intParameter = 0;
                if (!string.IsNullOrWhiteSpace(row.IntParameter)
                    && !int.TryParse(row.IntParameter, NumberStyles.Integer, CultureInfo.InvariantCulture, out intParameter))
                {
                    AddMessage(report, "[错误] " + table.DisplayName + " 第 " + row.ExcelRow + " 行：参数int“" + row.IntParameter + "”无效。", true);
                    continue;
                }

                float floatParameter = 0f;
                if (!string.IsNullOrWhiteSpace(row.FloatParameter)
                    && (!float.TryParse(row.FloatParameter, NumberStyles.Float, CultureInfo.InvariantCulture, out floatParameter)
                        || float.IsNaN(floatParameter) || float.IsInfinity(floatParameter)))
                {
                    AddMessage(report, "[错误] " + table.DisplayName + " 第 " + row.ExcelRow + " 行：参数float“" + row.FloatParameter + "”无效。", true);
                    continue;
                }

                events.Add(new AnimationEvent
                {
                    functionName = row.EventName,
                    time = Mathf.Min((frame - 1f) / frameRate, clip.length),
                    stringParameter = row.StringParameter ?? string.Empty,
                    intParameter = intParameter,
                    floatParameter = floatParameter
                });
            }
            return events;
        }

        private static bool TryReadFrame(string value, out int frame)
        {
            frame = 0;
            double number;
            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                || double.IsNaN(number) || double.IsInfinity(number)
                || number < int.MinValue || number > int.MaxValue
                || Math.Abs(number - Math.Round(number)) > 0.000001d)
                return false;
            frame = (int)Math.Round(number);
            return true;
        }

        private static bool IsSupportedAnimation(string path)
        {
            string extension = Path.GetExtension(path);
            return string.Equals(extension, ".fbx", StringComparison.OrdinalIgnoreCase)
                || string.Equals(extension, ".anim", StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizeAnimationName(string name)
        {
            string trimmed = name.Trim();
            string extension = Path.GetExtension(trimmed);
            if (string.Equals(extension, ".fbx", StringComparison.OrdinalIgnoreCase)
                || string.Equals(extension, ".anim", StringComparison.OrdinalIgnoreCase))
                return Path.GetFileNameWithoutExtension(trimmed);
            return trimmed;
        }

        private static string ToAssetPath(string projectRoot, string absolutePath)
        {
            string assetsRoot = Path.GetFullPath(Path.Combine(projectRoot, "Assets")).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string fullPath = Path.GetFullPath(absolutePath);
            if (!fullPath.StartsWith(assetsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                && !fullPath.StartsWith(assetsRoot + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                return null;
            return fullPath.Substring(projectRoot.Length + 1).Replace('\\', '/');
        }

        private static void AddMessage(FrameEventApplyReport report, string message, bool error)
        {
            report.Messages.Add(message);
            if (error)
                report.ErrorCount++;
        }
    }
}
