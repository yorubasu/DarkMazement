using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

public enum ItemID
{
    None = 0,
    WrathAmulet = 1,
    ValorProof = 2,
    GreedAmulet = 3,
    StrongBillet = 4,
    PrideAmulet = 5,
    DemonHorse = 6,
    AncientFolio = 7,
    MythicalSword = 8,
    MagicBow = 9,
    ReinforcedSpear = 10,
    KingsDaggers = 11,
    MonstersCover = 12,
    Key = 13,
    SimpleBillet = 14,
    ExquisiteBillet = 15,
    Lamp = 16,
    MagicStaff = 17,
    Saddle = 18,
    Pickaxe = 19,
    Spear = 20,
    Bow = 21,
    Sword = 22,
    Flask = 23,
    Stone = 24,
    MagicCrystal = 25,
    VoodooDoll = 26,
    ChangeableAlesh = 27,
    LazinessAmulet = 28,
    GluttonyAmulet = 29,
    SimpleStaff = 30,
    DarknessHand = 31,
    SealedSun = 32,
    Corpse = 33,
    CursedBlade = 34,
    EnvyAmulet = 35,
    LustAmulet = 36,
    LovePotion = 37,
    ArchmageEquipment = 38,
    Chalk = 39  // Добавлен новый предмет
}

public class InventoryManafer : MonoBehaviour, ILocalizable
{
    public int inventory_limit = 6;
    public int inventory_count = 0;

    public MazementScript MazementScript;

    public List<GameObject> items = new List<GameObject>(new GameObject[10]);
    public List<Vector3> coordinates = new List<Vector3>(new Vector3[10]);

    [Header("UI References")]
    public TextMeshProUGUI itemDescriptionText;

    // Кнопки предметов (построчный ввод)
    [Header("Item Buttons")]
    public GameObject wrathAmuletButton;
    public GameObject valorProofButton;
    public GameObject greedAmuletButton;
    public GameObject strongBilletButton;
    public GameObject prideAmuletButton;
    public GameObject demonHorseButton;
    public GameObject ancientFolioButton;
    public GameObject mythicalSwordButton;
    public GameObject magicBowButton;
    public GameObject reinforcedSpearButton;
    public GameObject kingsDaggersButton;
    public GameObject monstersCoverButton;
    public GameObject keyButton;
    public GameObject simpleBilletButton;
    public GameObject exquisiteBilletButton;
    public GameObject lampButton;
    public GameObject magicStaffButton;
    public GameObject saddleButton;
    public GameObject pickaxeButton;
    public GameObject spearButton;
    public GameObject bowButton;
    public GameObject swordButton;
    public GameObject flaskButton;
    public GameObject stoneButton;
    public GameObject magicCrystalButton;
    public GameObject voodooDollButton;
    public GameObject changeableAleshButton;
    public GameObject lazinessAmuletButton;
    public GameObject gluttonyAmuletButton;
    public GameObject simpleStaffButton;
    public GameObject darknessHandButton;
    public GameObject sealedSunButton;
    public GameObject corpseButton;
    public GameObject cursedBladeButton;
    public GameObject envyAmuletButton;
    public GameObject lustAmuletButton;
    public GameObject lovePotionButton;
    public GameObject archmageEquipmentButton;
    public GameObject chalkButton;  // Добавлена кнопка для мела

