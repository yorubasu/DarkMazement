using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class AchievementManager : MonoBehaviour
{
    [System.Serializable]
    public class AchievementData
    {
        public string nameRussian;
        public string nameEnglish;
        public string descriptionRussian;
        public string descriptionEnglish;
    }

    [System.Serializable]
    public class Achievement
    {
        public string id;
        public AchievementData data;
        public bool isUnlocked;
    }

    [Header("Achievement References")]
    public GameObject achievementPanel;
    public TextMeshProUGUI achievementNameText;
    public TextMeshProUGUI achievementDescriptionText;
    public float slideDistance = 160f;
    public float slideDuration = 0.5f;
    public float displayDuration = 3f;

    [Header("Achievement Data")]
    public List<Achievement> achievements = new List<Achievement>();

    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private bool isShowingAchievement = false;
    private Queue<string> achievementQueue = new Queue<string>();

    // Achievement IDs
    public const string ACH_WRATH_AMULET = "wrath_amulet";
    public const string ACH_GREED_AMULET = "greed_amulet";
    public const string ACH_PRIDE_AMULET = "pride_amulet";
    public const string ACH_LAZINESS_AMULET = "laziness_amulet";
    public const string ACH_GLUTTONY_AMULET = "gluttony_amulet";
    public const string ACH_ENVY_AMULET = "envy_amulet";
    public const string ACH_LUST_AMULET = "lust_amulet";
    public const string ACH_END_GAME = "end_game";

    private void Start()
    {
        InitializeAchievements();

        if (achievementPanel != null)
        {
            originalPosition = achievementPanel.transform.position;
            targetPosition = originalPosition + Vector3.down * slideDistance;
            achievementPanel.SetActive(false);
        }

        //ResetAllAchievements();
    }

    private void InitializeAchievements()
    {
        if (achievements.Count == 0)
        {
            achievements = new List<Achievement>
            {
                new Achievement
                {
                    id = ACH_WRATH_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Самоконтроль",
                        nameEnglish = "Self-Control",
                        descriptionRussian = "Получите Амулет Гнева",
                        descriptionEnglish = "Obtain the Wrath Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_GREED_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Удачная сделка",
                        nameEnglish = "A Good Deal",
                        descriptionRussian = "Получите Амулет Жадности",
                        descriptionEnglish = "Obtain the Greed Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_PRIDE_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Солнечный король",
                        nameEnglish = "Sun King",
                        descriptionRussian = "Получите Амулет Гордыни",
                        descriptionEnglish = "Obtain the Pride Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_LAZINESS_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Очнись!",
                        nameEnglish = "Wake Up!",
                        descriptionRussian = "Получите Амулет Лени",
                        descriptionEnglish = "Obtain the Laziness Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_GLUTTONY_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Любимец Гулака",
                        nameEnglish = "Gulak's Favorite",
                        descriptionRussian = "Получите Амулет Чревоугодия",
                        descriptionEnglish = "Obtain the Gluttony Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_ENVY_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Самый верный слушатель",
                        nameEnglish = "The Most Faithful Listener",
                        descriptionRussian = "Получите Амулет Зависти",
                        descriptionEnglish = "Obtain the Envy Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_LUST_AMULET,
                    data = new AchievementData
                    {
                        nameRussian = "Инквизитор",
                        nameEnglish = "Inquisitor",
                        descriptionRussian = "Получите Амулет Похоти",
                        descriptionEnglish = "Obtain the Lust Amulet"
                    }
                },
                new Achievement
                {
                    id = ACH_END_GAME,
                    data = new AchievementData
                    {
                        nameRussian = "Конец?",
                        nameEnglish = "The end?",
                        descriptionRussian = "Завершите игру",
                        descriptionEnglish = "Complete the game"
                    }
                }
            };
        }

        LoadAchievements();
    }

    public void UnlockAchievement(string achievementId)
    {
        achievementPanel.SetActive(true);
        Achievement achievement = achievements.Find(a => a.id == achievementId);

        if (achievement != null && !achievement.isUnlocked)
        {
            achievement.isUnlocked = true;
            SaveAchievements();

            achievementQueue.Enqueue(achievementId);

            if (!isShowingAchievement)
            {
                StartCoroutine(ShowAchievementCoroutine());
            }
        }
    }

    private IEnumerator ShowAchievementCoroutine()
    {
        isShowingAchievement = true;

        while (achievementQueue.Count > 0)
        {
            string achievementId = achievementQueue.Dequeue();
            Achievement achievement = achievements.Find(a => a.id == achievementId);

            if (achievement != null)
            {
                UpdateAchievementText(achievement);
                achievementPanel.SetActive(true);

                yield return StartCoroutine(SlidePanel(originalPosition, targetPosition, slideDuration));
                yield return new WaitForSeconds(displayDuration);
                yield return StartCoroutine(SlidePanel(targetPosition, originalPosition, slideDuration));

                achievementPanel.SetActive(false);
            }

            if (achievementQueue.Count > 0)
            {
                yield return new WaitForSeconds(0.5f);
            }
        }

        isShowingAchievement = false;
    }

    private IEnumerator SlidePanel(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            achievementPanel.transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }

        achievementPanel.transform.position = to;
    }

    private void UpdateAchievementText(Achievement achievement)
    {
        if (achievementNameText != null && achievementDescriptionText != null)
        {
            // Определяем язык на основе текущих настроек
            bool isRussian = IsRussianLanguage();

            achievementNameText.text = isRussian ? achievement.data.nameRussian : achievement.data.nameEnglish;
            achievementDescriptionText.text = isRussian ? achievement.data.descriptionRussian : achievement.data.descriptionEnglish;
        }
    }

    private bool IsRussianLanguage()
    {
        // Определяем язык на основе вашей системы локализации
        // Если у вас есть доступ к LocalizationManager, используйте его
        if (LocalizationManager.Instance != null)
        {
            return LocalizationManager.Instance.IsRussianLanguage();
        }

        // Запасной вариант - проверка системного языка
        return Application.systemLanguage == SystemLanguage.Russian;
    }

    private void SaveAchievements()
    {
        foreach (var achievement in achievements)
        {
            PlayerPrefs.SetInt($"achievement_{achievement.id}", achievement.isUnlocked ? 1 : 0);
        }
        PlayerPrefs.Save();
    }

    private void LoadAchievements()
    {
        foreach (var achievement in achievements)
        {
            achievement.isUnlocked = PlayerPrefs.GetInt($"achievement_{achievement.id}", 0) == 1;
        }
    }

    public bool IsAchievementUnlocked(string achievementId)
    {
        Achievement achievement = achievements.Find(a => a.id == achievementId);
        return achievement?.isUnlocked ?? false;
    }

    // Функция для сброса всех ачивок (для дебага)
    [ContextMenu("Reload")]
    public void ResetAllAchievements()
    {
        foreach (var achievement in achievements)
        {
            achievement.isUnlocked = false;
            PlayerPrefs.DeleteKey($"achievement_{achievement.id}");
        }

        // Очищаем очередь показа ачивок
        achievementQueue.Clear();

        // Сохраняем изменения
        PlayerPrefs.Save();

        Debug.Log("Все ачивки сброшены!");
    }

    // Функция для разблокировки всех ачивок (также может быть полезна для тестирования)
    public void UnlockAllAchievements()
    {
        foreach (var achievement in achievements)
        {
            if (!achievement.isUnlocked)
            {
                achievement.isUnlocked = true;
                PlayerPrefs.SetInt($"achievement_{achievement.id}", 1);
            }
        }

        PlayerPrefs.Save();
        Debug.Log("Все ачивки разблокированы!");
    }
}