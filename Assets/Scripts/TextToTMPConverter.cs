using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Text;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class TextToTMPConverter : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private static TMP_FontAsset targetFontAsset;

    [Header("Auto Size Settings")]
    public static bool enableAutoSize = true;
    public static float minFontSize = 8f;
    public static float maxFontSize = 32f;

    // Свойства для доступа из других классов
    public static bool EnableAutoSize { get => enableAutoSize; set => enableAutoSize = value; }
    public static float MinFontSize { get => minFontSize; set => minFontSize = value; }
    public static float MaxFontSize { get => maxFontSize; set => maxFontSize = value; }

    [MenuItem("Tools/Convert All Text to TextMeshPro")]
    public static void ConvertAllTextToTMP()
    {
        // Запрашиваем шрифт, если он не установлен
        if (targetFontAsset == null)
        {
            RequestFontAsset();
            if (targetFontAsset == null)
            {
                Debug.LogWarning("Font asset not selected. Conversion cancelled.");
                return;
            }
        }

        int convertedCount = 0;

        // Обрабатываем все сцены в проекте
        string[] scenePaths = AssetDatabase.FindAssets("t:Scene");
        foreach (string guid in scenePaths)
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(guid);
            EditorSceneManager.OpenScene(scenePath);

            convertedCount += ConvertTextInCurrentScene();

            // Сохраняем сцену после конвертации
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        // Обрабатываем все префабы
        convertedCount += ConvertTextInPrefabs();

        Debug.Log($"Conversion complete! Converted {convertedCount} Text components to TMP with font: {targetFontAsset.name}");
    }

    [MenuItem("Tools/Set Target TMP Font")]
    public static void SetTargetFont()
    {
        RequestFontAsset();
        if (targetFontAsset != null)
        {
            Debug.Log($"Target font set to: {targetFontAsset.name}");
        }
    }

    [MenuItem("Tools/Get All TMP Text")]
    public static void GetAllTMPText()
    {
        TMPTextWindow window = EditorWindow.GetWindow<TMPTextWindow>("TMP Text Content");
        window.Show();
    }

    [MenuItem("Tools/Export TMP Text to CSV")]
    public static void ExportTMPTextToCSV()
    {
        string filePath = EditorUtility.SaveFilePanel("Export TMP Text", "", "tmp_text_export", "csv");
        if (string.IsNullOrEmpty(filePath)) return;

        List<TMPTextData> allText = GetAllTMPTextData();

        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Object Name,Text Content");

        foreach (TMPTextData textData in allText)
        {
            string objectName = textData.objectName.Replace(",", ";");
            string textContent = textData.text.Replace(",", ";").Replace("\n", "\\n").Replace("\r", "");

            csv.AppendLine($"\"{objectName}\",\"{textContent}\"");
        }

        System.IO.File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
        Debug.Log($"Exported {allText.Count} TMP texts to: {filePath}");

        EditorUtility.RevealInFinder(filePath);
    }

    [MenuItem("Tools/Print TMP Text to Console")]
    public static void PrintTMPTextToConsole()
    {
        List<TMPTextData> allText = GetAllTMPTextData();

        Debug.Log($"=== TMP TEXT CONTENT ({allText.Count} objects) ===");

        foreach (TMPTextData textData in allText)
        {
            Debug.Log($"\"{textData.objectName}\" = \"{textData.text}\"");
        }

        Debug.Log("=== END ===");
    }

    [MenuItem("Tools/Copy All TMP Text to Clipboard")]
    public static void CopyTMPTextToClipboard()
    {
        List<TMPTextData> allText = GetAllTMPTextData();

        StringBuilder clipboard = new StringBuilder();
        foreach (TMPTextData textData in allText)
        {
            clipboard.AppendLine($"\"{textData.objectName}\" = \"{textData.text}\"");
        }

        EditorGUIUtility.systemCopyBuffer = clipboard.ToString();
        Debug.Log($"Copied {allText.Count} TMP texts to clipboard");
    }

    public static List<TMPTextData> GetAllTMPTextData()
    {
        List<TMPTextData> textList = new List<TMPTextData>();

        // Получаем все TMP компоненты во всех сценах
        TextMeshProUGUI[] allTMPUI = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
        TextMeshPro[] allTMP3D = Resources.FindObjectsOfTypeAll<TextMeshPro>();

        // Обрабатываем UI TMP
        foreach (TextMeshProUGUI tmp in allTMPUI)
        {
            if (tmp == null || string.IsNullOrEmpty(tmp.text)) continue;

            TMPTextData textData = new TMPTextData
            {
                objectName = tmp.gameObject.name,
                text = tmp.text
            };

            textList.Add(textData);
        }

        // Обрабатываем 3D TMP
        foreach (TextMeshPro tmp in allTMP3D)
        {
            if (tmp == null || string.IsNullOrEmpty(tmp.text)) continue;

            TMPTextData textData = new TMPTextData
            {
                objectName = tmp.gameObject.name,
                text = tmp.text
            };

            textList.Add(textData);
        }

        return textList;
    }

    private static void RequestFontAsset()
    {
        string fontPath = EditorUtility.OpenFilePanel("Select TMP Font Asset", "Assets", "asset");
        if (!string.IsNullOrEmpty(fontPath))
        {
            // Конвертируем абсолютный путь в относительный путь Asset Database
            fontPath = "Assets" + fontPath.Substring(Application.dataPath.Length);
            targetFontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);

            if (targetFontAsset == null)
            {
                EditorUtility.DisplayDialog("Error", "Selected file is not a valid TMP Font Asset!", "OK");
            }
        }
    }

    // ... остальные методы конвертации остаются без изменений
    private static int ConvertTextInCurrentScene()
    {
        int count = 0;
        Text[] allTexts = FindObjectsOfType<Text>(true);

        foreach (Text text in allTexts)
        {
            if (text == null) continue;

            ConvertSingleText(text);
            count++;
        }

        return count;
    }

    private static int ConvertTextInPrefabs()
    {
        int count = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");

        foreach (string guid in prefabGuids)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null) continue;

            // Создаем временный экземпляр для редактирования
            GameObject prefabInstance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            Text[] textsInPrefab = prefabInstance.GetComponentsInChildren<Text>(true);

            bool modified = false;
            foreach (Text text in textsInPrefab)
            {
                if (ConvertSingleText(text))
                {
                    modified = true;
                    count++;
                }
            }

            if (modified)
            {
                // Сохраняем изменения обратно в префаб
                PrefabUtility.ApplyPrefabInstance(prefabInstance, InteractionMode.UserAction);
            }

            // Удаляем временный экземпляр
            DestroyImmediate(prefabInstance);
        }

        return count;
    }

    private static bool ConvertSingleText(Text text)
    {
        if (text == null) return false;

        GameObject gameObject = text.gameObject;

        // Сохраняем все параметры Text компонента
        string textContent = text.text;
        Color color = text.color;
        int fontSize = text.fontSize;
        FontStyle fontStyle = text.fontStyle;
        float lineSpacing = text.lineSpacing;
        bool richText = text.supportRichText;
        TextAnchor alignment = text.alignment;
        HorizontalWrapMode horizontalOverflow = text.horizontalOverflow;
        VerticalWrapMode verticalOverflow = text.verticalOverflow;
        bool raycastTarget = text.raycastTarget;
        bool resizeTextForBestFit = text.resizeTextForBestFit;
        int resizeTextMinSize = text.resizeTextMinSize;
        int resizeTextMaxSize = text.resizeTextMaxSize;

        // Получаем или добавляем RectTransform
        RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            rectTransform = gameObject.AddComponent<RectTransform>();
        }

        // Удаляем старый Text компонент
        Undo.DestroyObjectImmediate(text);

        // Добавляем TextMeshProUGUI компонент
        TextMeshProUGUI tmpText = gameObject.GetComponent<TextMeshProUGUI>();
        if (tmpText == null)
        {
            tmpText = gameObject.AddComponent<TextMeshProUGUI>();
        }

        // ПРИМЕНЯЕМ ВАШ ШРИФТ
        tmpText.font = targetFontAsset;

        // Применяем сохраненные параметры
        tmpText.text = textContent;
        tmpText.color = color;
        tmpText.fontSize = fontSize;
        tmpText.fontStyle = ConvertFontStyle(fontStyle);
        tmpText.lineSpacing = lineSpacing * 100f; // Конвертируем в проценты
        tmpText.richText = richText;
        tmpText.alignment = ConvertTextAlignment(alignment);
        tmpText.overflowMode = ConvertOverflow(horizontalOverflow, verticalOverflow);
        tmpText.raycastTarget = raycastTarget;

        // НАСТРОЙКА АВТОМАТИЧЕСКОГО РАЗМЕРА ТЕКСТА
        if (enableAutoSize)
        {
            ConfigureAutoSize(tmpText, resizeTextForBestFit, resizeTextMinSize, resizeTextMaxSize);
        }
        else
        {
            tmpText.enableAutoSizing = false;
            tmpText.extraPadding = true;
        }

        // Добавляем компонент для индивидуальных настроек авто-размера
        TMPAutoSizeIndividual individualAutoSize = gameObject.GetComponent<TMPAutoSizeIndividual>();
        if (individualAutoSize == null)
        {
            individualAutoSize = gameObject.AddComponent<TMPAutoSizeIndividual>();
        }

        // Если есть CanvasRenderer, настраиваем его
        CanvasRenderer canvasRenderer = gameObject.GetComponent<CanvasRenderer>();
        if (canvasRenderer != null)
        {
            canvasRenderer.cullTransparentMesh = false;
        }

        Undo.RegisterCompleteObjectUndo(gameObject, "Convert Text to TMP");

        return true;
    }

    private static void ConfigureAutoSize(TextMeshProUGUI tmpText, bool wasResizing, int minSize, int maxSize)
    {
        // Включаем авто-размер
        tmpText.enableAutoSizing = true;

        // Устанавливаем минимальный и максимальный размер шрифта
        tmpText.fontSizeMin = wasResizing ? minSize : minFontSize;
        tmpText.fontSizeMax = wasResizing ? maxSize : maxFontSize;

        // Настраиваем дополнительные параметры для лучшего отображения
        tmpText.extraPadding = true;

        // Устанавливаем режим переполнения, который позволяет тексту сжиматься
        if (tmpText.overflowMode == TextOverflowModes.Overflow)
        {
            tmpText.overflowMode = TextOverflowModes.Truncate;
        }

        // Форсируем обновление текста для применения авто-размера
        tmpText.ForceMeshUpdate();
    }

    // ... остальные методы меню остаются без изменений
    private static FontStyles ConvertFontStyle(FontStyle fontStyle)
    {
        switch (fontStyle)
        {
            case FontStyle.Normal: return FontStyles.Normal;
            case FontStyle.Bold: return FontStyles.Bold;
            case FontStyle.Italic: return FontStyles.Italic;
            case FontStyle.BoldAndItalic: return FontStyles.Bold | FontStyles.Italic;
            default: return FontStyles.Normal;
        }
    }

    private static TextAlignmentOptions ConvertTextAlignment(TextAnchor alignment)
    {
        switch (alignment)
        {
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
            case TextAnchor.MiddleCenter: return TextAlignmentOptions.Center;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
            case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
            default: return TextAlignmentOptions.TopLeft;
        }
    }

    private static TextOverflowModes ConvertOverflow(HorizontalWrapMode horizontal, VerticalWrapMode vertical)
    {
        if (horizontal == HorizontalWrapMode.Wrap && vertical == VerticalWrapMode.Truncate)
            return TextOverflowModes.Truncate;
        else if (horizontal == HorizontalWrapMode.Overflow && vertical == VerticalWrapMode.Overflow)
            return TextOverflowModes.Overflow;
        else
            return TextOverflowModes.Masking;
    }
