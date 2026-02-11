using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class EventManager : MonoBehaviour, ILocalizable
{
    public List<EventNode> eventNodes;
    public InventoryManafer inventoryManager;
    public MazementScript mazementScript;
    public TextMeshProUGUI displayText;
    public GameObject choicesPanel;
    public Button choiceButtonPrefab;

    public int currentNodeIndex = -1;
    public List<ItemID> currentUsedItems = new List<ItemID>();

    // Резервная копия всех нодов
    private List<EventNode> eventNodesBackup = new List<EventNode>();

    private void Start()
    {
        // Регистрируемся в менеджере локализации
        LocalizationManager.Instance.RegisterLocalizable(this);

        // Создаем резервную копию всех нодов
        CreateEventNodesBackup();
    }

    private void OnDestroy()
    {
        // Отписываемся при уничтожении
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.UnregisterLocalizable(this);
    }

    // Создание глубокой копии всех нодов
    private void CreateEventNodesBackup()
    {
        eventNodesBackup.Clear();

        foreach (var originalNode in eventNodes)
        {
            // Создаем глубокую копию нода
            EventNode backupNode = new EventNode();

            // Копируем основные поля
            backupNode.defaultText = CopyLocalizedText(originalNode.defaultText);
            backupNode.nodeEnterCalled = originalNode.nodeEnterCalled;
            backupNode.onNodeEnter = originalNode.onNodeEnter;

            // Копируем defaultChoices
            backupNode.defaultChoices = new List<EventChoice>();
            foreach (var originalChoice in originalNode.defaultChoices)
            {
                EventChoice backupChoice = CopyEventChoice(originalChoice);
                backupNode.defaultChoices.Add(backupChoice);
            }

            // Копируем itemVariants
            backupNode.itemVariants = new List<ItemBasedVariant>();
            foreach (var originalVariant in originalNode.itemVariants)
            {
                ItemBasedVariant backupVariant = CopyItemBasedVariant(originalVariant);
                backupNode.itemVariants.Add(backupVariant);
            }

            eventNodesBackup.Add(backupNode);
        }

        Debug.Log($"Created backup of {eventNodesBackup.Count} event nodes");
    }

    // Функция восстановления всех нодов из резервной копии
    public void RestoreAllEventNodes()
    {
        if (eventNodesBackup.Count == 0)
        {
            Debug.LogWarning("No backup found to restore from");
            return;
        }

        // Очищаем текущие ноды
        eventNodes.Clear();

        // Восстанавливаем из резервной копии
        foreach (var backupNode in eventNodesBackup)
        {
            EventNode restoredNode = new EventNode();

            // Восстанавливаем основные поля
            restoredNode.defaultText = CopyLocalizedText(backupNode.defaultText);
            restoredNode.nodeEnterCalled = backupNode.nodeEnterCalled;
            restoredNode.onNodeEnter = backupNode.onNodeEnter;

            // Восстанавливаем defaultChoices
            restoredNode.defaultChoices = new List<EventChoice>();
            foreach (var backupChoice in backupNode.defaultChoices)
            {
                EventChoice restoredChoice = CopyEventChoice(backupChoice);
                restoredNode.defaultChoices.Add(restoredChoice);
            }

            // Восстанавливаем itemVariants
            restoredNode.itemVariants = new List<ItemBasedVariant>();
            foreach (var backupVariant in backupNode.itemVariants)
            {
                ItemBasedVariant restoredVariant = CopyItemBasedVariant(backupVariant);
                restoredNode.itemVariants.Add(restoredVariant);
            }

            eventNodes.Add(restoredNode);
        }

        Debug.Log($"Restored {eventNodes.Count} event nodes from backup");

        // Также сбрасываем текущее состояние
        currentNodeIndex = -1;
        currentUsedItems.Clear();
    }

    // Вспомогательные методы для глубокого копирования

    private LocalizedText CopyLocalizedText(LocalizedText original)
    {
        if (original == null) return null;

        return new LocalizedText
        {
            russianText = original.russianText,
            englishText = original.englishText
        };
    }

    private EventChoice CopyEventChoice(EventChoice original)
    {
        if (original == null) return null;

        EventChoice copy = new EventChoice
        {
            choiceText = CopyLocalizedText(original.choiceText),
            nextNodeIndex = original.nextNodeIndex,
            moneyCost = original.moneyCost,
            itemRequirements = CopyItemRequirements(original.itemRequirements),
            ChoiseEffect = original.ChoiseEffect
        };

        return copy;
    }

    private ItemBasedVariant CopyItemBasedVariant(ItemBasedVariant original)
    {
        if (original == null) return null;

        ItemBasedVariant copy = new ItemBasedVariant
        {
            alternativeText = CopyLocalizedText(original.alternativeText),
            itemRequirements = CopyItemRequirements(original.itemRequirements)
        };

        // Копируем alternativeChoices
        copy.alternativeChoices = new List<EventChoice>();
        foreach (var choice in original.alternativeChoices)
        {
            copy.alternativeChoices.Add(CopyEventChoice(choice));
        }

        return copy;
    }

    private ItemRequirement CopyItemRequirements(ItemRequirement original)
    {
        if (original == null) return null;

        ItemRequirement copy = new ItemRequirement
        {
            consumesItems = original.consumesItems,
            allOfThese = new List<ItemID>(original.allOfThese),
            anyOfThese = new List<ItemID>(original.anyOfThese)
        };

        return copy;
    }

    // Реализация интерфейса ILocalizable
    public void OnLanguageChanged(SystemLanguage language)
    {
        RefreshEventTexts(); // ← ОБНОВЛЯЕМ ТЕКСТЫ ПРИ СМЕНЕ ЯЗЫКА
    }

    // ИСПРАВЛЕННЫЙ метод получения текста
    private string GetLocalizedText(LocalizedText textData)
    {
        if (textData == null) return "";

        // Используем LocalizationManager для определения языка
        if (LocalizationManager.Instance.IsRussianLanguage())
        {
            return textData.russianText;
        }
        else
        {
            return textData.englishText;
        }
    }

    private ItemBasedVariant FindApplicableVariant(EventNode node)
    {
        foreach (var variant in node.itemVariants)
        {
            if (CheckItemRequirementsForVariant(variant))
            {
                return variant;
            }
        }
        return null;
    }

    public void UseItems(ItemID itemID)
    {
        AddItemToCurrentUse(itemID);

        // ДОБАВЛЕНО: вывод всего списка использованных предметов
        Debug.Log($"Использованные предметы: {GetCurrentUsedItemsList()}");

        DisplayCurrentNode();
    }

    // ДОБАВЛЕНО: метод для получения строки со списком использованных предметов
    private string GetCurrentUsedItemsList()
    {
        if (currentUsedItems.Count == 0)
        {
            return "список пуст";
        }

        List<string> itemNames = new List<string>();
        foreach (var itemID in currentUsedItems)
        {
            itemNames.Add(itemID.ToString());
        }

        return string.Join(", ", itemNames);
    }

    public void AddItemToCurrentUse(ItemID itemID)
    {
        if (!currentUsedItems.Contains(itemID))
        {
            currentUsedItems.Add(itemID);
        }
    }

    public void ClearCurrentUsedItems()
    {
        currentUsedItems.Clear();
    }

    public void StartEvent(int startNodeIndex)
    {
        mazementScript.eventsReload();
        currentNodeIndex = startNodeIndex;
        DisplayCurrentNode();
    }

    public void DisplayCurrentNode()
    {
        if (currentNodeIndex < 0 || currentNodeIndex >= eventNodes.Count)
        {
            mazementScript.isInEvent = false;
            return;
        }

        mazementScript.isInEvent = true;
        EventNode currentNode = eventNodes[currentNodeIndex];

        // ВЫЗЫВАЕМ onNodeEnter ТОЛЬКО ПРИ ПЕРВОМ ЗАХОДЕ В УЗЕЛ
        // Нужно отслеживать, был ли уже вызван onNodeEnter для текущего узла
        if (!currentNode.nodeEnterCalled && currentNodeIndex!=5)
        {
            currentNode.onNodeEnter?.Invoke();
            currentNode.nodeEnterCalled = true;
        }

        if (currentNodeIndex == 5)
        {
            currentNode.onNodeEnter?.Invoke();
        }

        // остальной код без изменений...
        ItemBasedVariant variant = FindApplicableVariant(currentNode);

        if (variant != null && currentUsedItems.Count > 0)
        {
            // Используем текст для варианта
            string variantText = GetLocalizedText(variant.alternativeText);
            displayText.text = variantText;

            ClearChoices();
            CreateChoiceButtons(variant.alternativeChoices);

            if (variant.itemRequirements.consumesItems)
            {
                // Удаляем обязательные предметы
                foreach (var itemID in variant.itemRequirements.allOfThese)
                {
                    RemoveItemFromInventory(itemID);
                }
                // Удаляем любой из предметов (первый найденный)
                foreach (var itemID in variant.itemRequirements.anyOfThese)
                {
                    if (HasItemInInventory(itemID))
                    {
                        RemoveItemFromInventory(itemID);
                        break;
                    }
                }
            }
        }
        else
        {
            // Используем текст по умолчанию
            string defaultText = GetLocalizedText(currentNode.defaultText);
            displayText.text = defaultText;

            // Очищаем старые кнопки выбора
            ClearChoices();

            // Создаем новые кнопки выбора
            CreateChoiceButtons(currentNode.defaultChoices);
        }
    }

    private void ClearChoices()
    {
        foreach (Transform child in choicesPanel.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void CreateChoiceButtons(List<EventChoice> choices)
    {
        // Очищаем панель перед созданием новых кнопок
        ClearChoices();

        // Создаем вертикальный layout group для автоматического расположения кнопок
        var layoutGroup = choicesPanel.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = choicesPanel.AddComponent<VerticalLayoutGroup>();
            layoutGroup.childAlignment = TextAnchor.MiddleCenter;
            layoutGroup.spacing = 2f;
            layoutGroup.padding = new RectOffset(10, 10, 10, 10);
        }

        // Создаем контентный размер фиттер
        var contentFitter = choicesPanel.GetComponent<ContentSizeFitter>();
        if (contentFitter == null)
        {
            contentFitter = choicesPanel.AddComponent<ContentSizeFitter>();
            contentFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        foreach (var choice in choices)
        {
            Button choiceButton = Instantiate(choiceButtonPrefab, choicesPanel.transform);

            // Получаем текст для выбора
            string choiceText = GetLocalizedText(choice.choiceText);

            // Используем TextMeshProUGUI для кнопки
            TextMeshProUGUI buttonText = choiceButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = choiceText;
            }
            else
            {
                // Fallback для обычного Text
                Text legacyText = choiceButton.GetComponentInChildren<Text>();
                if (legacyText != null)
                {
                    legacyText.text = choiceText;
                }
            }

            // Настраиваем размер кнопки
            var buttonLayout = choiceButton.GetComponent<LayoutElement>();
            if (buttonLayout == null)
            {
                buttonLayout = choiceButton.gameObject.AddComponent<LayoutElement>();
                buttonLayout.minHeight = 30f;
                buttonLayout.preferredWidth = 160f;
            }

            choiceButton.interactable = true;
            choiceButton.onClick.AddListener(() => OnChoiceSelected(choice));
        }
    }

    private void OnChoiceSelected(EventChoice choice)
    {
        bool hasRequiredItems = CheckItemRequirements(choice.itemRequirements);

        if (!hasRequiredItems)
        {
            // ДОБАВЛЕНО: показываем сообщение о недостающих предметах только при попытке выбора
            eventNodes[58].defaultChoices[0].nextNodeIndex = currentNodeIndex;
            currentNodeIndex = 58;
            DisplayCurrentNode();
            return;
        }

        if (choice.moneyCost > 0)
        {
            if (mazementScript == null)
            {
                Debug.LogError("MazementScript reference is missing!");
                return;
            }

            if (mazementScript.money < choice.moneyCost)
            {
                StartEvent(57);
                return; // Недостаточно денег, прерываем выполнение
            }

            // Списываем деньги
            mazementScript.Money(-choice.moneyCost);
        }

        if (choice.itemRequirements.consumesItems)
        {
            // Удаляем все обязательные предметы
            foreach (var itemID in choice.itemRequirements.allOfThese)
            {
                RemoveItemFromInventory(itemID);
            }

            // Удаляем первый найденный предмет из "любого из" списка
            foreach (var itemID in choice.itemRequirements.anyOfThese)
            {
                if (HasItemInInventory(itemID))
                {
                    RemoveItemFromInventory(itemID);
                    break;
                }
            }
        }

        if (currentNodeIndex >= 0 && currentNodeIndex < eventNodes.Count)
        {
            eventNodes[currentNodeIndex].nodeEnterCalled = false;
        }

        // Вызываем эффект выбора
        choice.ChoiseEffect?.Invoke();

        currentNodeIndex = choice.nextNodeIndex;
        currentUsedItems.Clear();
        DisplayCurrentNode();
    }

    private bool HasItemInInventory(ItemID itemID)
    {
        // Проверяем через словарь inventoryManager.itemButtonMap
        if (inventoryManager.itemButtonMap.TryGetValue(itemID, out GameObject mainButton))
        {
            // Получаем дублированный GameObject из второго словаря
            if (inventoryManager.buttonToDuplicateMap.TryGetValue(mainButton, out GameObject duplicateButton))
            {
                // Ищем дублированный объект в инвентаре
                foreach (var item in inventoryManager.items)
                {
                    if (item == duplicateButton)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private void RemoveItemFromInventory(ItemID itemID)
    {
        // Получаем основной GameObject предмета из словаря
        if (inventoryManager.itemButtonMap.TryGetValue(itemID, out GameObject mainButton))
        {
            // Получаем дублированный GameObject из второго словаря
            if (inventoryManager.buttonToDuplicateMap.TryGetValue(mainButton, out GameObject duplicateButton))
            {
                // Ищем дублированный объект в инвентаре
                for (int i = inventoryManager.items.Count - 1; i >= 0; i--)
                {
                    if (inventoryManager.items[i] == duplicateButton)
                    {
                        inventoryManager.RemoveItem(i);
                        Debug.Log($"Удален предмет {itemID} из ячейки {i}");
                        return;
                    }
                }
            }
        }

        Debug.LogWarning($"Предмет {itemID} не найден в инвентаре");
    }

    private bool CheckItemRequirements(ItemRequirement requirements)
    {
        // Проверяем обязательные предметы
        foreach (var itemID in requirements.allOfThese)
        {
            if (!HasItemInInventory(itemID))
            {
                // УБРАНО: автоматический переход к событию 58
                return false;
            }
        }

        // Проверяем предметы по принципу "любой из"
        if (requirements.anyOfThese.Count > 0)
        {
            bool hasAny = false;
            foreach (var itemID in requirements.anyOfThese)
            {
                if (HasItemInInventory(itemID))
                {
                    hasAny = true;
                    break;
                }
            }
            if (!hasAny)
            {
                // УБРАНО: автоматический переход к событию 58
                return false;
            }
        }

        return true;
    }

    private bool CheckItemRequirementsForVariant(ItemBasedVariant variant)
    {
        // Проверяем обязательные предметы - все должны быть в currentUsedItems
        foreach (var itemID in variant.itemRequirements.allOfThese)
        {
            if (!currentUsedItems.Contains(itemID))
                return false;
        }

        // Проверяем предметы по принципу "любой из" - хотя бы один должен быть в currentUsedItems
        if (variant.itemRequirements.anyOfThese.Count > 0)
        {
            bool hasAny = false;
            foreach (var itemID in variant.itemRequirements.anyOfThese)
            {
                if (currentUsedItems.Contains(itemID))
                {
                    hasAny = true;
                    break;
                }
            }
            if (!hasAny) return false;
        }

        return true;
    }

    // Метод для принудительного обновления текстов событий
    public void RefreshEventTexts()
    {
        if (currentNodeIndex >= 0 && currentNodeIndex < eventNodes.Count)
        {
            DisplayCurrentNode();
        }
    }

}