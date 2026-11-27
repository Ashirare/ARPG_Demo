using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIViewScriptGeneratorWindow : EditorWindow
{
    private string scriptDirectory = "Assets/script";
    private string nodeNamePattern = "^_.*$";
    private string componentPriority = "Button>Toggle>Slider>Dropdown>InputField>Image>RawImage>Mask>Text>RectTransform>Transform";
    private GameObject target;
    private string validationMessage;

    [MenuItem("Tools/UI/Generate UIBase Script")]
    private static void Open()
    {
        GetWindow<UIViewScriptGeneratorWindow>("UI Script Generator");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("脚本输出目录", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.SelectableLabel(scriptDirectory, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            if (GUILayout.Button("选择...", GUILayout.Width(80)))
                SelectScriptDirectory();
        }

        EditorGUILayout.LabelField("组件优先级（使用 > 分隔）", EditorStyles.boldLabel);
        componentPriority = EditorGUILayout.TextField(componentPriority);
        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("节点名称正则表达式", EditorStyles.boldLabel);
        nodeNamePattern = EditorGUILayout.TextField(nodeNamePattern);
        EditorGUILayout.Space(6);
        target = (GameObject)EditorGUILayout.ObjectField("节点 / Prefab", target, typeof(GameObject), true);

        if (!string.IsNullOrEmpty(validationMessage))
            EditorGUILayout.HelpBox(validationMessage, MessageType.Info);

        using (new EditorGUI.DisabledScope(target == null))
        {
            if (GUILayout.Button("生成并挂载脚本", GUILayout.Height(32)))
                Generate();
        }
    }

    private void SelectScriptDirectory()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string currentPath = Path.GetFullPath(Path.Combine(projectRoot, scriptDirectory));
        string selectedPath = EditorUtility.OpenFolderPanel("选择脚本输出目录", currentPath, string.Empty);
        if (string.IsNullOrEmpty(selectedPath))
            return;

        string assetsPath = Path.GetFullPath(Application.dataPath);
        selectedPath = Path.GetFullPath(selectedPath);
        if (!selectedPath.StartsWith(assetsPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(selectedPath, assetsPath, StringComparison.OrdinalIgnoreCase))
        {
            EditorUtility.DisplayDialog("目录无效", "脚本必须保存在当前项目的 Assets 目录内。", "确定");
            return;
        }

        scriptDirectory = selectedPath.Substring(projectRoot.Length + 1).Replace('\\', '/');
    }

    private void Generate()
    {
        Regex regex;
        try
        {
            regex = new Regex(nodeNamePattern.Replace("\\_", "_"));
        }
        catch (ArgumentException exception)
        {
            EditorUtility.DisplayDialog("正则表达式无效", exception.Message, "确定");
            return;
        }

        bool isPrefabAsset = PrefabUtility.IsPartOfPrefabAsset(target);
        string assetPath = isPrefabAsset ? AssetDatabase.GetAssetPath(target) : null;
        GameObject root = isPrefabAsset ? PrefabUtility.LoadPrefabContents(assetPath) : target;
        try
        {
            string className = MakeIdentifier(root.name);
            if (CSharpKeywords.Contains(className))
                className += "UI";
            if (string.IsNullOrEmpty(className))
            {
                EditorUtility.DisplayDialog("无法生成", "节点名称无法转换为有效的脚本类名。", "确定");
                return;
            }

            MonoBehaviour existingComponent = root.GetComponents<MonoBehaviour>()
                .FirstOrDefault(component => component != null && component.GetType().Name == className);
            string normalizedDirectory = scriptDirectory.Trim().TrimEnd('/', '\\');
            if (!string.Equals(normalizedDirectory, "Assets", StringComparison.OrdinalIgnoreCase) &&
                !normalizedDirectory.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            {
                EditorUtility.DisplayDialog("目录无效", "脚本必须保存在当前项目的 Assets 目录内。", "确定");
                return;
            }

            string scriptPath = $"{normalizedDirectory}/{className}.cs";

            if (existingComponent != null && !EditorUtility.DisplayDialog(
                    "确认修改脚本", "已有同名脚本，继续执行会修改该脚本", "继续", "取消"))
                return;

            if (existingComponent == null && File.Exists(scriptPath) && !EditorUtility.DisplayDialog(
                    "确认覆盖脚本", $"脚本文件已存在，继续执行会覆盖该文件：\n{scriptPath}", "继续", "取消"))
                return;

            string[] priorities = componentPriority.Split('>')
                .Select(item => item.Trim())
                .Where(item => !string.IsNullOrEmpty(item))
                .ToArray();
            List<NodeField> fields = CollectFields(root.transform, regex, priorities);
            string source = BuildSource(className, fields);
            Directory.CreateDirectory(normalizedDirectory);
            File.WriteAllText(scriptPath, source, new UTF8Encoding(false));

            string targetId = isPrefabAsset
                ? assetPath
                : GlobalObjectId.GetGlobalObjectIdSlow(target).ToString();
            PendingAttachment.Schedule(targetId, isPrefabAsset, className, scriptPath);
            AssetDatabase.Refresh();
            validationMessage = $"已生成 {scriptPath}，等待 Unity 编译后挂载组件。匹配节点：{fields.Count}";
        }
        finally
        {
            if (isPrefabAsset)
                PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static List<NodeField> CollectFields(Transform root, Regex regex, string[] priorities)
    {
        var result = new List<NodeField>();
        var usedNames = new HashSet<string>();
        AddChildren(root, root, regex, priorities, result, usedNames);
        return result;
    }

    private static void AddChildren(Transform root, Transform parent, Regex regex,
        string[] priorities, List<NodeField> result, HashSet<string> usedNames)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (regex.IsMatch(child.name))
            {
                Component[] components = child.GetComponents<Component>();
                Type fieldType = null;
                foreach (string priority in priorities)
                {
                    Component component = components.FirstOrDefault(item =>
                        item != null && item.GetType().Name.Equals(priority, StringComparison.Ordinal));
                    if (component == null)
                        continue;
                    fieldType = component.GetType();
                    break;
                }

                if (fieldType == null)
                {
                    AddChildren(root, child, regex, priorities, result, usedNames);
                    continue;
                }

                string fieldName = MakeIdentifier(child.name.StartsWith("_") ? child.name : "_" + child.name);
                if (string.IsNullOrEmpty(fieldName))
                    fieldName = "_node";
                string uniqueFieldName = fieldName;
                int suffix = 2;
                while (!usedNames.Add(uniqueFieldName))
                    uniqueFieldName = fieldName + suffix++;

                string propertyName = uniqueFieldName.TrimStart('_');
                if (string.IsNullOrEmpty(propertyName))
                    propertyName = "Node";
                propertyName = char.ToUpperInvariant(propertyName[0]) + propertyName.Substring(1);
                string uniqueProperty = propertyName;
                suffix = 2;
                while (result.Any(item => item.PropertyName == uniqueProperty))
                    uniqueProperty = propertyName + suffix++;

                result.Add(new NodeField(child.name, GetRelativePath(root, child), uniqueFieldName,
                    uniqueProperty, fieldType));
            }

            AddChildren(root, child, regex, priorities, result, usedNames);
        }
    }

    private static string BuildSource(string className, List<NodeField> fields)
    {
        var source = new StringBuilder();
        source.AppendLine("using UnityEngine;");
        source.AppendLine("using UnityEngine.UI;");
        foreach (string ns in fields.Select(field => field.Type.Namespace)
                     .Where(ns => !string.IsNullOrEmpty(ns) && ns != "UnityEngine" && ns != "UnityEngine.UI")
                     .Distinct())
            source.AppendLine($"using {ns};");
        source.AppendLine();
        source.AppendLine($"public class {className} : UIBase");
        source.AppendLine("{");
        foreach (NodeField field in fields)
        {
            source.AppendLine($"    private {GetTypeName(field.Type)} {field.FieldName};");
            source.AppendLine($"    public {GetTypeName(field.Type)} {field.PropertyName} => {field.FieldName};");
        }

        if (fields.Count > 0)
            source.AppendLine();
        source.AppendLine("    protected override void OnInit()");
        source.AppendLine("    {");
        foreach (NodeField field in fields)
        {
            string init = $"GetComp<{GetTypeName(field.Type)}>(\"{EscapeString(field.NodeName)}\")";
            source.AppendLine($"        {field.FieldName} = {init};");
        }
        source.AppendLine("    }");
        source.AppendLine();
        source.AppendLine("    protected override void OnShow() { }");
        source.AppendLine("    protected override void OnHide() { }");
        source.AppendLine("}");
        return source.ToString();
    }

    private static string GetTypeName(Type type)
    {
        if (type.IsGenericType)
        {
            string name = type.GetGenericTypeDefinition().Name;
            name = name.Substring(0, name.IndexOf('`'));
            return $"{name}<{string.Join(", ", type.GetGenericArguments().Select(GetTypeName))}>";
        }
        return type.Name.Replace('+', '.');
    }

    private static string GetRelativePath(Transform root, Transform node)
    {
        var path = new Stack<string>();
        while (node != root)
        {
            path.Push(node.name);
            node = node.parent;
        }
        return string.Join("/", path);
    }

    private static string MakeIdentifier(string value)
    {
        var builder = new StringBuilder();
        foreach (char character in value)
            builder.Append(char.IsLetterOrDigit(character) || character == '_' ? character : '_');
        if (builder.Length == 0 || (!char.IsLetter(builder[0]) && builder[0] != '_'))
            builder.Insert(0, '_');
        return builder.ToString();
    }

    private static readonly HashSet<string> CSharpKeywords = new HashSet<string>
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
        "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
        "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
        "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
        "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
        "void", "volatile", "while"
    };

    private static string EscapeString(string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");

    private sealed class NodeField
    {
        public readonly string NodeName;
        public readonly string RelativePath;
        public readonly string FieldName;
        public readonly string PropertyName;
        public readonly Type Type;

        public NodeField(string nodeName, string relativePath, string fieldName, string propertyName, Type type)
        {
            NodeName = nodeName;
            RelativePath = relativePath;
            FieldName = fieldName;
            PropertyName = propertyName;
            Type = type;
        }
    }

    [InitializeOnLoad]
    private static class PendingAttachment
    {
        private const string IdKey = "UIViewScriptGenerator.TargetId";
        private const string PrefabKey = "UIViewScriptGenerator.IsPrefab";
        private const string ClassKey = "UIViewScriptGenerator.ClassName";
        private const string ScriptKey = "UIViewScriptGenerator.ScriptPath";

        static PendingAttachment()
        {
            EditorApplication.delayCall += TryAttach;
            CompilationPipeline.compilationFinished += _ => EditorApplication.delayCall += TryAttach;
        }

        public static void Schedule(string targetId, bool isPrefab, string className, string scriptPath)
        {
            EditorPrefs.SetString(IdKey, targetId);
            EditorPrefs.SetBool(PrefabKey, isPrefab);
            EditorPrefs.SetString(ClassKey, className);
            EditorPrefs.SetString(ScriptKey, scriptPath);
        }

        private static void TryAttach()
        {
            if (!EditorPrefs.HasKey(IdKey) || EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            string className = EditorPrefs.GetString(ClassKey);
            Type type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType(className, false))
                .FirstOrDefault(found => found != null);
            if (type == null)
                return;

            string targetId = EditorPrefs.GetString(IdKey);
            bool isPrefab = EditorPrefs.GetBool(PrefabKey);
            GameObject root = null;
            bool loadedPrefab = false;
            try
            {
                if (isPrefab)
                {
                    root = PrefabUtility.LoadPrefabContents(targetId);
                    loadedPrefab = true;
                }
                else if (GlobalObjectId.TryParse(targetId, out GlobalObjectId globalId))
                {
                    root = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(globalId) as GameObject;
                }

                if (root == null)
                {
                    Debug.LogError("脚本已生成，但找不到原节点，未能挂载组件。");
                    Clear();
                    return;
                }

                if (root.GetComponent(type) == null)
                    root.AddComponent(type);

                if (isPrefab)
                    PrefabUtility.SaveAsPrefabAsset(root, targetId);
                else
                    EditorSceneManager.MarkSceneDirty(root.scene);

                EditorUtility.SetDirty(root);
                AssetDatabase.SaveAssets();
                Selection.activeObject = isPrefab ? AssetDatabase.LoadAssetAtPath<GameObject>(targetId) : root;
                Debug.Log($"已生成并挂载 {className}：{EditorPrefs.GetString(ScriptKey)}");
                Clear();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Clear();
            }
            finally
            {
                if (loadedPrefab && root != null)
                    PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void Clear()
        {
            EditorPrefs.DeleteKey(IdKey);
            EditorPrefs.DeleteKey(PrefabKey);
            EditorPrefs.DeleteKey(ClassKey);
            EditorPrefs.DeleteKey(ScriptKey);
        }
    }
}