#endif
}

// Простая структура только для имени и текста
public struct TMPTextData
{
    public string objectName;
    public string text;
}

// Компонент для индивидуальных настроек авто-размера (оставляем для полноты функционала)
public class TMPAutoSizeIndividual : MonoBehaviour
{
    [Header("Individual Auto Size Settings")]
    public bool enableAutoSize = true;
    [Range(1, 100)] public float minFontSize = 8f;
    [Range(1, 100)] public float maxFontSize = 32f;
    public bool useIndividualSettings = false;

    private TextMeshProUGUI tmpText;

    void Start()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
        ApplyIndividualSettings();
    }

    void OnValidate()
    {
        if (tmpText == null)
            tmpText = GetComponent<TextMeshProUGUI>();

        if (tmpText != null && useIndividualSettings)
        {
            ApplyIndividualSettings();
        }
    }

    public void ApplyIndividualSettings()
    {
        if (tmpText != null && useIndividualSettings)
        {
            tmpText.enableAutoSizing = enableAutoSize;
            tmpText.fontSizeMin = minFontSize;
            tmpText.fontSizeMax = maxFontSize;
            tmpText.ForceMeshUpdate();
        }
    }
}

#if UNITY_EDITOR
public class TMPTextWindow : EditorWindow
{
    private Vector2 scrollPosition;
    private List<TMPTextData> tmpTexts;
    private string searchFilter = "";

