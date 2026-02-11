using UnityEngine;
using TMPro;

public class LocalizedUIButtons : MonoBehaviour, ILocalizable
{
    [Header("UI Buttons")]
    [SerializeField] private GameObject useButton;
    [SerializeField] private GameObject destroyButton;
    [SerializeField] private GameObject startButton;
    [SerializeField] private GameObject languageButton; // ДОБАВЛЕНО: кнопка языка

    private TextMeshProUGUI useButtonText;
    private TextMeshProUGUI destroyButtonText;
    private TextMeshProUGUI startButtonText;
    private TextMeshProUGUI languageButtonText; // ДОБАВЛЕНО: текст кнопки языка

    private void Start()
    {
        InitializeButtonComponents();

        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.RegisterLocalizable(this);
        }

        // Сразу обновляем тексты
        UpdateAllButtonTexts();
    }

    private void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.UnregisterLocalizable(this);
        }
    }

    private void InitializeButtonComponents()
    {
        if (useButton != null)
            useButtonText = useButton.GetComponentInChildren<TextMeshProUGUI>();
        if (destroyButton != null)
            destroyButtonText = destroyButton.GetComponentInChildren<TextMeshProUGUI>();
        if (startButton != null)
            startButtonText = startButton.GetComponentInChildren<TextMeshProUGUI>();
        if (languageButton != null) // ДОБАВЛЕНО: инициализация кнопки языка
            languageButtonText = languageButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    public void OnLanguageChanged(SystemLanguage language)
    {
        UpdateAllButtonTexts();
    }

    private void UpdateAllButtonTexts()
    {
        bool isRussian = LocalizationManager.Instance.IsRussianLanguage();

        if (useButtonText != null)
            useButtonText.text = isRussian ? "Использовать" : "Use";

        if (destroyButtonText != null)
            destroyButtonText.text = isRussian ? "Уничтожить" : "Destroy";

        if (startButtonText != null)
            startButtonText.text = isRussian ? "Начать" : "Start";

        // ДОБАВЛЕНО: обновление текста кнопки языка
        if (languageButtonText != null)
            languageButtonText.text = isRussian ? "Язык" : "Language";
    }

    public void RefreshButtonTexts()
    {
        UpdateAllButtonTexts();
    }

    // ДОБАВЛЕНО: метод для привязки функции смены языка к кнопке
    public void SetupLanguageButton()
    {
        if (languageButton != null)
        {
            // Получаем компонент Button и добавляем обработчик
            var button = languageButton.GetComponent<UnityEngine.UI.Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners(); // Очищаем старые обработчики
                button.onClick.AddListener(OnLanguageButtonClick);
            }
        }
    }

    // ДОБАВЛЕНО: обработчик нажатия на кнопку языка
    private void OnLanguageButtonClick()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.ToggleLanguage();
        }
    }

    // ДОБАВЛЕНО: метод для установки кнопки языка извне
    public void SetLanguageButton(GameObject newLanguageButton)
    {
        languageButton = newLanguageButton;
        if (languageButton != null)
        {
            languageButtonText = languageButton.GetComponentInChildren<TextMeshProUGUI>();
            SetupLanguageButton(); // Настраиваем обработчик
            UpdateLanguageButtonText(); // Обновляем текст
        }
    }

    // ДОБАВЛЕНО: отдельный метод для обновления только кнопки языка
    private void UpdateLanguageButtonText()
    {
        if (languageButtonText != null)
        {
            bool isRussian = LocalizationManager.Instance.IsRussianLanguage();
            languageButtonText.text = isRussian ? "Язык" : "Language";
        }
    }
}