    // 1. ПРОДУБЛИРОВАННЫЙ СПИСОК ОБЪЕКТОВ
    [Header("Duplicate Item Buttons")]
    public GameObject wrathAmuletButtonDuplicate;
    public GameObject valorProofButtonDuplicate;
    public GameObject greedAmuletButtonDuplicate;
    public GameObject strongBilletButtonDuplicate;
    public GameObject prideAmuletButtonDuplicate;
    public GameObject demonHorseButtonDuplicate;
    public GameObject ancientFolioButtonDuplicate;
    public GameObject mythicalSwordButtonDuplicate;
    public GameObject magicBowButtonDuplicate;
    public GameObject reinforcedSpearButtonDuplicate;
    public GameObject kingsDaggersButtonDuplicate;
    public GameObject monstersCoverButtonDuplicate;
    public GameObject keyButtonDuplicate;
    public GameObject simpleBilletButtonDuplicate;
    public GameObject exquisiteBilletButtonDuplicate;
    public GameObject lampButtonDuplicate;
    public GameObject magicStaffButtonDuplicate;
    public GameObject saddleButtonDuplicate;
    public GameObject pickaxeButtonDuplicate;
    public GameObject spearButtonDuplicate;
    public GameObject bowButtonDuplicate;
    public GameObject swordButtonDuplicate;
    public GameObject flaskButtonDuplicate;
    public GameObject stoneButtonDuplicate;
    public GameObject magicCrystalButtonDuplicate;
    public GameObject voodooDollButtonDuplicate;
    public GameObject changeableAleshButtonDuplicate;
    public GameObject lazinessAmuletButtonDuplicate;
    public GameObject gluttonyAmuletButtonDuplicate;
    public GameObject simpleStaffButtonDuplicate;
    public GameObject darknessHandButtonDuplicate;
    public GameObject sealedSunButtonDuplicate;
    public GameObject corpseButtonDuplicate;
    public GameObject cursedBladeButtonDuplicate;
    public GameObject envyAmuletButtonDuplicate;
    public GameObject lustAmuletButtonDuplicate;
    public GameObject lovePotionButtonDuplicate;
    public GameObject archmageEquipmentButtonDuplicate;
    public GameObject chalkButtonDuplicate;

    public Dictionary<ItemID, GameObject> itemButtonMap;

    // 2. СОЗДАН СЛОВАРЬ, ГДЕ КЛЮЧИ - ПЕРВЫЕ ОБЪЕКТЫ, ЗНАЧЕНИЯ - ВТОРЫЕ ОБЪЕКТЫ
    public Dictionary<GameObject, GameObject> buttonToDuplicateMap;

    // Текущий активный предмет
    public ItemID activeItem = ItemID.None;
    private bool isSubscribed = false;

    [Header("Localization")]
    [SerializeField] private LocalizedStringTable localizationTable;
    private StringTable currentLocalizationTable;

    private void Start()
    {
        Initialize();
        InitializeButtonDictionary(); // Инициализируем словарь кнопок
        LocalizationManager.Instance.RegisterLocalizable(this);
        LoadStringTable();

        // Принудительно устанавливаем тексты кнопок
        ForceSetButtonTexts();
        ForceSetDuplicateButtonTexts(); // Устанавливаем тексты для дублированных кнопок
    }