    private void OnEnable()
    {
        RefreshTexts();
    }

    private void OnGUI()
    {
        GUILayout.Label("TMP Text Content", EditorStyles.boldLabel);

        // Панель управления
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh", GUILayout.Width(80)))
        {
            RefreshTexts();
        }
        if (GUILayout.Button("Export CSV", GUILayout.Width(80)))
        {
            TextToTMPConverter.ExportTMPTextToCSV();
        }
        if (GUILayout.Button("Copy All", GUILayout.Width(80)))
        {
            TextToTMPConverter.CopyTMPTextToClipboard();
        }
        if (GUILayout.Button("Print", GUILayout.Width(80)))
        {
            TextToTMPConverter.PrintTMPTextToConsole();
        }
        EditorGUILayout.EndHorizontal();

        // Поиск
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Search:", GUILayout.Width(50));
        searchFilter = EditorGUILayout.TextField(searchFilter);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // Статистика
        int totalCount = tmpTexts?.Count ?? 0;
        int filteredCount = GetFilteredTexts().Count;
        GUILayout.Label($"Found: {filteredCount} texts", EditorStyles.boldLabel);

        // Список текстов
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        var filteredTexts = GetFilteredTexts();
        foreach (TMPTextData textData in filteredTexts)
        {
            DrawTMPTextItem(textData);
        }

        if (filteredTexts.Count == 0)
        {
            EditorGUILayout.HelpBox("No TMP text found.", MessageType.Info);
        }

        EditorGUILayout.EndScrollView();
    }

    private void RefreshTexts()
    {
        tmpTexts = TextToTMPConverter.GetAllTMPTextData();
    }

    private List<TMPTextData> GetFilteredTexts()
    {
        if (tmpTexts == null) return new List<TMPTextData>();

        if (string.IsNullOrEmpty(searchFilter))
        {
            return tmpTexts;
        }

        string searchLower = searchFilter.ToLower();
        return tmpTexts.FindAll(textData =>
            textData.objectName.ToLower().Contains(searchLower) ||
            textData.text.ToLower().Contains(searchLower)
        );
    }

    private void DrawTMPTextItem(TMPTextData textData)
    {
        EditorGUILayout.BeginVertical("box");

        // Имя объекта
        EditorGUILayout.LabelField(textData.objectName, EditorStyles.boldLabel);

        // Текст содержимого
        EditorGUILayout.LabelField("Text:", textData.text);

        EditorGUILayout.EndVertical();
    }
}
#endif