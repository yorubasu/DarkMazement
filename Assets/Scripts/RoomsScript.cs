using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class RoomsScript : MonoBehaviour
{
    public bool isTrap;
    public bool isEvent;
    public bool isOpen;

    public int assignedEventId = -1;

    public MazementScript MazementManager;

    public GameObject firstRoom;
    public GameObject secondRoom;
    public GameObject thirdRoom;
    public GameObject fourthRoom;

    public GameObject LightRoom;
    public GameObject DarkRoom;
    private bool islight = true;

    public Canvas canvas;

    public bool Meled;
    public GameObject LightMel;
    public GameObject DarkMel;

    // Новые поля для номеров комнат и предметов
    public string roomNumber = "0000"; // 4-значный номер комнаты

    // Предметы для второго числа (1-3)
    public GameObject[] secondNumberItemsLight = new GameObject[3];
    public GameObject[] secondNumberItemsDark = new GameObject[3];

    // Предметы для третьего числа (1-5)
    public GameObject[] thirdNumberItemsLight = new GameObject[4];
    public GameObject[] thirdNumberItemsDark = new GameObject[4];

    // Предметы для четвертого числа (1-3)
    public GameObject[] fourthNumberItemsLight = new GameObject[3];
    public GameObject[] fourthNumberItemsDark = new GameObject[3];

    void Start()
    {
        MazementManager = GameObject.FindWithTag("MazementManager").GetComponent<MazementScript>();

        canvas.worldCamera = Camera.main;

        if (MazementManager.isLampActive && !islight)
        {
            LightRoom.SetActive(true);
            DarkRoom.SetActive(false);
            islight = true;
        }
        else if (!MazementManager.isLampActive && islight)
        {
            DarkRoom.SetActive(true);
            LightRoom.SetActive(false);
            islight = false;
        }

        // Применяем настройки номера комнаты при старте
        ApplyRoomNumberSettings();
    }

    // Метод для применения настроек номера комнаты
    public void ApplyRoomNumberSettings()
    {
        if (roomNumber.Length != 4) return;

        // Первое число - поворот
        if (roomNumber[0] == '1')
        {
            ApplyRotation180(firstRoom);
            ApplyRotation180(secondRoom);
            ApplyRotation180(thirdRoom);
            ApplyRotation180(fourthRoom);
            ApplyRotation180(LightRoom);
            ApplyRotation180(DarkRoom);
        }

        // Второе число - предметы (1-7)
        int secondNum = int.Parse(roomNumber[1].ToString());
        ActivateSecondNumberItems(secondNum);

        // Третье число - предметы (1-5)
        int thirdNum = int.Parse(roomNumber[2].ToString());
        ActivateNumberItems(thirdNum, thirdNumberItemsLight, thirdNumberItemsDark);

        // Четвертое число - предметы (1-3)
        int fourthNum = int.Parse(roomNumber[3].ToString());
        ActivateNumberItems(fourthNum, fourthNumberItemsLight, fourthNumberItemsDark);
    }

    // Метод для применения поворота на 180 градусов по Z
    private void ApplyRotation180(GameObject obj)
    {
        if (obj != null)
        {
            obj.transform.rotation = Quaternion.Euler(0, 0, 180);
        }
    }

    // Метод для активации предметов второго числа с дополнительными проверками
    private void ActivateSecondNumberItems(int number)
    {
        // Деактивируем все предметы этой группы
        for (int i = 0; i < secondNumberItemsLight.Length; i++)
        {
            if (secondNumberItemsLight[i] != null) secondNumberItemsLight[i].SetActive(false);
            if (secondNumberItemsDark[i] != null) secondNumberItemsDark[i].SetActive(false);
        }

        // Активируем предметы в зависимости от номера
        if (number >= 1 && number <= 3)
        {
            // Для чисел 1-3 активируем один соответствующий предмет
            if (secondNumberItemsLight[number - 1] != null)
            {
                secondNumberItemsLight[number - 1].SetActive(true);
            }
            if (secondNumberItemsDark[number - 1] != null)
            {
                secondNumberItemsDark[number - 1].SetActive(true);
            }
        }
        else if (number >= 4 && number <= 6)
        {
            // Для чисел 4-6 активируем два предмета
            int firstItem = 0;
            int secondItem = 0;

            switch (number)
            {
                case 4:
                    firstItem = 0; // Первый предмет
                    secondItem = 1; // Второй предмет
                    break;
                case 5:
                    firstItem = 0; // Первый предмет
                    secondItem = 2; // Третий предмет
                    break;
                case 6:
                    firstItem = 1; // Второй предмет
                    secondItem = 2; // Третий предмет
                    break;
            }

            // Активируем выбранные предметы для светлой версии
            if (firstItem < secondNumberItemsLight.Length && secondNumberItemsLight[firstItem] != null)
                secondNumberItemsLight[firstItem].SetActive(true);
            if (secondItem < secondNumberItemsLight.Length && secondNumberItemsLight[secondItem] != null)
                secondNumberItemsLight[secondItem].SetActive(true);

            // Активируем выбранные предметы для темной версии
            if (firstItem < secondNumberItemsDark.Length && secondNumberItemsDark[firstItem] != null)
                secondNumberItemsDark[firstItem].SetActive(true);
            if (secondItem < secondNumberItemsDark.Length && secondNumberItemsDark[secondItem] != null)
                secondNumberItemsDark[secondItem].SetActive(true);
        }
        else if (number == 7)
        {
            // Для числа 7 активируем все три предмета
            for (int i = 0; i < secondNumberItemsLight.Length; i++)
            {
                if (secondNumberItemsLight[i] != null) secondNumberItemsLight[i].SetActive(true);
                if (secondNumberItemsDark[i] != null) secondNumberItemsDark[i].SetActive(true);
            }
        }
    }

    // Метод для активации предметов по номеру (для третьего и четвертого чисел)
    private void ActivateNumberItems(int number, GameObject[] lightItems, GameObject[] darkItems)
    {
        // Деактивируем все предметы этой группы
        for (int i = 0; i < lightItems.Length; i++)
        {
            if (lightItems[i] != null) lightItems[i].SetActive(false);
            if (darkItems[i] != null) darkItems[i].SetActive(false);
        }

        // Активируем соответствующий предмет (если номер в допустимом диапазоне)
        if (number >= 1 && number <= lightItems.Length && lightItems[number - 1] != null)
        {
            lightItems[number - 1].SetActive(true);
        }
        if (number >= 1 && number <= darkItems.Length && darkItems[number - 1] != null)
        {
            darkItems[number - 1].SetActive(true);
        }
    }

    public void AssignRandomEvent()
    {
        if (assignedEventId != -1)
        {
            return;
        }

        if (MazementManager.nextNodeInd != -1)
        {
            assignedEventId = MazementManager.nextNodeInd;

            // Удаляем последний ивент из соответствующего списка в зависимости от типа комнаты
            if (isOpen)
            {
                // Для открытой комнаты
                if (MazementManager.openRoomEvents.Count > 0)
                {
                    MazementManager.openRoomEvents.RemoveAt(MazementManager.openRoomEvents.Count - 1);
                }
            }
            else
            {
                // Для закрытой комнаты
                if (MazementManager.closedRoomEvents.Count > 0)
                {
                    MazementManager.closedRoomEvents.RemoveAt(MazementManager.closedRoomEvents.Count - 1);
                }
            }

            MazementManager.nextNodeInd = -1;
            return;
        }
        if (isOpen)
        {
            // Для открытой комнаты
            if (MazementManager.openRoomEvents.Count > 0)
            {
                int randomIndex = Random.Range(0, MazementManager.openRoomEvents.Count);
                assignedEventId = MazementManager.openRoomEvents[randomIndex];
                MazementManager.openRoomEvents.RemoveAt(randomIndex);
            }
        }
        else
        {
            // Для закрытой комнаты
            if (MazementManager.closedRoomEvents.Count > 0)
            {
                int randomIndex = Random.Range(0, MazementManager.closedRoomEvents.Count);
                assignedEventId = MazementManager.closedRoomEvents[randomIndex];
                MazementManager.closedRoomEvents.RemoveAt(randomIndex);
            }
        }
    }

    public void reload(int i = 0)
    {
        if (MazementManager.isLampActive && !islight)
        {
            LightRoom.SetActive(true);
            DarkRoom.SetActive(false);
            islight = true;
        }
        else if (!MazementManager.isLampActive && islight)
        {
            DarkRoom.SetActive(true);
            LightRoom.SetActive(false);
            islight = false;
        }

        if (Meled)
        {
            LightMel.SetActive(true);
            DarkMel.SetActive(true);
        }
        else
        {
            LightMel.SetActive(false);
            DarkMel.SetActive(false);
        }

        // Если i = 1, скрыть все декорации
        if (i == 1)
        {
            firstRoom.SetActive(false);
            secondRoom.SetActive(false);
            thirdRoom.SetActive(false);
            fourthRoom.SetActive(false);

            // Скрываем все декорации из массивов предметов
            HideAllDecorations();
            return;
        }

        if (i != 0)
        {
            firstRoom.SetActive(false);
            secondRoom.SetActive(false);
            thirdRoom.SetActive(false);
            fourthRoom.SetActive(false);
            return;
        }

        if (MazementManager.napr == 0)
        {
            firstRoom.SetActive(true);
            secondRoom.SetActive(false);
            thirdRoom.SetActive(false);
            fourthRoom.SetActive(false);
        }

        if (MazementManager.napr == 1)
        {
            firstRoom.SetActive(false);
            secondRoom.SetActive(true);
            thirdRoom.SetActive(false);
            fourthRoom.SetActive(false);
        }

        if (MazementManager.napr == 2)
        {
            firstRoom.SetActive(false);
            secondRoom.SetActive(false);
            thirdRoom.SetActive(true);
            fourthRoom.SetActive(false);
        }

        if (MazementManager.napr == 3)
        {
            firstRoom.SetActive(false);
            secondRoom.SetActive(false);
            thirdRoom.SetActive(false);
            fourthRoom.SetActive(true);
        }

        // В конце метода включаем нужные декорации на основе номера комнаты
        ApplyRoomNumberSettings();
    }

    // Метод для скрытия всех декораций
    private void HideAllDecorations()
    {
        // Скрываем все предметы из массивов декораций
        for (int i = 0; i < secondNumberItemsLight.Length; i++)
        {
            if (secondNumberItemsLight[i] != null) secondNumberItemsLight[i].SetActive(false);
            if (secondNumberItemsDark[i] != null) secondNumberItemsDark[i].SetActive(false);
        }

        for (int i = 0; i < thirdNumberItemsLight.Length; i++)
        {
            if (thirdNumberItemsLight[i] != null) thirdNumberItemsLight[i].SetActive(false);
            if (thirdNumberItemsDark[i] != null) thirdNumberItemsDark[i].SetActive(false);
        }

        for (int i = 0; i < fourthNumberItemsLight.Length; i++)
        {
            if (fourthNumberItemsLight[i] != null) fourthNumberItemsLight[i].SetActive(false);
            if (fourthNumberItemsDark[i] != null) fourthNumberItemsDark[i].SetActive(false);
        }
    }

    private void Update()
    {
        if (MazementManager.isLampActive && !islight)
        {
            LightRoom.SetActive(true);
            DarkRoom.SetActive(false);
            islight = true;
        }
        else if (!MazementManager.isLampActive && islight)
        {
            DarkRoom.SetActive(true);
            LightRoom.SetActive(false);
            islight = false;
        }
    }

    public void questButton(int index)
    {
        MazementManager.isInEvent = true;
        MazementManager.EventManager.StartEvent(index);
    }
}