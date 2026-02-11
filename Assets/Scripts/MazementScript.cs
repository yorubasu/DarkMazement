using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class MazementScript : MonoBehaviour
{
    public float maxSanityTime = 1800f; // 20 минут в секундах
    public float currentSanity;
    public bool isSanityDraining = true;
    private Coroutine sanityCoroutine;

    private float roomStayTimer = 0f;
    private float roomStayThreshold = 300f; // 10 минут в секундах
    private Vector3Int lastRoomPosition;
    private bool LazinessAmuletGiven = false;
    private Coroutine roomStayCoroutine;

    public List<int> openRoomEvents = new List<int>();
    public List<int> closedRoomEvents = new List<int>();
    public List<int> openRoomEventsPref = new List<int>();
    public List<int> closedRoomEventsPref = new List<int>();

    public int money = 100;

    public List<RoomsScript> Traps1 = new List<RoomsScript>();
    public List<RoomsScript> Traps2 = new List<RoomsScript>();
    public List<RoomsScript> Traps3 = new List<RoomsScript>();
    public List<RoomsScript> Traps4 = new List<RoomsScript>();


    public GameObject fadeImage;
    private FadeScript fadeScript;

    public GameObject jungle1;
    public GameObject jungle2;
    public GameObject _mazement;
    public GameObject buttonsCanvas;



    public GameObject endGameCanvas;
    public List<GameObject> endGameObjectsToFadeIn; // Объекты которые будут плавно появляться
    public float fadeInDelay = 1f; // Задержка между появлениями
    public float fadeInDuration = 2f; // Длительность появления каждого объекта

    public EventManager EventManager;
    public AchievementManager achievementManager;
    public GameObject Events;
    public Transform EventsSprites;

    public int curPosX = 0;
    public int curPosY = 9;
    public int curPosZ = 0;
    public int napr = 1;

    private int predX = 0;
    private int predY = 0;
    private int predZ = 0;

    public GameObject currentQuest;

    public int nextNodeInd = -1;

    private Vector3 predGoldRoom = new Vector3();
    public Vector3 realGoldRoom = new Vector3();

    public int GreedTime;
    public int WitchTime;
    private int SunTime = 30;
    private int PrideTime = 30;
    private int corrosionTime = 300;

    public bool HasAllAmulet;

    private bool VrataVisit;
    private bool IsStart;

    public GameObject start;
    public MazementScript Mazement;

    private int sincount = 0;
    public List<int> sins = new List<int> { 0, 13, 100, 144, 161 };

    public bool hasImune;
    public bool LampInInventory = false;
    public bool NotCanKillByLive = false;
    public bool HasCursedHand = false;
    public bool GreedCurse = false;
    public bool WitchCurse = false;
    public bool HasEnvy = false;

    private bool HasFoglio = false;

    private List<int> Altar = new List<int> { 2, 2, 1, 2, 2, 1, 3 };
    private int AltarProgress = 0;


    private int WratnCount = 0;

    private int EnvyCount = 0;
    private bool WrathRead = false;
    private bool GreedRead = false;
    private bool GluttonyRead = false;
    private bool LustRead = false;
    private bool PrideRead = false;
    private bool LazinessRead = false;

    private int MelCount = 10;

    public GameObject WrathAmulet;
    public GameObject ValorProof;
    public GameObject GreedAmulet;
    public GameObject StrongBillet;

    public GameObject PrideAmulet;
    public GameObject DemonHorse;
    public GameObject AncientFolio;
    public GameObject MythicalSword;

    public GameObject MagicBow;
    public GameObject ReinforcedSpear;
    public GameObject KingsDaggers;
    public GameObject MonstersCover;

    public GameObject Key;
    public GameObject SimpleBillet;
    public GameObject ExquisiteBillet;
    public GameObject Lamp;

    public GameObject MagicStaff;
    public GameObject Saddle;
    public GameObject Pickaxe;
    public GameObject Spear;

    public GameObject Bow;
    public GameObject Sword;
    public GameObject Flask;
    public GameObject Stone;

    public GameObject MagicCrystal;
    public GameObject VoodooDoll;
    public GameObject ChangeableАlesh;
    public GameObject LazinessAmulet;

    public GameObject GluttonyAmulet;
    public GameObject SimpleStaff;
    public GameObject DarknessHand;
    public GameObject SealedSun;

    public GameObject Corpse;
    public GameObject CursedBlade;
    public GameObject EnvyAmulet;
    public GameObject LustAmulet;

    public GameObject LovePotion;
    public GameObject ArchmageEquipment;
    public GameObject Mel;

    public GameObject turnAroundButton;
    public GameObject inventoryButton;
    public GameObject inventory;
    public bool invetoryIsOpen = false;

    public EventManager eventManager;
    public bool isInEvent;
    public GameObject EventCanvas;
    public GameObject GluttonyScene;

    public TextMeshProUGUI CoinsText;
    public TextMeshProUGUI ItemsText;

    public float maxLampTime = 1200f; // 5 минут в секундах
    public float currentLampTime;
    public float lampUsagePerActivation = 10f; // 10 секунд за использование
    public bool isLampActive = false;
    private Coroutine lampCoroutine;

    private List<Button> completedQuests = new List<Button>();

    public List<GameObject> Floor1Row1 = new List<GameObject>(10);
    public List<GameObject> Floor1Row2 = new List<GameObject>(10);
    public List<GameObject> Floor1Row3 = new List<GameObject>(10);
    public List<GameObject> Floor1Row4 = new List<GameObject>(10);
    public List<GameObject> Floor1Row5 = new List<GameObject>(10);
    public List<GameObject> Floor1Row6 = new List<GameObject>(10);
    public List<GameObject> Floor1Row7 = new List<GameObject>(10);
    public List<GameObject> Floor1Row8 = new List<GameObject>(10);
    public List<GameObject> Floor1Row9 = new List<GameObject>(10);
    public List<GameObject> Floor1Row10 = new List<GameObject>(10);

    public List<GameObject> Floor2Row1 = new List<GameObject>(10);
    public List<GameObject> Floor2Row2 = new List<GameObject>(10);
    public List<GameObject> Floor2Row3 = new List<GameObject>(10);
    public List<GameObject> Floor2Row4 = new List<GameObject>(10);
    public List<GameObject> Floor2Row5 = new List<GameObject>(10);
    public List<GameObject> Floor2Row6 = new List<GameObject>(10);
    public List<GameObject> Floor2Row7 = new List<GameObject>(10);
    public List<GameObject> Floor2Row8 = new List<GameObject>(10);
    public List<GameObject> Floor2Row9 = new List<GameObject>(10);
    public List<GameObject> Floor2Row10 = new List<GameObject>(10);

    public List<GameObject> Floor3Row1 = new List<GameObject>(10);
    public List<GameObject> Floor3Row2 = new List<GameObject>(10);
    public List<GameObject> Floor3Row3 = new List<GameObject>(10);
    public List<GameObject> Floor3Row4 = new List<GameObject>(10);
    public List<GameObject> Floor3Row5 = new List<GameObject>(10);
    public List<GameObject> Floor3Row6 = new List<GameObject>(10);
    public List<GameObject> Floor3Row7 = new List<GameObject>(10);
    public List<GameObject> Floor3Row8 = new List<GameObject>(10);
    public List<GameObject> Floor3Row9 = new List<GameObject>(10);
    public List<GameObject> Floor3Row10 = new List<GameObject>(10);

    public List<GameObject> Floor4Row1 = new List<GameObject>(10);
    public List<GameObject> Floor4Row2 = new List<GameObject>(10);
    public List<GameObject> Floor4Row3 = new List<GameObject>(10);
    public List<GameObject> Floor4Row4 = new List<GameObject>(10);
    public List<GameObject> Floor4Row5 = new List<GameObject>(10);
    public List<GameObject> Floor4Row6 = new List<GameObject>(10);
    public List<GameObject> Floor4Row7 = new List<GameObject>(10);
    public List<GameObject> Floor4Row8 = new List<GameObject>(10);
    public List<GameObject> Floor4Row9 = new List<GameObject>(10);
    public List<GameObject> Floor4Row10 = new List<GameObject>(10);

    public List<GameObject> Floor5Row1 = new List<GameObject>(10);
    public List<GameObject> Floor5Row2 = new List<GameObject>(10);
    public List<GameObject> Floor5Row3 = new List<GameObject>(10);
    public List<GameObject> Floor5Row4 = new List<GameObject>(10);
    public List<GameObject> Floor5Row5 = new List<GameObject>(10);
    public List<GameObject> Floor5Row6 = new List<GameObject>(10);
    public List<GameObject> Floor5Row7 = new List<GameObject>(10);
    public List<GameObject> Floor5Row8 = new List<GameObject>(10);
    public List<GameObject> Floor5Row9 = new List<GameObject>(10);
    public List<GameObject> Floor5Row10 = new List<GameObject>(10);

    public List<GameObject> Floor6Row1 = new List<GameObject>(10);
    public List<GameObject> Floor6Row2 = new List<GameObject>(10);
    public List<GameObject> Floor6Row3 = new List<GameObject>(10);
    public List<GameObject> Floor6Row4 = new List<GameObject>(10);
    public List<GameObject> Floor6Row5 = new List<GameObject>(10);
    public List<GameObject> Floor6Row6 = new List<GameObject>(10);
    public List<GameObject> Floor6Row7 = new List<GameObject>(10);
    public List<GameObject> Floor6Row8 = new List<GameObject>(10);
    public List<GameObject> Floor6Row9 = new List<GameObject>(10);
    public List<GameObject> Floor6Row10 = new List<GameObject>(10);

    public List<GameObject> Floor7Row1 = new List<GameObject>(10);
    public List<GameObject> Floor7Row2 = new List<GameObject>(10);
    public List<GameObject> Floor7Row3 = new List<GameObject>(10);
    public List<GameObject> Floor7Row4 = new List<GameObject>(10);
    public List<GameObject> Floor7Row5 = new List<GameObject>(10);
    public List<GameObject> Floor7Row6 = new List<GameObject>(10);
    public List<GameObject> Floor7Row7 = new List<GameObject>(10);
    public List<GameObject> Floor7Row8 = new List<GameObject>(10);
    public List<GameObject> Floor7Row9 = new List<GameObject>(10);
    public List<GameObject> Floor7Row10 = new List<GameObject>(10);

    public List<GameObject> Floor8Row1 = new List<GameObject>(10);
    public List<GameObject> Floor8Row2 = new List<GameObject>(10);
    public List<GameObject> Floor8Row3 = new List<GameObject>(10);
    public List<GameObject> Floor8Row4 = new List<GameObject>(10);
    public List<GameObject> Floor8Row5 = new List<GameObject>(10);
    public List<GameObject> Floor8Row6 = new List<GameObject>(10);
    public List<GameObject> Floor8Row7 = new List<GameObject>(10);
    public List<GameObject> Floor8Row8 = new List<GameObject>(10);
    public List<GameObject> Floor8Row9 = new List<GameObject>(10);
    public List<GameObject> Floor8Row10 = new List<GameObject>(10);

    public List<GameObject> Floor9Row1 = new List<GameObject>(10);
    public List<GameObject> Floor9Row2 = new List<GameObject>(10);
    public List<GameObject> Floor9Row3 = new List<GameObject>(10);
    public List<GameObject> Floor9Row4 = new List<GameObject>(10);
    public List<GameObject> Floor9Row5 = new List<GameObject>(10);
    public List<GameObject> Floor9Row6 = new List<GameObject>(10);
    public List<GameObject> Floor9Row7 = new List<GameObject>(10);
    public List<GameObject> Floor9Row8 = new List<GameObject>(10);
    public List<GameObject> Floor9Row9 = new List<GameObject>(10);
    public List<GameObject> Floor9Row10 = new List<GameObject>(10);

    public List<GameObject> Floor10Row1 = new List<GameObject>(10);
    public List<GameObject> Floor10Row2 = new List<GameObject>(10);
    public List<GameObject> Floor10Row3 = new List<GameObject>(10);
    public List<GameObject> Floor10Row4 = new List<GameObject>(10);
    public List<GameObject> Floor10Row5 = new List<GameObject>(10);
    public List<GameObject> Floor10Row6 = new List<GameObject>(10);
    public List<GameObject> Floor10Row7 = new List<GameObject>(10);
    public List<GameObject> Floor10Row8 = new List<GameObject>(10);
    public List<GameObject> Floor10Row9 = new List<GameObject>(10);
    public List<GameObject> Floor10Row10 = new List<GameObject>(10);

    private List<List<GameObject>> Floor1 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor2 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor3 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor4 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor5 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor6 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor7 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor8 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor9 = new List<List<GameObject>>();
    private List<List<GameObject>> Floor10 = new List<List<GameObject>>();


    public List<List<List<GameObject>>> mazement = new List<List<List<GameObject>>>();

    public GameObject prideEffectObject; // Настройте в инспекторе
    public GameObject sunEffectObject;

    private List<Vector3Int> usedSinRooms = new List<Vector3Int>();


    private List<string> roomNumbers = new List<string>
{
"0641", "0132", "0322", "0765", "0241", "0111", "0744", "0342",
"0300", "0450", "0543", "0670", "0231", "0032", "0751", "0200",
"0100", "0643", "0311", "0465", "0043", "0741", "0550", "0143",
"0000", "0333", "0651", "0211", "0011", "0122", "0754", "0222",
"0133", "0565", "0340", "0770", "0022", "0233", "0640", "0140",
"0301", "0540", "0033", "0240", "0650", "0101", "0312", "0740",
"0040", "0201", "0461", "0112", "0323", "0551", "0001", "0212",
"0123", "0761", "0330", "0012", "0223", "0561", "0130", "0341",
"0752", "0023", "0230", "0652", "0141", "0302", "0541", "0030",
"0570", "0241", "0102", "0313", "0743", "0041", "0202", "0661",
"0113", "0320", "0552", "0002", "0213", "0672", "0120", "0331",
"0762", "0013", "0220", "0562", "0131", "0342", "0750", "0020",
"0231", "0644", "0142", "0303", "0544", "0031", "0572", "0242",
"0103", "0310", "0742", "0042", "0203", "0662", "0110", "0321",
"0554", "0003", "0210", "0673", "0121", "0332", "0763", "0441",
"0541", "0452", "0552", "0400", "0500", "0600", "0700", "0463",
"0563", "0663", "0411", "0511", "0611", "0711", "0470", "0573",
"0422", "0522", "0622", "0722", "0443", "0642", "0433", "0533",
"0633", "0733", "0454", "0462", "0473", "0444", "0461", "0472",
"0451", "0440", "0452", "0462", "0473", "0444", "0454", "0465"
};

    private Coroutine curCoroutine;

    private bool VoidStart;
    private bool end;
    public bool endgame
    {
        get { return PlayerPrefs.GetInt("Endgame", 0) == 1; }
        set
        {
            PlayerPrefs.SetInt("Endgame", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    private void Start()
    {
        //floor1
        {
            Floor1.Add(Floor1Row1);
            Floor1.Add(Floor1Row2);
            Floor1.Add(Floor1Row3);
            Floor1.Add(Floor1Row4);
            Floor1.Add(Floor1Row5);
            Floor1.Add(Floor1Row6);
            Floor1.Add(Floor1Row7);
            Floor1.Add(Floor1Row8);
            Floor1.Add(Floor1Row9);
            Floor1.Add(Floor1Row10);
        }

        //floor2
        {
            Floor2.Add(Floor2Row1);
            Floor2.Add(Floor2Row2);
            Floor2.Add(Floor2Row3);
            Floor2.Add(Floor2Row4);
            Floor2.Add(Floor2Row5);
            Floor2.Add(Floor2Row6);
            Floor2.Add(Floor2Row7);
            Floor2.Add(Floor2Row8);
            Floor2.Add(Floor2Row9);
            Floor2.Add(Floor2Row10);
        }

        //floor3
        {
            Floor3.Add(Floor3Row1);
            Floor3.Add(Floor3Row2);
            Floor3.Add(Floor3Row3);
            Floor3.Add(Floor3Row4);
            Floor3.Add(Floor3Row5);
            Floor3.Add(Floor3Row6);
            Floor3.Add(Floor3Row7);
            Floor3.Add(Floor3Row8);
            Floor3.Add(Floor3Row9);
            Floor3.Add(Floor3Row10);
        }

        //floor4
        {
            Floor4.Add(Floor4Row1);
            Floor4.Add(Floor4Row2);
            Floor4.Add(Floor4Row3);
            Floor4.Add(Floor4Row4);
            Floor4.Add(Floor4Row5);
            Floor4.Add(Floor4Row6);
            Floor4.Add(Floor4Row7);
            Floor4.Add(Floor4Row8);
            Floor4.Add(Floor4Row9);
            Floor4.Add(Floor4Row10);
        }

        //floor5
        {
            Floor5.Add(Floor5Row1);
            Floor5.Add(Floor5Row2);
            Floor5.Add(Floor5Row3);
            Floor5.Add(Floor5Row4);
            Floor5.Add(Floor5Row5);
            Floor5.Add(Floor5Row6);
            Floor5.Add(Floor5Row7);
            Floor5.Add(Floor5Row8);
            Floor5.Add(Floor5Row9);
            Floor5.Add(Floor5Row10);
        }

        //floor6
        {
            Floor6.Add(Floor6Row1);
            Floor6.Add(Floor6Row2);
            Floor6.Add(Floor6Row3);
            Floor6.Add(Floor6Row4);
            Floor6.Add(Floor6Row5);
            Floor6.Add(Floor6Row6);
            Floor6.Add(Floor6Row7);
            Floor6.Add(Floor6Row8);
            Floor6.Add(Floor6Row9);
            Floor6.Add(Floor6Row10);
        }

        //floor7
        {
            Floor7.Add(Floor7Row1);
            Floor7.Add(Floor7Row2);
            Floor7.Add(Floor7Row3);
            Floor7.Add(Floor7Row4);
            Floor7.Add(Floor7Row5);
            Floor7.Add(Floor7Row6);
            Floor7.Add(Floor7Row7);
            Floor7.Add(Floor7Row8);
            Floor7.Add(Floor7Row9);
            Floor7.Add(Floor7Row10);
        }

        //floor8
        {
            Floor8.Add(Floor8Row1);
            Floor8.Add(Floor8Row2);
            Floor8.Add(Floor8Row3);
            Floor8.Add(Floor8Row4);
            Floor8.Add(Floor8Row5);
            Floor8.Add(Floor8Row6);
            Floor8.Add(Floor8Row7);
            Floor8.Add(Floor8Row8);
            Floor8.Add(Floor8Row9);
            Floor8.Add(Floor8Row10);
        }

        //floor9
        {
            Floor9.Add(Floor9Row1);
            Floor9.Add(Floor9Row2);
            Floor9.Add(Floor9Row3);
            Floor9.Add(Floor9Row4);
            Floor9.Add(Floor9Row5);
            Floor9.Add(Floor9Row6);
            Floor9.Add(Floor9Row7);
            Floor9.Add(Floor9Row8);
            Floor9.Add(Floor9Row9);
            Floor9.Add(Floor9Row10);
        }

        //floor10
        {
            Floor10.Add(Floor10Row1);
            Floor10.Add(Floor10Row2);
            Floor10.Add(Floor10Row3);
            Floor10.Add(Floor10Row4);
            Floor10.Add(Floor10Row5);
            Floor10.Add(Floor10Row6);
            Floor10.Add(Floor10Row7);
            Floor10.Add(Floor10Row8);
            Floor10.Add(Floor10Row9);
            Floor10.Add(Floor10Row10);
        }

        //mazement
        {
            mazement.Add(Floor1);
            mazement.Add(Floor2);
            mazement.Add(Floor3);
            mazement.Add(Floor4);
            mazement.Add(Floor5);
            mazement.Add(Floor6);
            mazement.Add(Floor7);
            mazement.Add(Floor8);
            mazement.Add(Floor9);
            mazement.Add(Floor10);
        }

        //AssignEventsToAllRooms();

        for (int z = 0; z < 10; z++)
        {
            for (int y = 0; y < 10; y++)
            {
                var row = mazement[z][y];
                for (int x = 0; x < 10; x++)
                {
                    var Room = row[x];
                    if (Room != null)
                    {
                        Room.transform.position = new Vector2(0, 0);

                        if (Room.GetComponent<RoomsScript>().MazementManager == null)
                        {
                            Room.GetComponent<RoomsScript>().MazementManager = gameObject.GetComponent<MazementScript>();
                        }

                        // Устанавливаем номер комнаты из списка с циклическим повторением
                        int roomIndex = z * 100 + y * 10 + x;
                        if (roomNumbers.Count > 0)
                        {
                            int actualIndex = roomIndex % roomNumbers.Count; // Циклическое повторение
                            Room.GetComponent<RoomsScript>().roomNumber = roomNumbers[actualIndex];
                            Room.GetComponent<RoomsScript>().ApplyRoomNumberSettings();
                        }
                        else
                        {
                            // Если список пустой, используем базовую комнату
                            Room.GetComponent<RoomsScript>().roomNumber = "0000";
                            Room.GetComponent<RoomsScript>().ApplyRoomNumberSettings();
                        }
                        Room.SetActive(false);
                    }
                }
            }
        }

        lastRoomPosition = new Vector3Int(curPosX, curPosY, curPosZ);
        roomStayCoroutine = StartCoroutine(RoomStayTimer());

        //haveLamp = false;
        start.GetComponent<RoomsScript>().reload();
        fadeScript = fadeImage.GetComponent<FadeScript>();

        _mazement.transform.position = buttonsCanvas.transform.position;
        jungle1.transform.position = buttonsCanvas.transform.position;
        jungle2.transform.position = buttonsCanvas.transform.position;
        inventory.transform.position = buttonsCanvas.transform.position;
        fadeImage.transform.position = buttonsCanvas.transform.position;

        jungle1.SetActive(false);
        jungle2.SetActive(false);
        inventory.SetActive(false);
        buttonsCanvas.SetActive(false);

        WrathAmulet.SetActive(false);
        ValorProof.SetActive(false);
        GreedAmulet.SetActive(false);
        StrongBillet.SetActive(false);

        PrideAmulet.SetActive(false);
        DemonHorse.SetActive(false);
        AncientFolio.SetActive(false);
        MythicalSword.SetActive(false);

        MagicBow.SetActive(false);
        ReinforcedSpear.SetActive(false);
        KingsDaggers.SetActive(false);
        MonstersCover.SetActive(false);

        Key.SetActive(false);
        SimpleBillet.SetActive(false);
        ExquisiteBillet.SetActive(false);
        Lamp.SetActive(false);

        MagicStaff.SetActive(false);
        Saddle.SetActive(false);
        Pickaxe.SetActive(false);
        Spear.SetActive(false);

        Bow.SetActive(false);
        Sword.SetActive(false);
        Flask.SetActive(false);
        Stone.SetActive(false);

        MagicCrystal.SetActive(false);
        VoodooDoll.SetActive(false);
        ChangeableАlesh.SetActive(false);
        LazinessAmulet.SetActive(false);

        GluttonyAmulet.SetActive(false);
        SimpleStaff.SetActive(false);
        DarknessHand.SetActive(false);
        SealedSun.SetActive(false);

        Corpse.SetActive(false);
        CursedBlade.SetActive(false);
        EnvyAmulet.SetActive(false);
        LustAmulet.SetActive(false);

        LovePotion.SetActive(false);
        ArchmageEquipment.SetActive(false);

        if (eventManager == null)
        {
            eventManager = FindFirstObjectByType<EventManager>();
            if (eventManager == null)
            {
                Debug.LogError("EventManager not found in scene! Please add EventManager component to a GameObject.");
            }
            else
            {
                Debug.Log("EventManager found and assigned automatically.");
            }
        }

        CoinsText.text = money.ToString();
        UpdateItemsText(); // Инициализация текста предметов

        openRoomEventsPref = new List<int>(openRoomEvents);
        closedRoomEventsPref = new List<int>(closedRoomEvents);

        sins = new List<int> { 0, 13, 100, 144, 161 };
    }

    private void Update()
    {
        if (curPosZ == 9 && corrosionTime == 300 && !VoidStart)
        {
            VoidStart = true;
            eventManager.StartEvent(159);

            return;
        }

        if (curPosZ == 9 && curPosY == 1 && curPosX == 2 && !HasAllAmulet)
        {
            HasAllAmulet = true;
            eventManager.StartEvent(149);
            return;
        }

        if ((curPosZ != 0 || curPosY != 9 || curPosX != 0) && !IsStart)
        {
            IsStart = true;
            turnAroundButton.SetActive(true);
            inventoryButton.SetActive(true);
            eventManager.StartEvent(10);
            return;
        }

        if (curPosZ == 9 && curPosY == 1 && curPosX == 4 && !end)
        {
            end = true;
            eventManager.StartEvent(186);
            return;
        }
    }

    /*private void AssignEventsToAllRooms()
    {
        for (int z = 0; z < 10; z++)
        {
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    var room = mazement[z][y][x];
                    if (room != null)
                    {
                        RoomsScript roomScript = room.GetComponent<RoomsScript>();
                        if (roomScript != null && roomScript.isEvent && roomScript.assignedEventId == -1)
                        {
                            roomScript.AssignRandomEvent();
                        }
                    }
                }
            }
        }
    }*/

    // Метод для обновления текста предметов
    public void UpdateItemsText()
    {
        InventoryManafer inventoryManager = inventory.GetComponent<InventoryManafer>();
        int remainingSpace = inventoryManager.inventory_limit - inventoryManager.inventory_count;

        // Определяем язык системы
        SystemLanguage currentLanguage = Application.systemLanguage;

        if (currentLanguage == SystemLanguage.Russian)
        {
            ItemsText.text = $"осталось места: {remainingSpace}";
        }
        else
        {
            ItemsText.text = $"space left: {remainingSpace}";
        }
    }

    // Вызывайте этот метод при любом изменении инвентаря
    public void OnInventoryChanged()
    {
        UpdateItemsText();
    }

    [ContextMenu("Get Wrath Amulet")]
    public void getWrathAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().RemoveItem(9);
            inventory.GetComponent<InventoryManafer>().RemoveItem(8);
            inventory.GetComponent<InventoryManafer>().RemoveItem(7);
            inventory.GetComponent<InventoryManafer>().RemoveItem(6);
            inventory.GetComponent<InventoryManafer>().RemoveItem(5);
            inventory.GetComponent<InventoryManafer>().RemoveItem(4);
            inventory.GetComponent<InventoryManafer>().RemoveItem(3);
            inventory.GetComponent<InventoryManafer>().RemoveItem(2);
            inventory.GetComponent<InventoryManafer>().RemoveItem(1);
            inventory.GetComponent<InventoryManafer>().RemoveItem(0);

            GetLamp();
            inventory.GetComponent<InventoryManafer>().AddItem(WrathAmulet);

            WratnCount++;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_WRATH_AMULET);
            }

            if (WratnCount == 7)
            {
                getValorProof();
            }
        }
    }

    [ContextMenu("Get Valor Proof")]
    public void getValorProof()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(ValorProof);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Greed Amulet")]
    public void getGreedAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(GreedAmulet);
            inventory.GetComponent<InventoryManafer>().inventory_limit = 10;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_GREED_AMULET);
            }
        }
    }

    [ContextMenu("Get Strong Billet")]
    public void getStongBillet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(StrongBillet);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Pride Amulet")]
    public void getPrideAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(PrideAmulet);
            NotCanKillByLive = true;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_PRIDE_AMULET);
            }
        }
    }

    [ContextMenu("Get Demon Horse")]
    public void getDemonHorse()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(DemonHorse);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Ancient Folio")]
    public void getAncientFolio()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit && !HasFoglio)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(AncientFolio);
            HasFoglio = true;
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Mythical Sword")]
    public void getMythicalSword()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(MythicalSword);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Magic Bow")]
    public void getMagicBow()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(MagicBow);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Reinforced Spear")]
    public void getReinforcedSpear()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(ReinforcedSpear);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Kings Daggers")]
    public void getKingsDaggers()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(KingsDaggers);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Monsters Cover")]
    public void getMonstersCover()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(MonstersCover);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Key")]
    public void getKey()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Key);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Simple Billet")]
    public void getSimpleBillet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(SimpleBillet);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Exquisite Billet")]
    public void getExquisiteBillet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(ExquisiteBillet);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Lamp")]
    public void GetLamp()
    {
        inventory.GetComponent<InventoryManafer>().AddItem(Lamp);
        OnInventoryChanged();
    }

    [ContextMenu("Get Magic Staff")]
    public void getMagicStaff()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(MagicStaff);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Saddle")]
    public void getSaddle()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Saddle);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Pickaxe")]
    public void getPickaxe()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Pickaxe);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Spear")]
    public void getSpear()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Spear);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Bow")]
    public void getBow()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Bow);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Sword")]
    public void getSword()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Sword);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Flask")]
    public void getFlask()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Flask);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Stone")]
    public void getStone()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Stone);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Magic Crystal")]
    public void getMagicCrystal()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(MagicCrystal);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Voodoo Doll")]
    public void getVoodooDoll()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(VoodooDoll);
            WitchCurse = true;
            OnInventoryChanged();
        }
        reloadWitch();
        StartCoroutine(WitchTimer());
    }

    [ContextMenu("Get Changeable Alesh")]
    public void getChangeableАlesh()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(ChangeableАlesh);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Laziness Amulet")]
    public void getLazinessAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(LazinessAmulet);
            currentSanity = maxSanityTime;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_LAZINESS_AMULET);
            }
        }
    }

    [ContextMenu("Get Gluttony Amulet")]
    public void getGluttonyAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(GluttonyAmulet);
            hasImune = true;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_GLUTTONY_AMULET);
            }
        }
    }

    [ContextMenu("Get Simple Staff")]
    public void getSimpleStaff()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(SimpleStaff);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Darkness Hand")]
    public void getDarknessHand()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(DarknessHand);
            HasCursedHand = true;
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Sealed Sun")]
    public void getSealedSun()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(SealedSun);
            HasCursedHand = false;
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Corpse")]
    public void getCorpse()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Corpse);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Cursed Blade")]
    public void getCursedBlade()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(CursedBlade);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Envy Amulet")]
    public void getEnvyAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(EnvyAmulet);
            HasEnvy = true;
            SyncTimers();
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_ENVY_AMULET);
            }
        }
    }

    [ContextMenu("Get Lust Amulet")]
    public void getLustAmulet()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(LustAmulet);
            GreedCurse = false;
            WitchCurse = false;
            OnInventoryChanged();

            if (achievementManager != null)
            {
                achievementManager.UnlockAchievement(AchievementManager.ACH_LUST_AMULET);
            }
        }
    }

    [ContextMenu("Get Love Potion")]
    public void getLovePotion()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(LovePotion);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Archmage Equipment")]
    public void getArchmageEquipment()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(ArchmageEquipment);
            OnInventoryChanged();
        }
    }

    [ContextMenu("Get Mel")]
    public void getMel()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            inventory.GetComponent<InventoryManafer>().AddItem(Mel);
            OnInventoryChanged();
        }
    }

    public void LampClick()
    {
        if (inventory.GetComponent<InventoryManafer>().inventory_count < inventory.GetComponent<InventoryManafer>().inventory_limit)
        {
            jungle1.SetActive(false);
            jungle2.SetActive(true);
            LampInInventory = true;
            GetLamp();
        }

    }

    public void turnAround()
    {
        if (fadeScript.isFading)
        {
            return;
        }
        StartCoroutine(TurnAroundSequence());
    }

    private IEnumerator TurnAroundSequence()
    {
        if (curPosX >= 0 && curPosX < 10 && curPosY >= 0 && curPosY < 10)
        {
            // Запускаем затемнение
            fadeScript.Fade();

            // Ждем завершения затемнения
            yield return new WaitUntil(() => fadeScript.isFade);

            // Выполняем основные действия
            napr = (napr + 2) % 4;
            mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();
        }
    }

    public void openInventory()
    {
        if (fadeScript.isFading)
        {
            return;
        }
        if (!invetoryIsOpen)
        {
            InventoryManafer inventoryManafer = inventory.GetComponent<InventoryManafer>();

            inventory.SetActive(true);
            invetoryIsOpen = true;
            inventory.GetComponent<InventoryManafer>().ReloadInventory();
            turnAroundButton.SetActive(false);
            Events.GetComponent<CanvasGroup>().alpha = 0;
            Events.GetComponent<CanvasGroup>().blocksRaycasts = false;
        }
        else
        {
            InventoryManafer inventoryManafer = inventory.GetComponent<InventoryManafer>();
            inventoryManafer.activeItem = ItemID.None;

            inventory.SetActive(false);
            invetoryIsOpen = false;
            turnAroundButton.SetActive(true);

            if (isInEvent)
            {
                Events.GetComponent<CanvasGroup>().alpha = 1;
                Events.GetComponent<CanvasGroup>().blocksRaycasts = true;
            }
        }
        OnInventoryChanged(); // Обновляем текст при открытии/закрытии инвентаря
    }

    public void Meling()
    {
        mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().Meled = true;
        mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();
        MelCount--;

        if (MelCount == 0)
        {
            InventoryManafer inventoryman = inventory.GetComponent<InventoryManafer>();
            for (int i = 0; i < 10; i++)
            {
                if (inventoryman.items[i] == Mel)
                {
                    inventoryman.RemoveItem(i);
                    OnInventoryChanged(); // Обновляем текст
                    return;
                }
            }
        }

        // Обновляем текст ивента 187 с информацией о количестве применений
        string melCountText = $"Осталось использований: {MelCount}";
        string melCountTextEnglish = $"Uses remaining: {MelCount}";

        // Устанавливаем текст для обоих языков
        eventManager.eventNodes[187].defaultText.russianText = melCountText;
        eventManager.eventNodes[187].defaultText.englishText = melCountTextEnglish;

        eventManager.StartEvent(187);
    }

    public void useLamp()
    {
        if (LampInInventory && currentLampTime > 0)
        {
            isLampActive = !isLampActive;


            if (isLampActive)
            {
                // При включении отнимаем 10 секунд
                currentLampTime = Mathf.Max(0, currentLampTime - lampUsagePerActivation);

                // Запускаем отсчет времени, если лампа включена
                if (lampCoroutine != null)
                {
                    StopCoroutine(lampCoroutine);
                }
                lampCoroutine = StartCoroutine(LampTimer());
            }
            else
            {
                // Останавливаем отсчет, если лампа выключена
                if (lampCoroutine != null)
                {
                    StopCoroutine(lampCoroutine);
                    lampCoroutine = null;
                }
            }
        }
        else if (LampInInventory && currentLampTime <= 0)
        {
            // Лампа разряжена
            isLampActive = false;
            // Можно добавить уведомление игроку, что лампа разряжена
        }

        for (int z = 0; z < 10; z++)
        {
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    var room = mazement[z][y][x];

                    if (room != null)
                    {
                        RoomsScript roomScript = room.GetComponent<RoomsScript>();
                        if (roomScript != null)
                        {
                            roomScript.reload();
                        }
                    }
                }
            }
        }
    }

    private IEnumerator LampTimer()
    {
        while (currentLampTime > 0 && isLampActive)
        {
            yield return new WaitForSeconds(1f);
            if (!invetoryIsOpen)
            {
                currentLampTime -= 1f;

                if (currentLampTime <= 0)
                {
                    isLampActive = false;
                    // Уведомление о разрядке лампы
                    break;
                }
            }
        }

        eventManager.StartEvent(188);
        lampCoroutine = null;
    }

    private IEnumerator SanityTimer()
    {
        while (currentSanity > 0 && isSanityDraining)
        {
            yield return new WaitForSeconds(1f);

            if (!invetoryIsOpen)
            {
                if (HasCursedHand)
                {
                    currentSanity -= 2f;
                }
                else
                {
                    currentSanity -= 1f;
                }

                // Синхронизируем таймеры после каждого изменения Sanity
                if (HasEnvy)
                {
                    SyncTimers();
                }

                if (currentSanity <= 0)
                {
                    // Рассудок полностью потерян - игрок проиграл
                    HandleSanityDepletion();
                    break;
                }
            }
        }
    }

    private void HandleSanityDepletion()
    {
        // Здесь реализуйте логику, что происходит при потере рассудка
        // Например, завершение игры, переход в другое состояние и т.д.
        Debug.Log("Игрок потерял рассудок! Игра окончена.");
        eventManager.StartEvent(9);

        // Остановка всех корутин
        if (sanityCoroutine != null)
            StopCoroutine(sanityCoroutine);

        if (lampCoroutine != null)
            StopCoroutine(lampCoroutine);

        // Дополнительные действия при потере рассудка...
    }

    private void SyncTimers()
    {
        // Находим минимальное значение из двух таймеров
        float minValue = Mathf.Max(currentLampTime, currentSanity);

        // Устанавливаем оба таймера на это минимальное значение
        currentLampTime = minValue;
        currentSanity = minValue;

        // Если нужно, можно перезапустить корутины, чтобы они использовали новые значения
        if (lampCoroutine != null)
        {
            StopCoroutine(lampCoroutine);
            lampCoroutine = StartCoroutine(LampTimer());
        }

        if (sanityCoroutine != null) // Предполагая, что у вас есть переменная для хранения корутины SanityTimer
        {
            StopCoroutine(sanityCoroutine);
            sanityCoroutine = StartCoroutine(SanityTimer());
        }
    }

    public void StartButton()
    {
        buttonsCanvas.SetActive(true);
        StartCoroutine(StartCoroutine());
    }

    private IEnumerator StartCoroutine()
    {
        fadeImage.GetComponent<FadeScript>().Fade();
        yield return new WaitUntil(() => fadeImage.GetComponent<FadeScript>().isFade);

        inventoryButton.SetActive(false);
        turnAroundButton.SetActive(false);

        currentSanity = maxSanityTime; // Инициализация рассудка
        sanityCoroutine = StartCoroutine(SanityTimer());

        currentLampTime = maxLampTime;

        mazement[curPosZ][curPosY][curPosX].SetActive(true);
        mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();

        start.SetActive(false);

        IsStart = false;
        VrataVisit = false;

        buttonsCanvas.GetComponent<Canvas>().sortingOrder = 0;
        Events.GetComponent<CanvasGroup>().alpha = 0;
        Events.GetComponent<CanvasGroup>().blocksRaycasts = false;

        MelCount = 10;
        getMel();

        isInEvent = false;

        eventManager.eventNodes[5].nodeEnterCalled = false;

        fadeImage.GetComponent<FadeScript>().UnFade();

        foreach (var room in Traps1)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps2)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps3)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps4)
        {
            room.isTrap = true;
        }

        VoidStart = false;
        end = false;
        HasAllAmulet = false;

        if (endgame)
        {
            UnlockEndGameAchievement();
            endgame = false;
        }
    }

    public void Death()
    {
        StartCoroutine(DeathSequence());
    }

    private void ReloadGame()
    {
        inventoryButton.SetActive(false);

        hasImune = false;
        LampInInventory = false;
        isLampActive = false;
        NotCanKillByLive = false;
        HasCursedHand = false;
        GreedCurse = false;
        WitchCurse = false;
        HasEnvy = false;

        HasAllAmulet = false;

        //Camera.main.GetComponent<AdvancedCameraGrayscale>().ReturnColor(1f);

        start.SetActive(true);

        CloseEventObj();

        mazement[curPosZ][curPosY][curPosX].SetActive(false);

        inventory.GetComponent<InventoryManafer>().RemoveItem(9);
        inventory.GetComponent<InventoryManafer>().RemoveItem(8);
        inventory.GetComponent<InventoryManafer>().RemoveItem(7);
        inventory.GetComponent<InventoryManafer>().RemoveItem(6);
        inventory.GetComponent<InventoryManafer>().RemoveItem(5);
        inventory.GetComponent<InventoryManafer>().RemoveItem(4);
        inventory.GetComponent<InventoryManafer>().RemoveItem(3);
        inventory.GetComponent<InventoryManafer>().RemoveItem(2);
        inventory.GetComponent<InventoryManafer>().RemoveItem(1);
        inventory.GetComponent<InventoryManafer>().RemoveItem(0);

        inventory.GetComponent<InventoryManafer>().inventory_limit = 6;

        curPosX = 0;
        curPosY = 9;
        curPosZ = 0;

        napr = 1;

        WratnCount = 0;

        StopAllCoroutines();

        SunTime = 30;
        PrideTime = 30;
        corrosionTime = 300;

        AltarProgress = 0;

        money = 200;

        sincount = 0;

        EnvyCount = 0;
        WrathRead = false;
        GreedRead = false;
        GluttonyRead = false;
        LustRead = false;
        PrideRead = false;
        LazinessRead = false;

        buttonsCanvas.SetActive(false);

        sins = new List<int> { 0, 13, 100, 144, 161 };

        ResetAllRoomEvents();

        EventExit();
        RestoreAllQuests();

        openRoomEvents = new List<int>(openRoomEventsPref);
        closedRoomEvents = new List<int>(closedRoomEventsPref);

        OnInventoryChanged(); // Обновляем текст

        foreach (var room in Traps1)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps2)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps3)
        {
            room.isTrap = true;
        }
        foreach (var room in Traps4)
        {
            room.isTrap = true;
        }

    Debug.Log("death");
    }

    private IEnumerator DeathSequence()
    {
        // Запускаем затемнение
        fadeScript.Fade();

        // Ждем полного затемнения
        yield return new WaitUntil(() => fadeScript.isFade);

        inventoryButton.SetActive(false);

        hasImune = false;
        LampInInventory = false;
        isLampActive = false;
        NotCanKillByLive = false;
        HasCursedHand = false;
        GreedCurse = false;
        WitchCurse = false;
        HasEnvy = false;

        HasAllAmulet = false;

        //Camera.main.GetComponent<AdvancedCameraGrayscale>().ReturnColor(1f);

        start.SetActive(true);

        CloseEventObj();

        mazement[curPosZ][curPosY][curPosX].SetActive(false);

        inventory.GetComponent<InventoryManafer>().RemoveItem(9);
        inventory.GetComponent<InventoryManafer>().RemoveItem(8);
        inventory.GetComponent<InventoryManafer>().RemoveItem(7);
        inventory.GetComponent<InventoryManafer>().RemoveItem(6);
        inventory.GetComponent<InventoryManafer>().RemoveItem(5);
        inventory.GetComponent<InventoryManafer>().RemoveItem(4);
        inventory.GetComponent<InventoryManafer>().RemoveItem(3);
        inventory.GetComponent<InventoryManafer>().RemoveItem(2);
        inventory.GetComponent<InventoryManafer>().RemoveItem(1);
        inventory.GetComponent<InventoryManafer>().RemoveItem(0);

        inventory.GetComponent<InventoryManafer>().inventory_limit = 6;

        curPosX = 0;
        curPosY = 9;
        curPosZ = 0;

        napr = 1;

        WratnCount = 0;

        StopAllCoroutines();

        SunTime = 30;
        PrideTime = 30;
        corrosionTime = 300;

        AltarProgress = 0;

        money = 200;

        sincount = 0;

        EnvyCount = 0;
        WrathRead = false;
        GreedRead = false;
        GluttonyRead = false;
        LustRead = false;
        PrideRead = false;
        LazinessRead = false;

        buttonsCanvas.SetActive(false);

        sins = new List<int> { 0, 13, 100, 144, 161 };

        ResetAllRoomEvents();

        EventExit();
        RestoreAllQuests();

        openRoomEvents = new List<int>(openRoomEventsPref);
        closedRoomEvents = new List<int>(closedRoomEventsPref);

        OnInventoryChanged(); // Обновляем текст

        // Осветляем экран после выполнения всех действий
        Debug.Log("death");

        fadeScript.UnFade();
    }

    private void ResetAllRoomEvents()
    {
        // Сначала восстанавливаем списки событий
        openRoomEvents.Clear();
        closedRoomEvents.Clear();

        for (int z = 0; z < 10; z++)
        {
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    var room = mazement[z][y][x];

                    if (room != null)
                    {
                        RoomsScript roomScript = room.GetComponent<RoomsScript>();
                        if (roomScript != null)
                        {
                            roomScript.assignedEventId = -1;
                            roomScript.Meled = false;
                            roomScript.reload();
                        }
                    }
                }
            }
        }

        mazement[1][4][3].GetComponent<RoomsScript>().assignedEventId = 153;
        mazement[3][4][7].GetComponent<RoomsScript>().assignedEventId = 82;
        mazement[9][4][2].GetComponent<RoomsScript>().assignedEventId = 195;
        mazement[9][1][1].GetComponent<RoomsScript>().assignedEventId = 160;
    }

    public void Chaos(int ChaosTime)
    {
        currentSanity -= ChaosTime;
    }

    public void Money(int x)
    {
        if (money + x < 0)
        {
            eventManager.StartEvent(57);
            return;
        }
        money += x;
        CoinsText.text = money.ToString();
    }

    public void eventsReload()
    {
        buttonsCanvas.GetComponent<Canvas>().sortingOrder = (buttonsCanvas.GetComponent<Canvas>().sortingOrder + 1) % 2;
        isInEvent = !isInEvent;
        turnAroundButton.SetActive(!turnAroundButton.activeSelf);
        Events.GetComponent<CanvasGroup>().alpha = (Events.GetComponent<CanvasGroup>().alpha + 1) % 2;
        Events.GetComponent<CanvasGroup>().blocksRaycasts = !Events.GetComponent<CanvasGroup>().blocksRaycasts;
    }

    public void EventExit()
    {
        eventsReload();
        turnAroundButton.SetActive(true);

        if (currentQuest != null)
        {
            // Делаем кнопку прозрачной и неинтерактивной
            SetQuestInactive(currentQuest.GetComponent<Button>());

            // Добавляем в список завершенных квестов
            completedQuests.Add(currentQuest.GetComponent<Button>());

            currentQuest = null;
        }
    }

    private void SetQuestInactive(Button questButton)
    {
        // Делаем кнопку неинтерактивной
        questButton.interactable = false;

        // Устанавливаем прозрачность через компонент CanvasGroup
        CanvasGroup canvasGroup = questButton.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = questButton.gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = 0f; // Устанавливаем прозрачность (0.5 = 50% прозрачности)
    }

    // Функция для восстановления прозрачности и интерактивности всех квестов
    public void RestoreAllQuests()
    {
        foreach (Button quest in completedQuests)
        {
            if (quest != null)
            {
                SetQuestActive(quest);
            }
        }
        completedQuests.Clear(); // Очищаем список после восстановления
    }

    // Функция для восстановления конкретной кнопки
    private void SetQuestActive(Button questButton)
    {
        // Делаем кнопку интерактивной
        questButton.interactable = true;

        // Восстанавливаем непрозрачность
        CanvasGroup canvasGroup = questButton.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f; // Полная непрозрачность
        }
    }

    public void SetAllQuestsTransparency(float alpha, bool interactable)
    {
        foreach (Button quest in completedQuests)
        {
            if (quest != null)
            {
                quest.interactable = interactable;

                CanvasGroup canvasGroup = quest.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = quest.gameObject.AddComponent<CanvasGroup>();
                }
                canvasGroup.alpha = alpha;
            }
        }
    }

    public void QuestButton()
    {
        // Получаем текущую комнату и запускаем ее назначенное событие
        GameObject currentRoom = mazement[curPosZ][curPosY][curPosX];
        RoomsScript roomScript = currentRoom.GetComponent<RoomsScript>();

        roomScript.AssignRandomEvent();
        if (roomScript != null && roomScript.assignedEventId != -1)
        {
            eventManager.StartEvent(roomScript.assignedEventId);
        }
        else
        {
            Debug.LogWarning("No event assigned to current room!");
        }
    }

    public void AddQuest(GameObject quest)
    {
        currentQuest = quest;
    }

    public void DeleteQuest()
    {
        currentQuest = null;
    }

    public void GetCoordinate()
    {
        string coordinateText = (curPosZ + 1) + "..." + (curPosY + 1) + "..." + (curPosX + 1) + "...";

        // Устанавливаем одинаковый текст для обоих языков
        eventManager.eventNodes[187].defaultText.russianText = coordinateText;
        eventManager.eventNodes[187].defaultText.englishText = coordinateText;

        eventManager.StartEvent(187);
    }

    public void SetNextNodeInd(int index)
    {
        nextNodeInd = index;
    }

    public void asignEvent(int index)
    {
        mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().assignedEventId = index;
    }

    public void SetFirstCoordinate(int x)
    {
        predGoldRoom.x = x;
        predX = x;
    }

    public void SetSecondCoordinate(int y)
    {
        predGoldRoom.y = y;
        predY = y;
    }

    public void SetThirdCoordinate(int z)
    {
        predGoldRoom.z = z;
        predZ = z;
    }

    public void StartGreed()
    {
        GreedCurse = true;
        StartCoroutine(GreedTimer());
    }

    private IEnumerator GreedTimer()
    {
        if (predGoldRoom == realGoldRoom)
        {
            GreedTime = 3600;
        }
        else
        {
            GreedTime = 600;
        }

        float StartGreedTime = GreedTime;
        GreedCurse = true;

        Debug.Log(predGoldRoom.ToString() + " " + realGoldRoom.ToString() + " " + GreedTime);

        while (GreedTime > 0 && GreedCurse)
        {
            yield return new WaitForSeconds(1f);
            if (!invetoryIsOpen)
            {
                GreedTime -= 1;
            }
        }

        while (!isInEvent)
        {
            if (!GreedCurse)
            {
                yield break;
            }
            eventManager.StartEvent(158);
            yield break;
        }
    }

    private IEnumerator WitchTimer()
    {
        while (WitchTime > 0 && WitchCurse)
        {
            yield return new WaitForSeconds(1f);
            if (!invetoryIsOpen)
            {
                WitchTime -= 1;
            }
        }
        while (!isInEvent)
        {
            if (!WitchCurse)
            {
                yield break;
            }
            eventManager.StartEvent(87);
            yield break;
        }
    }

    public void reloadWitch()
    {
        WitchTime = 1800;
    }

    public void StartSun()
    {
        if (sunEffectObject != null)
        {
            curCoroutine=StartCoroutine(SunTimer(sunEffectObject));
        }
        else
        {
            Debug.LogWarning("Sun effect object not assigned!");
            // Запускаем без визуального эффекта
            curCoroutine = StartCoroutine(SunTimer(null));
        }
    }

    public void StopSun(GameObject sunObject)
    {
        StopCoroutine(curCoroutine);
        curCoroutine=null;

        // Сбрасываем альфа-канал при остановке
        if (sunObject != null && sunObject.activeSelf)
        {
            Image img = sunObject.GetComponent<Image>();
            if (img != null)
            {
                Color color = img.color;
                color.a = 0f;
                img.color = color;
            }
            sunObject.SetActive(false);
        }

        Debug.Log("солнце остановлено");
    }

    private IEnumerator SunTimer(GameObject sunObject)
    {
        Image img = sunObject.GetComponent<Image>();
        float a = img.color.a;
        a = 0;
        eventObjNull(sunObject);
        float elapsedTime = 0f;


        while (SunTime > 0)
        {
            yield return new WaitForSeconds(1f);
            SunTime -= 1;

            // Плавно увеличиваем альфа-канал
            if (img != null)
            {
                elapsedTime += 1f;
                float progress = elapsedTime / 30f; // 30 секунд - полное время SunTime
                Color color = img.color;
                color.a = Mathf.Clamp01(progress);
                img.color = color;
            }
        }

        // Когда время вышло, устанавливаем полную непрозрачность
        if (img != null)
        {
            Color color = img.color;
            color.a = 1f;
            img.color = color;
        }

        eventManager.currentNodeIndex = 132;
        eventManager.DisplayCurrentNode();
    }

    public void StartPride()
    {
        if (prideEffectObject != null)
        {
           curCoroutine = StartCoroutine(PrideTimer(prideEffectObject));
        }
        else
        {
            Debug.LogWarning("Pride effect object not assigned!");
            // Запускаем без визуального эффекта
            curCoroutine = StartCoroutine(PrideTimer(null));
        }
    }

    public void StopPride(GameObject prideObject)
    {
        StopCoroutine(curCoroutine);
        curCoroutine = null;

        // Сбрасываем альфа-канал при остановке
        if (prideObject != null && prideObject.activeSelf)
        {
            Image img = prideObject.GetComponent<Image>();
            if (img != null)
            {
                Color color = img.color;
                color.a = 0f;
                img.color = color;
            }
            prideObject.SetActive(false);
        }
    }

    private IEnumerator PrideTimer(GameObject prideObject)
    {
        eventObjNull(prideObject);
        Image img = prideObject != null ? prideObject.GetComponent<Image>() : null;
        float elapsedTime = 0f;

        float a = img.color.a;
        a = 0;

        while (PrideTime > 0)
        {
            yield return new WaitForSeconds(1f);
            PrideTime -= 1;

            // Плавно увеличиваем альфа-канал
            if (img != null)
            {
                elapsedTime += 1f;
                float progress = elapsedTime / 30f; // 30 секунд - полное время PrideTime
                Color color = img.color;
                color.a = Mathf.Clamp01(progress);
                img.color = color;
            }
        }

        // Когда время вышло, устанавливаем полную непрозрачность
        if (img != null)
        {
            Color color = img.color;
            color.a = 1f;
            img.color = color;
        }

        eventManager.currentNodeIndex = 132;
        eventManager.DisplayCurrentNode();
    }


    public void StartCorrosion()
    {
        StartCoroutine(CorrosionTimer());
    }

    private IEnumerator CorrosionTimer()
    {
        while (corrosionTime > 0)
        {
            yield return new WaitForSeconds(1f);
            if (!invetoryIsOpen)
            {
                corrosionTime -= 1;
            }
        }
        eventManager.StartEvent(149);
    }

    public void GetSin()
    {
        Vector3Int currentRoom = new Vector3Int(predX, predY, predZ);
        
        // Проверяем, не использовалась ли уже эта комната
        if (usedSinRooms.Contains(currentRoom))
        {
            // Комната уже использовалась - не засчитываем грех
            eventManager.eventNodes[eventManager.currentNodeIndex].defaultChoices[0].nextNodeIndex = 120;
            return;
        }

        RoomsScript roomsScript = mazement[predX][predY][predZ].GetComponent<RoomsScript>();
        int ev = roomsScript.assignedEventId;

        for (int i = 0; i < 5; i++)
        {
            if (sins[i] == ev)
            {
                sincount++;
                Debug.Log("грех");

                // Добавляем комнату в список использованных
                usedSinRooms.Add(currentRoom);

                if (sincount == 4)
                {
                    eventManager.eventNodes[eventManager.currentNodeIndex].defaultChoices[0].nextNodeIndex = 122;
                    return;
                }
                else
                {
                    eventManager.eventNodes[eventManager.currentNodeIndex].defaultChoices[0].nextNodeIndex = 121;
                    return;
                }
            }
            else
            {
                eventManager.eventNodes[eventManager.currentNodeIndex].defaultChoices[0].nextNodeIndex = 120;
            }
        }
    }


    public void GetGoldRoom()
    {
        realGoldRoom = new Vector3(curPosZ, curPosY, curPosX);
    }

    public void UpdateAltar(int currentCurse)
    {
        InventoryManafer inventorymanafer = inventory.GetComponent<InventoryManafer>();
        if (currentCurse == Altar[AltarProgress])
        {
            AltarProgress += 1;
        }
        else
        {
            AltarProgress = 0;
        }

        if (currentCurse == 1)
        {
            inventorymanafer.RemoveItem(inventorymanafer.items.Count - 1);
            inventorymanafer.inventory_limit--;
            OnInventoryChanged(); // Обновляем текст
        }
        else if (currentCurse == 2)
        {
            for (int i=0; i<10; i++)
            {
                if (inventorymanafer.items[i] == null)
                {
                    inventorymanafer.RemoveItem(i-1);
                    OnInventoryChanged(); // Обновляем текст
                    return;
                }
            }
            inventorymanafer.RemoveItem(inventorymanafer.items.Count - 1);
        }
        else
        {
            Chaos(60);
        }
    }

    public void AltarSecret()
    {
        if (AltarProgress == 7)
        {
            EventManager.eventNodes[148].itemVariants[0].alternativeChoices[0].nextNodeIndex=150;
            AltarProgress = 0;
        }
    }

    public void deleteTrap(int i)
    {
        if (i == 1)
        {
            foreach (var room in Traps1)
            {
                room.isTrap = !room.isTrap;
            }
        }
        else if (i == 2)
        {
            foreach (var room in Traps2)
            {
                room.isTrap = !room.isTrap;
            }
        }
        else if (i == 3)
        {
            foreach (var room in Traps3)
            {
                room.isTrap = !room.isTrap;
            }
        }
        else
        {
            foreach (var room in Traps4)
            {
                room.isTrap = !room.isTrap;
            }
        }
    }

    public void switchFlag()
    {
        HasAllAmulet = true;
    }

    public void Tovoid()
    {
        int prevZ = curPosZ;
        int prevY = curPosY;
        int prevX = curPosX;

        curPosZ = 9;
        curPosY = 9;
        curPosX = 8;

        mazement[prevZ][prevY][prevX].SetActive(false);
        mazement[curPosZ][curPosY][curPosX].SetActive(true);
        mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();
    }

    public void EnvyRead(int i)
    {
        if (i == 1 && !WrathRead)
        {
            WrathRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("гнев");
            return;
        }

        if (i == 2 && !GreedRead)
        {
            GreedRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("алчность");
            return;
        }

        if (i == 3 && !GluttonyRead)
        {
            GluttonyRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("чревоугодие");
            return;
        }

        if (i == 4 && !LustRead)
        {
            LustRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("похоть");
            return;
        }

        if (i == 5 && !LazinessRead)
        {
            LazinessRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("лень");
            return;
        }

        if (i == 6 && !PrideRead)
        {
            PrideRead = true;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("гордыня");
            return;
        }

        if (i == 7 && EnvyCount == 6)
        {
            eventManager.eventNodes[eventManager.currentNodeIndex].itemVariants[6].alternativeChoices[3].nextNodeIndex =183;
            EnvyCount += 1;
            Debug.Log(EnvyCount);
            Debug.Log("зависть");
            return;
        }
    }

    private IEnumerator RoomStayTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            if (!invetoryIsOpen)
            {
                // Проверяем, находится ли игрок в той же комнате
                Vector3Int currentRoom = new Vector3Int(curPosX, curPosY, curPosZ);

                if (currentRoom == lastRoomPosition && !isInEvent)
                {
                    // Игрок все еще в той же комнате
                    roomStayTimer += 1f;

                    // Проверяем, достигли ли порога в 10 минут
                    if (roomStayTimer >= roomStayThreshold && !LazinessAmuletGiven)
                    {
                        GiveEnvyAmulet();
                    }
                }
                else
                {
                    // Игрок сменил комнату или находится в событии
                    if (currentRoom != lastRoomPosition)
                    {
                        // Сброс таймера при смене комнаты
                        roomStayTimer = 0f;
                        lastRoomPosition = currentRoom;
                    }
                }
            }
        }
    }

    private void GiveEnvyAmulet()
    {
        LazinessAmuletGiven = true;
        getLazinessAmulet();
        eventManager.StartEvent(127);

        // Останавливаем корутину, так как амулет уже выдан
        if (roomStayCoroutine != null)
        {
            StopCoroutine(roomStayCoroutine);
            roomStayCoroutine = null;
        }
    }

    public void eventObj(GameObject gameObject)
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            if (gameObject.GetComponent<Image>() != null)
            {
                float a = gameObject.GetComponent<Image>().color.a;
                a = 1;
            }                                                                                                                             
            mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload(1); ;
        }
        else
        {
            gameObject.SetActive(false);
            mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();
        }
    }

    public void eventObjNull(GameObject gameObject)
    {
        if (!gameObject.activeSelf)
        {
            if (gameObject.GetComponent<Image>() != null)
            {
                float a = gameObject.GetComponent<Image>().color.a;
                a = 0;
            }
            gameObject.SetActive(true);
            mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload(1); ;
        }
        else
        {
            gameObject.SetActive(false);
            mazement[curPosZ][curPosY][curPosX].GetComponent<RoomsScript>().reload();
        }
    }

    public void CloseEventObj()
    {
        foreach (Transform scene in EventCanvas.transform)
        {
            if (scene.gameObject.activeSelf)
            {
                eventObj(scene.gameObject);
            }
        }
    }

    public void UnlockEndGameAchievement()
    {
        if (achievementManager != null)
        {
            achievementManager.UnlockAchievement(AchievementManager.ACH_END_GAME);
        }
    }

    public void CompleteGameWithAnimation()
    {
        StopAllCoroutines();
        StartCoroutine(CompleteGameSequence());
    }

    private IEnumerator CompleteGameSequence()
    {
        endgame = true;
        float delay = 20f;
        // Останавливаем все корутины

        // Включаем музыку завершения
        MusicManager musicManager = FindObjectOfType<MusicManager>();
        if (musicManager != null)
        {
            // Блокируем автоматическую смену музыки и включаем финальную
            musicManager.ForcePlayMusic("end");
        }

        // Плавное затемнение до полной темноты (альфа = 1) за 3 секунды
        fadeScript.FadeTo(1f, delay);

        Debug.Log(fadeScript.isFading);
        float timer = 0f;

        while (timer < delay+1)
        {
            timer += 1;
            Debug.Log(timer);
            yield return new WaitForSeconds(1f);
        }
        Debug.Log("темно");

        // Выключаем затемнение и включаем специальный конечный канвас
        fadeScript.ForceHideAndDestroyFade();
        if (endGameCanvas != null)
        {
            endGameCanvas.SetActive(true);

            // Сначала скрываем все объекты которые должны плавно появляться
            foreach (var obj in endGameObjectsToFadeIn)
            {
                if (obj != null)
                {
                    CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
                    if (canvasGroup == null)
                    {
                        canvasGroup = obj.AddComponent<CanvasGroup>();
                    }
                    canvasGroup.alpha = 0f;
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                }
            }

            // Запускаем плавное появление объектов
            yield return StartCoroutine(FadeInEndGameObjects());
        }

        // Ждем завершения музыки
        if (musicManager != null)
        {
            // Ждем пока музыка не закончится
            while (musicManager.IsMusicPlaying() && musicManager.GetCurrentTrackName() == "end")
            {
                yield return new WaitForSeconds(0.5f);
            }
        }
        else
        {
            // Если менеджера музыки нет, ждем фиксированное время
            yield return new WaitForSeconds(5f);
        }

        // Выключаем конечный канвас
        if (endGameCanvas != null)
        {
            endGameCanvas.SetActive(false);
        }

        // Вызываем перезагрузку игры
        ReloadGame();

        // Включаем плавное осветление (быстрее чем затемнение - 1.5 секунды вместо 3)
        fadeScript.FadeTo(0f, 3f);
    }

    // Корутина для плавного появления объектов на конечном канвасе
    private IEnumerator FadeInEndGameObjects()
    {
        foreach (var obj in endGameObjectsToFadeIn)
        {
            if (obj != null)
            {
                CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    // Плавное появление
                    yield return StartCoroutine(FadeCanvasGroup(canvasGroup, 0f, 1f, fadeInDuration));

                    // Делаем объект интерактивным после появления
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }

                // Задержка перед появлением следующего объекта
                yield return new WaitForSeconds(fadeInDelay);
            }
        }
    }

    // Вспомогательная корутина для плавного изменения прозрачности CanvasGroup
    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        canvasGroup.alpha = to;
    }

    public void ForseDeath()
    {
        if (!invetoryIsOpen)
        {
            Death();
        }
    }

    public void reloadEvents()
    {
        eventManager.RestoreAllEventNodes();
    }
}