using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using TMPro;

public class LocalizationManager : MonoBehaviour
{
    private static LocalizationManager instance;
    public static LocalizationManager Instance => instance;

    [Header("Localization Settings")]
    [SerializeField] private SystemLanguage defaultLanguage = SystemLanguage.English;

    // Ключи для сохранения
    private const string LANGUAGE_SAVE_KEY = "SelectedLanguage";

    private SystemLanguage currentLanguage;
    private List<ILocalizable> localizableObjects = new List<ILocalizable>();

    // Событие для уведомления об изменении языка
    public System.Action<SystemLanguage> OnLanguageChanged;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        Initialize();
    }

    private void Initialize()
    {
        // Пытаемся загрузить сохраненный язык
        LoadSavedLanguage();
    }

    // ЗАГРУЗКА СОХРАНЕННОГО ЯЗЫКА
    private void LoadSavedLanguage()
    {
        if (PlayerPrefs.HasKey(LANGUAGE_SAVE_KEY))
        {
            // Загружаем сохраненный язык
            string savedLanguage = PlayerPrefs.GetString(LANGUAGE_SAVE_KEY, defaultLanguage.ToString());

            // Парсим строку обратно в SystemLanguage
            if (System.Enum.TryParse<SystemLanguage>(savedLanguage, out SystemLanguage loadedLanguage))
            {
                currentLanguage = loadedLanguage;
                Debug.Log($"Loaded saved language: {loadedLanguage}");
            }
            else
            {
                currentLanguage = defaultLanguage;
                Debug.LogWarning($"Failed to parse saved language: {savedLanguage}, using default");
            }
        }
        else
        {
            // Если сохраненного языка нет, используем системный язык
            currentLanguage = GetSystemLanguage();
            Debug.Log($"No saved language found, using system language: {currentLanguage}");
        }

        // Устанавливаем выбранный язык
        SetLanguage(currentLanguage);
    }

    // ОПРЕДЕЛЕНИЕ СИСТЕМНОГО ЯЗЫКА С ФИЛЬТРАЦИЕЙ
    private SystemLanguage GetSystemLanguage()
    {
        SystemLanguage systemLang = Application.systemLanguage;

        // Поддерживаем только русский и английский, остальное - английский по умолчанию
        if (systemLang == SystemLanguage.Russian)
        {
            return SystemLanguage.Russian;
        }
        else
        {
            return SystemLanguage.English;
        }
    }

    // СОХРАНЕНИЕ ВЫБРАННОГО ЯЗЫКА
    private void SaveLanguage(SystemLanguage language)
    {
        PlayerPrefs.SetString(LANGUAGE_SAVE_KEY, language.ToString());
        PlayerPrefs.Save();
        Debug.Log($"Language saved: {language}");
    }

    // ГЛАВНАЯ ФУНКЦИЯ ДЛЯ СМЕНЫ ЯЗЫКА
    public void SetLanguage(SystemLanguage language)
    {
        Locale locale = null;

        // ОСОБАЯ ЛОГИКА ДЛЯ АНГЛИЙСКОГО ЯЗЫКА - используем en-GB
        if (language == SystemLanguage.English)
        {
            locale = LocalizationSettings.AvailableLocales.GetLocale("en-GB");
            if (locale == null)
            {
                Debug.LogWarning("en-GB locale not found, trying default English...");
                locale = LocalizationSettings.AvailableLocales.GetLocale(language);
            }
        }
        else
        {
            // Для остальных языков используем стандартный поиск
            locale = LocalizationSettings.AvailableLocales.GetLocale(language);
        }

        if (locale != null)
        {
            LocalizationSettings.SelectedLocale = locale;
            currentLanguage = language;

            // СОХРАНЯЕМ ВЫБОР ЯЗЫКА
            SaveLanguage(language);

            Debug.Log($"Language changed to: {language} using locale: {locale.Identifier.Code}");

            // Обновляем ВСЕ тексты в игре
            UpdateAllTexts();
            OnLanguageChanged?.Invoke(language);
        }
        else
        {
            Debug.LogWarning($"Locale for language {language} not found!");

            // Отладочная информация о доступных локалях
            Debug.Log("Available locales:");
            foreach (var availableLocale in LocalizationSettings.AvailableLocales.Locales)
            {
                Debug.Log($" - {availableLocale.Identifier.Code}");
            }
        }
    }

    public void SetEnglish()
    {
        SetLanguage(SystemLanguage.English);
    }

    public void SetRussian()
    {
        SetLanguage(SystemLanguage.Russian);
    }

    public void ToggleLanguage()
    {
        var newLang = currentLanguage == SystemLanguage.Russian ? SystemLanguage.English : SystemLanguage.Russian;
        SetLanguage(newLang);
    }

    // Регистрация объектов для автоматического обновления
    public void RegisterLocalizable(ILocalizable localizable)
    {
        if (!localizableObjects.Contains(localizable))
        {
            localizableObjects.Add(localizable);
        }
    }

    public void UnregisterLocalizable(ILocalizable localizable)
    {
        localizableObjects.Remove(localizable);
    }

    // ОБНОВЛЕНИЕ ВСЕХ ТЕКСТОВ В ИГРЕ
    private void UpdateAllTexts()
    {
        // Обновляем все зарегистрированные объекты
        foreach (var localizable in localizableObjects)
        {
            localizable.OnLanguageChanged(currentLanguage);
        }

        // Принудительно обновляем LocalizedString
        RefreshAllLocalizedStrings();
    }

    private void RefreshAllLocalizedStrings()
    {
        // Эта функция заставляет все LocalizedString перезагрузиться
        var tempLocale = LocalizationSettings.SelectedLocale;
        LocalizationSettings.SelectedLocale = null;
        LocalizationSettings.SelectedLocale = tempLocale;
    }

    public SystemLanguage GetCurrentLanguage()
    {
        return currentLanguage;
    }

    public bool IsRussianLanguage()
    {
        return currentLanguage == SystemLanguage.Russian;
    }

    // МЕТОД ДЛЯ СБРОСА ЯЗЫКА (для тестирования)
    public void ResetLanguageToDefault()
    {
        PlayerPrefs.DeleteKey(LANGUAGE_SAVE_KEY);
        PlayerPrefs.Save();
        SetLanguage(defaultLanguage);
        Debug.Log("Language reset to default");
    }

    // МЕТОД ДЛЯ ПРОВЕРКИ СОХРАНЕННОГО ЯЗЫКА
    public string GetSavedLanguageInfo()
    {
        if (PlayerPrefs.HasKey(LANGUAGE_SAVE_KEY))
        {
            return $"Saved language: {PlayerPrefs.GetString(LANGUAGE_SAVE_KEY)}";
        }
        else
        {
            return "No language saved, using default";
        }
    }

    // ДОБАВЛЕНО: Метод для проверки доступности локалей
    public void DebugAvailableLocales()
    {
        Debug.Log("=== AVAILABLE LOCALES ===");
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            Debug.Log($"Code: '{locale.Identifier.Code}' | System: {GetSystemLanguageForLocale(locale)}");
        }
        Debug.Log("==========================");
    }

    // ДОБАВЛЕНО: Вспомогательный метод для определения SystemLanguage
    private SystemLanguage GetSystemLanguageForLocale(Locale locale)
    {
        string code = locale.Identifier.Code;
        if (code == "en-GB" || code == "en" || code == "en-US")
            return SystemLanguage.English;
        else if (code == "ru")
            return SystemLanguage.Russian;
        else
            return SystemLanguage.Unknown;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}

// Интерфейс для всех объектов, которые нужно обновлять при смене языка
public interface ILocalizable
{
    void OnLanguageChanged(SystemLanguage language);
}