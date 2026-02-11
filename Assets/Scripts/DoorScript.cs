using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DoorScript : MonoBehaviour
{
    public MazementScript MazementManager;

    public bool isRight;
    public bool isLeft;
    public bool isMiddle;

    private int previousX;
    private int previousY;
    private int previousZ;

    public Sprite lightDoor;
    public Sprite darkDoor;
    private bool islight = true;
    private Image image;

    public bool isup;
    public bool isdown;

    public bool isjungle;

    [Header("Transition Effects")]
    public FadeScript fade; // Добавьте ссылку на UI Image для затемнения
    public float fadeDuration = 0.5f; // Длительность эффекта затемнения

    [Header("Trap Indicator")]
    public GameObject trapIndicator; // Ссылка на UI объект символа ловушки
    public Vector3 trapIndicatorOffset = new Vector3(0, 50, 0); // Смещение относительно двери

    private bool isProcessingClick = false; // Флаг для предотвращения множественных нажатий


    private void Start()
    {
        MazementManager = GameObject.FindWithTag("MazementManager").GetComponent<MazementScript>();
        image = GetComponent<Image>();

        if (!isjungle)
        {
            if (MazementManager.isLampActive && !islight)
            {
                image.sprite = lightDoor;
                islight = true;
            }
            else if (!MazementManager.isLampActive && islight)
            {
                image.sprite = darkDoor;
                islight = false;
            }
        }

        if (fade == null)
        {
            GameObject fadeObj = GameObject.Find("FadeImage");
            if (fadeObj != null) fade = fadeObj.GetComponent<FadeScript>();
        }

        if (trapIndicator != null)
        {
            trapIndicator.SetActive(false);
            trapIndicator.transform.localPosition = trapIndicatorOffset;
        }
    }

    public void Click()
    {
        if (MazementManager.invetoryIsOpen || fade.isFading || MazementManager.isInEvent || isProcessingClick)
        {
            return;
        }

        if (!isjungle)
        {
            if (MazementManager.mazement[MazementManager.curPosZ][MazementManager.curPosY][MazementManager.curPosX].GetComponent<RoomsScript>().isTrap)
            {
                if (MazementManager.hasImune)
                {
                    MazementManager.hasImune = false;
                }
                else
                {
                    MazementManager.eventManager.StartEvent(152);
                    return;
                }
            }
        }
        StartCoroutine(ClickSequence());
    }

    private IEnumerator ClickSequence()
    {
        isProcessingClick = true;

        // Запускаем затемнение
        fade.Fade();

        // Ждем завершения затемнения
        yield return new WaitUntil(() => fade.isFade);

        // Сохраняем предыдущие координаты
        previousX = MazementManager.curPosX;
        previousY = MazementManager.curPosY;
        previousZ = MazementManager.curPosZ;

        // Выполняем перемещение
        PerformMovement();

        // Выполняем переход к новой комнате
        GoToNewRoom();

        isProcessingClick = false;
    }

    private void PerformMovement()
    {
        if (isup)
        {
            MazementManager.curPosZ -= 1;
        }
        else if (isdown)
        {
            MazementManager.curPosZ += 1;
        }

        if (MazementManager.napr == 0)
        {
            if (isRight)
            {
                MazementManager.napr = 1;
                MazementManager.curPosX += 1;
            }
            if (isLeft)
            {
                MazementManager.napr = 3;
                MazementManager.curPosX -= 1;
            }
            if (isMiddle)
            {
                MazementManager.napr = 0;
                MazementManager.curPosY -= 1;
            }
        }
        else if (MazementManager.napr == 1)
        {
            if (isRight)
            {
                MazementManager.napr = 2;
                MazementManager.curPosY += 1;
            }
            if (isLeft)
            {
                MazementManager.napr = 0;
                MazementManager.curPosY -= 1;
            }
            if (isMiddle)
            {
                MazementManager.napr = 1;
                MazementManager.curPosX += 1;
            }
        }
        else if (MazementManager.napr == 2)
        {
            if (isRight)
            {
                MazementManager.napr = 3;
                MazementManager.curPosX -= 1;
            }
            if (isLeft)
            {
                MazementManager.napr = 1;
                MazementManager.curPosX += 1;
            }
            if (isMiddle)
            {
                MazementManager.napr = 2;
                MazementManager.curPosY += 1;
            }
        }
        else if (MazementManager.napr == 3)
        {
            if (isRight)
            {
                MazementManager.napr = 0;
                MazementManager.curPosY -= 1;
            }
            if (isLeft)
            {
                MazementManager.napr = 2;
                MazementManager.curPosY += 1;
            }
            if (isMiddle)
            {
                MazementManager.napr = 3;
                MazementManager.curPosX -= 1;
            }
        }

        Debug.Log(MazementManager.curPosX + " " + MazementManager.curPosY + " " + MazementManager.curPosZ);
    }

    private void GoToNewRoom()
    {
        if (MazementManager.curPosX >= 0 && MazementManager.curPosX < 10 && MazementManager.curPosY >= 0 && MazementManager.curPosY < 10)
        {
            if (!isjungle)
            {
                MazementManager.mazement[previousZ][previousY][previousX].SetActive(false);
            }
            else
            {
                MazementManager.jungle1.SetActive(false);
                MazementManager.jungle2.SetActive(false);
                MazementManager.turnAroundButton.SetActive(true);
            }
            MazementManager.mazement[MazementManager.curPosZ][MazementManager.curPosY][MazementManager.curPosX].SetActive(true);
            MazementManager.mazement[MazementManager.curPosZ][MazementManager.curPosY][MazementManager.curPosX].GetComponent<RoomsScript>().reload();

            if (MazementManager.curPosZ == 9 && MazementManager.curPosY == 1 && MazementManager.curPosX == 1)
            {
                MazementManager.eventManager.StartEvent(160);
            }
        }
        else
        {
            MazementManager.mazement[previousZ][previousY][previousX].SetActive(false);

            if (!MazementManager.LampInInventory)
            {
                MazementManager.jungle1.SetActive(true);
            }
            else
            {
                MazementManager.jungle2.SetActive(true);
            }
            MazementManager.turnAroundButton.SetActive(false);
            MazementManager.napr = 1;
        }
    }

    private void Update()
    {
        if (!isjungle)
        {
            if (MazementManager.isLampActive && !islight)
            {
                image.sprite = lightDoor;
                islight = true;
            }
            else if (!MazementManager.isLampActive && islight)
            {
                image.sprite = darkDoor;
                islight = false;
            }
        }

        UpdateTrapIndicator();
    }

    private void UpdateTrapIndicator()
    {
        if (trapIndicator != null)
        {
            // Определяем координаты комнаты за этой дверью
            int targetX = MazementManager.curPosX;
            int targetY = MazementManager.curPosY;
            int targetZ = MazementManager.curPosZ;

            if (isup)
            {
                targetZ--;
            }
            else if (isdown)
            {
                targetZ++;
            }

            if (isMiddle)
            { 
                if (MazementManager.napr == 0) targetY--;
                else if (MazementManager.napr == 1) targetX++;
                else if (MazementManager.napr == 2) targetY++;
                else if (MazementManager.napr == 3) targetX--;
            }
            else if (isRight)
            {
                if (MazementManager.napr == 0) targetX++;
                else if (MazementManager.napr == 1) targetY++;
                else if (MazementManager.napr == 2) targetX--;
                else if (MazementManager.napr == 3) targetY--;
            }
            else if (isLeft)
            {
                if (MazementManager.napr == 0) targetX--;
                else if (MazementManager.napr == 1) targetY--;
                else if (MazementManager.napr == 2) targetX++;
                else if (MazementManager.napr == 3) targetY++;
            }

            // Проверяем, является ли комната за дверью ловушкой
            bool isTrapRoom = CheckForTrapInRoom(targetX, targetY, targetZ);
            trapIndicator.SetActive(isTrapRoom);
        }
    }

    private bool CheckForTrapInRoom(int x, int y, int z)
    {
        if (z >= 0 && z < 10 &&
            y >= 0 && y < 10 &&
            x >= 0 && x < 10)
        {
            GameObject room = MazementManager.mazement[z][y][x];
            if (room != null)
            {
                RoomsScript roomScript = room.GetComponent<RoomsScript>();
                return roomScript != null && roomScript.isTrap;
            }
        }
        return false;
    }
}