    private void OnDestroy()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.UnregisterLocalizable(this);
    }

    public void OnLanguageChanged(SystemLanguage language)
    {
        LoadStringTable();
        UpdateActiveItemDescription();

        // Принудительно обновляем тексты кнопок при смене языка
        ForceSetButtonTexts();
        ForceSetDuplicateButtonTexts(); // Обновляем тексты для дублированных кнопок
    }

    private async void LoadStringTable()
    {
        if (localizationTable != null)
        {
            var tableLoading = localizationTable.GetTableAsync();
            await tableLoading.Task;
            currentLocalizationTable = tableLoading.Result;
        }
    }

    // 2. ИНИЦИАЛИЗАЦИЯ СЛОВАРЯ КНОПОК
    private void InitializeButtonDictionary()
    {
        buttonToDuplicateMap = new Dictionary<GameObject, GameObject>
        {
            { wrathAmuletButton, wrathAmuletButtonDuplicate },
            { valorProofButton, valorProofButtonDuplicate },
            { greedAmuletButton, greedAmuletButtonDuplicate },
            { strongBilletButton, strongBilletButtonDuplicate },
            { prideAmuletButton, prideAmuletButtonDuplicate },
            { demonHorseButton, demonHorseButtonDuplicate },
            { ancientFolioButton, ancientFolioButtonDuplicate },
            { mythicalSwordButton, mythicalSwordButtonDuplicate },
            { magicBowButton, magicBowButtonDuplicate },
            { reinforcedSpearButton, reinforcedSpearButtonDuplicate },
            { kingsDaggersButton, kingsDaggersButtonDuplicate },
            { monstersCoverButton, monstersCoverButtonDuplicate },
            { keyButton, keyButtonDuplicate },
            { simpleBilletButton, simpleBilletButtonDuplicate },
            { exquisiteBilletButton, exquisiteBilletButtonDuplicate },
            { lampButton, lampButtonDuplicate },
            { magicStaffButton, magicStaffButtonDuplicate },
            { saddleButton, saddleButtonDuplicate },
            { pickaxeButton, pickaxeButtonDuplicate },
            { spearButton, spearButtonDuplicate },
            { bowButton, bowButtonDuplicate },
            { swordButton, swordButtonDuplicate },
            { flaskButton, flaskButtonDuplicate },
            { stoneButton, stoneButtonDuplicate },
            { magicCrystalButton, magicCrystalButtonDuplicate },
            { voodooDollButton, voodooDollButtonDuplicate },
            { changeableAleshButton, changeableAleshButtonDuplicate },
            { lazinessAmuletButton, lazinessAmuletButtonDuplicate },
            { gluttonyAmuletButton, gluttonyAmuletButtonDuplicate },
            { simpleStaffButton, simpleStaffButtonDuplicate },
            { darknessHandButton, darknessHandButtonDuplicate },
            { sealedSunButton, sealedSunButtonDuplicate },
            { corpseButton, corpseButtonDuplicate },
            { cursedBladeButton, cursedBladeButtonDuplicate },
            { envyAmuletButton, envyAmuletButtonDuplicate },
            { lustAmuletButton, lustAmuletButtonDuplicate },
            { lovePotionButton, lovePotionButtonDuplicate },
            { archmageEquipmentButton, archmageEquipmentButtonDuplicate },
            { chalkButton, chalkButtonDuplicate }
        };
    }

    // НАСИЛЬНАЯ СМЕНА ТЕКСТОВ НА КНОПКАХ
    public void ForceSetButtonTexts()
    {
        // Получаем текущий язык
        bool isRussian = LocalizationManager.Instance != null ? LocalizationManager.Instance.IsRussianLanguage() : true;

        // Устанавливаем тексты для каждой кнопки вручную
        SetButtonText(wrathAmuletButton, isRussian ? "<Амулет гнева>" : "<Amulet of Wrath>");
        SetButtonText(valorProofButton, isRussian ? "<Доказательство доблести>" : "<Proof of Valor>");
        SetButtonText(greedAmuletButton, isRussian ? "<Амулет алчности>" : "<Amulet of Greed>");
        SetButtonText(strongBilletButton, isRussian ? "<Крепкая заготовка>" : "<Sturdy Blank>");
        SetButtonText(prideAmuletButton, isRussian ? "<Амулет гордыни>" : "<Amulet of Pride>");
        SetButtonText(demonHorseButton, isRussian ? "<Лошадь>" : "<Horse>");
        SetButtonText(ancientFolioButton, isRussian ? "<Древний фолиант>" : "<Ancient Tome>");
        SetButtonText(mythicalSwordButton, isRussian ? "<Мифический меч>" : "<Mythical Sword>");
        SetButtonText(magicBowButton, isRussian ? "<Магический лук>" : "<Magic Bow>");
        SetButtonText(reinforcedSpearButton, isRussian ? "<Усиленное копье>" : "<Enhanced Spear>");
        SetButtonText(kingsDaggersButton, isRussian ? "<Кинжалы короля воров>" : "<Daggers of the Thief King>");
        SetButtonText(monstersCoverButton, isRussian ? "<Покров монстра>" : "<Monster's Mantle>");
        SetButtonText(keyButton, isRussian ? "<Ключ>" : "<Key>");
        SetButtonText(simpleBilletButton, isRussian ? "<Простая заготовка>" : "<Simple Blank>");
        SetButtonText(exquisiteBilletButton, isRussian ? "<Изысканная заготовка>" : "<Exquisite Blank>");
        SetButtonText(lampButton, isRussian ? "<Лампа>" : "<Lamp>");
        SetButtonText(magicStaffButton, isRussian ? "<Магический посох>" : "<Magic Staff>");
        SetButtonText(saddleButton, isRussian ? "<Седло>" : "<Saddle>");
        SetButtonText(pickaxeButton, isRussian ? "<Кирка>" : "<Pickaxe>");
        SetButtonText(spearButton, isRussian ? "<Копьё>" : "<Spear>");
        SetButtonText(bowButton, isRussian ? "<Лук>" : "<Bow>");
        SetButtonText(swordButton, isRussian ? "<Меч>" : "<Sword>");
        SetButtonText(flaskButton, isRussian ? "<Склянка>" : "<Flask>");
        SetButtonText(stoneButton, isRussian ? "<Камень>" : "<Stone>");
        SetButtonText(magicCrystalButton, isRussian ? "<Магический кристалл>" : "<Magic Crystal>");
        SetButtonText(voodooDollButton, isRussian ? "<Кукла вуду>" : "<Voodoo Doll>");
        SetButtonText(changeableAleshButton, isRussian ? "<Изменчивая плоть>" : "<Mutable Flesh>");
        SetButtonText(lazinessAmuletButton, isRussian ? "<Амулет лени>" : "<Amulet of Sloth>");
        SetButtonText(gluttonyAmuletButton, isRussian ? "<Амулет чревоугодия>" : "<Amulet of Gluttony>");
        SetButtonText(simpleStaffButton, isRussian ? "<Посох>" : "<Staff>");
        SetButtonText(darknessHandButton, isRussian ? "<Длань тьмы>" : "<Hand of Darkness>");
        SetButtonText(sealedSunButton, isRussian ? "<Запечатанное солнце>" : "<Sealed Sun>");
        SetButtonText(corpseButton, isRussian ? "<Труп>" : "<Corpse>");
        SetButtonText(cursedBladeButton, isRussian ? "<Проклятый клинок>" : "<Cursed Blade>");
        SetButtonText(envyAmuletButton, isRussian ? "<Амулет зависти>" : "<Amulet of Envy>");
        SetButtonText(lustAmuletButton, isRussian ? "<Амулет похоти>" : "<Amulet of Lust>");
        SetButtonText(lovePotionButton, isRussian ? "<Зелье вечной молодости>" : "<Potion of Eternal Youth>");
        SetButtonText(archmageEquipmentButton, isRussian ? "<Снаряжение архимага>" : "<Archmage's Attire>");
        SetButtonText(chalkButton, isRussian ? "<Мел>" : "<Chalk>");  // Добавлен текст для мела
    }

    // НАСИЛЬНАЯ СМЕНА ТЕКСТОВ НА ДУБЛИРОВАННЫХ КНОПКАХ
    public void ForceSetDuplicateButtonTexts()
    {
        // Получаем текущий язык
        bool isRussian = LocalizationManager.Instance != null ? LocalizationManager.Instance.IsRussianLanguage() : true;

        // Устанавливаем тексты для каждой дублированной кнопки вручную
        SetButtonText(wrathAmuletButtonDuplicate, isRussian ? "<Амулет гнева>" : "<Amulet of Wrath>");
        SetButtonText(valorProofButtonDuplicate, isRussian ? "<Доказательство доблести>" : "<Proof of Valor>");
        SetButtonText(greedAmuletButtonDuplicate, isRussian ? "<Амулет алчности>" : "<Amulet of Greed>");
        SetButtonText(strongBilletButtonDuplicate, isRussian ? "<Крепкая заготовка>" : "<Sturdy Blank>");
        SetButtonText(prideAmuletButtonDuplicate, isRussian ? "<Амулет гордыни>" : "<Amulet of Pride>");
        SetButtonText(demonHorseButtonDuplicate, isRussian ? "<Лошадь>" : "<Horse>");
        SetButtonText(ancientFolioButtonDuplicate, isRussian ? "<Древний фолиант>" : "<Ancient Tome>");
        SetButtonText(mythicalSwordButtonDuplicate, isRussian ? "<Мифический меч>" : "<Mythical Sword>");
        SetButtonText(magicBowButtonDuplicate, isRussian ? "<Магический лук>" : "<Magic Bow>");
        SetButtonText(reinforcedSpearButtonDuplicate, isRussian ? "<Усиленное копье>" : "<Enhanced Spear>");
        SetButtonText(kingsDaggersButtonDuplicate, isRussian ? "<Кинжалы короля воров>" : "<Daggers of the Thief King>");
        SetButtonText(monstersCoverButtonDuplicate, isRussian ? "<Покров монстра>" : "<Monster's Mantle>");
        SetButtonText(keyButtonDuplicate, isRussian ? "<Ключ>" : "<Key>");
        SetButtonText(simpleBilletButtonDuplicate, isRussian ? "<Простая заготовка>" : "<Simple Blank>");
        SetButtonText(exquisiteBilletButtonDuplicate, isRussian ? "<Изысканная заготовка>" : "<Exquisite Blank>");
        SetButtonText(lampButtonDuplicate, isRussian ? "<Лампа>" : "<Lamp>");
        SetButtonText(magicStaffButtonDuplicate, isRussian ? "<Магический посох>" : "<Magic Staff>");
        SetButtonText(saddleButtonDuplicate, isRussian ? "<Седло>" : "<Saddle>");
        SetButtonText(pickaxeButtonDuplicate, isRussian ? "<Кирка>" : "<Pickaxe>");
        SetButtonText(spearButtonDuplicate, isRussian ? "<Копьё>" : "<Spear>");
        SetButtonText(bowButtonDuplicate, isRussian ? "<Лук>" : "<Bow>");
        SetButtonText(swordButtonDuplicate, isRussian ? "<Меч>" : "<Sword>");
        SetButtonText(flaskButtonDuplicate, isRussian ? "<Склянка>" : "<Flask>");
        SetButtonText(stoneButtonDuplicate, isRussian ? "<Камень>" : "<Stone>");
        SetButtonText(magicCrystalButtonDuplicate, isRussian ? "<Магический кристалл>" : "<Magic Crystal>");
        SetButtonText(voodooDollButtonDuplicate, isRussian ? "<Кукла вуду>" : "<Voodoo Doll>");
        SetButtonText(changeableAleshButtonDuplicate, isRussian ? "<Изменчивая плоть>" : "<Mutable Flesh>");
        SetButtonText(lazinessAmuletButtonDuplicate, isRussian ? "<Амулет лени>" : "<Amulet of Sloth>");
        SetButtonText(gluttonyAmuletButtonDuplicate, isRussian ? "<Амулет чревоугодия>" : "<Amulet of Gluttony>");
        SetButtonText(simpleStaffButtonDuplicate, isRussian ? "<Посох>" : "<Staff>");
        SetButtonText(darknessHandButtonDuplicate, isRussian ? "<Длань тьмы>" : "<Hand of Darkness>");
        SetButtonText(sealedSunButtonDuplicate, isRussian ? "<Запечатанное солнце>" : "<Sealed Sun>");
        SetButtonText(corpseButtonDuplicate, isRussian ? "<Труп>" : "<Corpse>");
        SetButtonText(cursedBladeButtonDuplicate, isRussian ? "<Проклятый клинок>" : "<Cursed Blade>");
        SetButtonText(envyAmuletButtonDuplicate, isRussian ? "<Амулет зависти>" : "<Amulet of Envy>");
        SetButtonText(lustAmuletButtonDuplicate, isRussian ? "<Амулет похоти>" : "<Amulet of Lust>");
        SetButtonText(lovePotionButtonDuplicate, isRussian ? "<Зелье вечной молодости>" : "<Potion of Eternal Youth>");
        SetButtonText(archmageEquipmentButtonDuplicate, isRussian ? "<Снаряжение архимага>" : "<Archmage's Attire>");
        SetButtonText(chalkButtonDuplicate, isRussian ? "<Мел>" : "<Chalk>");
    }

    // Вспомогательный метод для установки текста кнопки
    private void SetButtonText(GameObject buttonObject, string text)
    {
        if (buttonObject != null)
        {
            TextMeshProUGUI buttonText = buttonObject.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = text;
            }
        }
    }

    private void UpdateActiveItemDescription()
    {
        if (activeItem != ItemID.None && itemDescriptionText != null)
        {
            string description = GetLocalizedItemDescription(activeItem);
            itemDescriptionText.text = description;
        }
    }

    private string GetLocalizedItemDescription(ItemID itemID)
    {
        if (currentLocalizationTable != null)
        {
            int descKeyNumber = (int)itemID;
            string key = $"id{descKeyNumber}_text";

            var localizedEntry = currentLocalizationTable.GetEntry(key);

            if (localizedEntry != null && !string.IsNullOrEmpty(localizedEntry.Value))
            {
                return localizedEntry.Value;
            }
            else
            {
                Debug.LogWarning($"No description found for key: {key} (ItemID: {itemID})");
            }
        }
        else
        {
            Debug.LogWarning("Localization table is null!");
        }

        return $"Description for {itemID}";
    }

    private void DebugItemKeys(ItemID itemID)
    {
        if (currentLocalizationTable != null)
        {
            int descKeyNumber = (int)itemID;
            string descKey = $"id{descKeyNumber}_text";

            var descEntry = currentLocalizationTable.GetEntry(descKey);

            Debug.Log($"Item: {itemID} (ID: {(int)itemID})");
            Debug.Log($"Desc key: {descKey} | Found: {descEntry != null} | Value: {(descEntry?.Value ?? "NULL")}");
        }
    }

    private void Initialize()
    {
        itemButtonMap = new Dictionary<ItemID, GameObject>
        {
            { ItemID.WrathAmulet, wrathAmuletButton },
            { ItemID.ValorProof, valorProofButton },
            { ItemID.GreedAmulet, greedAmuletButton },
            { ItemID.StrongBillet, strongBilletButton },
            { ItemID.PrideAmulet, prideAmuletButton },
            { ItemID.DemonHorse, demonHorseButton },
            { ItemID.AncientFolio, ancientFolioButton },
            { ItemID.MythicalSword, mythicalSwordButton },
            { ItemID.MagicBow, magicBowButton },
            { ItemID.ReinforcedSpear, reinforcedSpearButton },
            { ItemID.KingsDaggers, kingsDaggersButton },
            { ItemID.MonstersCover, monstersCoverButton },
            { ItemID.Key, keyButton },
            { ItemID.SimpleBillet, simpleBilletButton },
            { ItemID.ExquisiteBillet, exquisiteBilletButton },
            { ItemID.Lamp, lampButton },
            { ItemID.MagicStaff, magicStaffButton },
            { ItemID.Saddle, saddleButton },
            { ItemID.Pickaxe, pickaxeButton },
            { ItemID.Spear, spearButton },
            { ItemID.Bow, bowButton },
            { ItemID.Sword, swordButton },
            { ItemID.Flask, flaskButton },
            { ItemID.Stone, stoneButton },
            { ItemID.MagicCrystal, magicCrystalButton },
            { ItemID.VoodooDoll, voodooDollButton },
            { ItemID.ChangeableAlesh, changeableAleshButton },
            { ItemID.LazinessAmulet, lazinessAmuletButton },
            { ItemID.GluttonyAmulet, gluttonyAmuletButton },
            { ItemID.SimpleStaff, simpleStaffButton },
            { ItemID.DarknessHand, darknessHandButton },
            { ItemID.SealedSun, sealedSunButton },
            { ItemID.Corpse, corpseButton },
            { ItemID.CursedBlade, cursedBladeButton },
            { ItemID.EnvyAmulet, envyAmuletButton },
            { ItemID.LustAmulet, lustAmuletButton },
            { ItemID.LovePotion, lovePotionButton },
            { ItemID.ArchmageEquipment, archmageEquipmentButton },
            { ItemID.Chalk, chalkButton }  // Добавлен мел в словарь
        };
    }

    private void Update()
    {
        if (activeItem != ItemID.None)
        {
            if (!isSubscribed)
            {
                SubscribeToItem();
            }
        }
        else
        {
            if (isSubscribed)
            {
                UnsubscribeFromItem();
            }
        }
    }

    private void SubscribeToItem()
    {
        if (!isSubscribed && activeItem != ItemID.None)
        {
            isSubscribed = true;
            UpdateActiveItemDescription();
        }
    }

    public void UnsubscribeFromItem()
    {
        if (isSubscribed && activeItem != ItemID.None)
        {
            if (itemDescriptionText != null)
                itemDescriptionText.text = "";
            isSubscribed = false;
        }
    }

    public void RemoveItem(int index)
    {
        if (items[index] != null)
        {
            items[index].SetActive(false);
            items[index] = null;
            inventory_count--;
            ReloadInventory();
        }
    }

    // 3. ФУНКЦИЯ ДЛЯ УДАЛЕНИЯ АКТИВНОГО ПРЕДМЕТА
    public void RemoveActiveItem()
    {
        if (activeItem == ItemID.None)
        {
            Debug.Log("Нет активного предмета для удаления");
            return;
        }

        // Проходим через все предметы инвентаря
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null)
            {
                // Если нашли соответствующий предмет в словаре
                if (items[i] == buttonToDuplicateMap[itemButtonMap[activeItem]])
                {
                    // Удаляем предмет
                    RemoveItem(i);
                    Debug.Log($"Удален предмет: {activeItem}");

                    // Сбрасываем активный предмет
                    UnsubscribeFromItem();
                    activeItem = ItemID.None;
                    return;
                }
            }
        }

        Debug.Log($"Не найден предмет для удаления: {activeItem}");

        MazementScript.UpdateItemsText();
    }

    // Вспомогательный метод для получения ItemID из GameObject
    private ItemID GetItemIDFromGameObject(GameObject itemObject)
    {
        foreach (var pair in itemButtonMap)
        {
            if (pair.Value == itemObject)
            {
                return pair.Key;
            }
        }
        return ItemID.None;
    }

    public void ReloadInventory()
    {
        List<GameObject> nonNullItems = new List<GameObject>();
        List<Vector3> nonNullCoordinates = new List<Vector3>();
        List<Transform> nonNullParents = new List<Transform>();

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != null)
            {
                nonNullItems.Add(items[i]);
                nonNullCoordinates.Add(coordinates[i]);
                nonNullParents.Add(items[i].transform.parent);
            }
        }

        items = new List<GameObject>(new GameObject[10]);

        for (int i = 0; i < nonNullItems.Count; i++)
        {
            items[i] = nonNullItems[i];

            if (items[i] != null)
            {
                items[i].transform.SetParent(nonNullParents[i], false);
                items[i].transform.localPosition = coordinates[i];
            }
        }
    }

    public bool AddItem(GameObject newItem, Vector3 position)
    {
        // Сначала проверяем, есть ли такой предмет уже в инвентаре
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == newItem)
            {
                // Предмет уже есть в инвентаре - перемещаем его в конец
                Debug.Log("Предмет уже есть в инвентаре, перемещаем в конец");

                // Находим первую свободную ячейку с конца
                for (int j = items.Count - 1; j >= 0; j--)
                {
                    if (items[j] == null)
                    {
                        // Перемещаем предмет в свободную ячейку
                        items[i] = null; // Освобождаем старую позицию
                        items[j] = newItem; // Занимаем новую позицию
                        newItem.transform.localPosition = position;

                        // Перезагружаем инвентарь для корректного отображения
                        ReloadInventory();
                        return true;
                    }
                }

                // Если нет свободных ячеек (это не должно происходить, т.к. предмет уже есть)
                Debug.Log("Нет свободных ячеек для перемещения");
                return false;
            }
        }

        // Если предмета нет в инвентаре, добавляем как обычно
        if (inventory_count >= inventory_limit)
        {
            Debug.Log("Достигнут лимит инвентаря");
            return false;
        }

        newItem.SetActive(true);
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null)
            {
                items[i] = newItem;
                inventory_count++;
                newItem.transform.localPosition = position;
                return true;
            }
        }

        ReloadInventory();
        Debug.Log("Нет свободных ячеек");
        return false;
    }

    public bool AddItem(GameObject newItem)
    {
        return AddItem(newItem, newItem.transform.localPosition);
    }

    public void SelectItem(ItemID itemID)
    {
        if (activeItem != itemID)
        {
            UnsubscribeFromItem();
            activeItem = itemID;
            SubscribeToItem();
            UpdateActiveItemDescription();

            DebugItemKeys(itemID);
        }
    }

    // Методы для конкретных предметов...
    public void WrathAmuletButton() => SelectItem(ItemID.WrathAmulet);
    public void ValorProofButton() => SelectItem(ItemID.ValorProof);
    public void GreedAmuletButton() => SelectItem(ItemID.GreedAmulet);
    public void StrongBilletButton() => SelectItem(ItemID.StrongBillet);
    public void PrideAmuletButton() => SelectItem(ItemID.PrideAmulet);
    public void DemonHorseButton() => SelectItem(ItemID.DemonHorse);
    public void AncientFolioButton() => SelectItem(ItemID.AncientFolio);
    public void MythicalSwordButton() => SelectItem(ItemID.MythicalSword);
    public void MagicBowButton() => SelectItem(ItemID.MagicBow);
    public void ReinforcedSpearButton() => SelectItem(ItemID.ReinforcedSpear);
    public void KingsDaggersButton() => SelectItem(ItemID.KingsDaggers);
    public void MonstersCoverButton() => SelectItem(ItemID.MonstersCover);
    public void KeyButton() => SelectItem(ItemID.Key);
    public void SimpleBilletButton() => SelectItem(ItemID.SimpleBillet);
    public void ExquisiteBilletButton() => SelectItem(ItemID.ExquisiteBillet);
    public void LampButton() => SelectItem(ItemID.Lamp);
    public void MagicStaffButton() => SelectItem(ItemID.MagicStaff);
    public void SaddleButton() => SelectItem(ItemID.Saddle);
    public void PickaxeButton() => SelectItem(ItemID.Pickaxe);
    public void SpearButton() => SelectItem(ItemID.Spear);
    public void BowButton() => SelectItem(ItemID.Bow);
    public void SwordButton() => SelectItem(ItemID.Sword);
    public void FlaskButton() => SelectItem(ItemID.Flask);
    public void StoneButton() => SelectItem(ItemID.Stone);
    public void MagicCrystalButton() => SelectItem(ItemID.MagicCrystal);
    public void VoodooDollButton() => SelectItem(ItemID.VoodooDoll);
    public void ChangeableAleshButton() => SelectItem(ItemID.ChangeableAlesh);
    public void LazinessAmuletButton() => SelectItem(ItemID.LazinessAmulet);
    public void GluttonyAmuletButton() => SelectItem(ItemID.GluttonyAmulet);
    public void SimpleStaffButton() => SelectItem(ItemID.SimpleStaff);
    public void DarknessHandButton() => SelectItem(ItemID.DarknessHand);
    public void SealedSunButton() => SelectItem(ItemID.SealedSun);
    public void CorpseButton() => SelectItem(ItemID.Corpse);
    public void CursedBladeButton() => SelectItem(ItemID.CursedBlade);
    public void EnvyAmuletButton() => SelectItem(ItemID.EnvyAmulet);
    public void LustAmuletButton() => SelectItem(ItemID.LustAmulet);
    public void LovePotionButton() => SelectItem(ItemID.LovePotion);
    public void ArchmageEquipmentButton() => SelectItem(ItemID.ArchmageEquipment);
    public void ChalkButton() => SelectItem(ItemID.Chalk);  // Добавлен метод для мела

    public void UseButton()
    {
        if (activeItem == ItemID.None) return;

        if (MazementScript.isInEvent)
        {
            MazementScript.eventManager.UseItems(activeItem);
        }
        else
        {
            switch (activeItem)
            {
                case ItemID.Lamp:
                    MazementScript.useLamp();
                    break;
                case ItemID.VoodooDoll:
                    MazementScript.GetCoordinate();
                    break;
                case ItemID.Chalk:
                    MazementScript.Meling();
                    break;
                default:
                    Debug.Log($"Использование предмета {activeItem}");
                    UnsubscribeFromItem();
                    activeItem = ItemID.None;
                    MazementScript.openInventory();
                    MazementScript.eventManager.StartEvent(12);
                    return;
            }
        }
        UnsubscribeFromItem();
        activeItem = ItemID.None;
        MazementScript.openInventory();
    }

    public void UseItemInEvent(ItemID itemID)
    {
        MazementScript.eventManager.UseItems(itemID);
    }
}