using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmoothDynamicCameraShake : MonoBehaviour
{
    [Header("Настройки тряски")]
    public float baseShakeMagnitude = 2f;
    public float maxShakeMagnitude = 10f;
    public float shakeSpeed = 30f;

    [Header("Автоматическое добавление элементов")]
    public bool autoFindAllElements = true;
    public bool excludeCanvases = false;
    public List<Canvas> excludedCanvases = new List<Canvas>();

    [Header("Типы элементов для тряски")]
    public bool shakeImages = true;
    public bool shakeButtons = true;
    public bool shakeText = true;
    public bool shakePanels = true;

    [Header("Конкретные элементы для тряски")]
    public List<RectTransform> elementsToShake = new List<RectTransform>();

    private MazementScript mazementManager;
    private Dictionary<RectTransform, Vector2> initialAnchoredPositions = new Dictionary<RectTransform, Vector2>();
    private Coroutine shakeCoroutine;

    void Awake()
    {
        mazementManager = FindObjectOfType<MazementScript>();
    }

    void Start()
    {
        InitializeShake();
        StartShake();
    }

    void OnEnable()
    {
        StartShake();
    }

    void OnDisable()
    {
        StopShake();
    }

    private void InitializeShake()
    {
        // Автоматически находим и добавляем все элементы
        if (autoFindAllElements)
        {
            FindAndAddAllElements();
        }

        // Сохраняем начальные позиции только активных элементов
        foreach (var element in elementsToShake)
        {
            if (element != null && element.gameObject.activeInHierarchy)
            {
                initialAnchoredPositions[element] = element.anchoredPosition;
            }
        }

        Debug.Log($"Инициализировано тряска для {initialAnchoredPositions.Count} UI элементов");
    }

    private void FindAndAddAllElements()
    {
        // Находим все канвасы
        Canvas[] allCanvases = FindObjectsOfType<Canvas>(true);

        foreach (Canvas canvas in allCanvases)
        {
            // Пропускаем исключенные канвасы
            if (excludeCanvases && excludedCanvases.Contains(canvas))
                continue;

            // Находим все RectTransform в этом канвасе
            RectTransform[] allRectTransforms = canvas.GetComponentsInChildren<RectTransform>(true);

            foreach (RectTransform rectTransform in allRectTransforms)
            {
                // Пропускаем сам канвас
                if (rectTransform == canvas.GetComponent<RectTransform>())
                    continue;

                // Пропускаем уже добавленные элементы
                if (elementsToShake.Contains(rectTransform))
                    continue;

                // Проверяем тип элемента
                if (ShouldShakeElement(rectTransform))
                {
                    elementsToShake.Add(rectTransform);
                }
            }
        }

        Debug.Log($"Найдено {elementsToShake.Count} UI элементов для тряски");
    }

    private bool ShouldShakeElement(RectTransform rectTransform)
    {
        // Проверяем компоненты для фильтрации
        if (!shakeImages && rectTransform.GetComponent<UnityEngine.UI.Image>())
            return false;

        if (!shakeButtons && rectTransform.GetComponent<UnityEngine.UI.Button>())
            return false;

        if (!shakeText && rectTransform.GetComponent<TMPro.TextMeshProUGUI>())
            return false;

        if (!shakeText && rectTransform.GetComponent<UnityEngine.UI.Text>())
            return false;

        // Панели обычно не имеют специфичных компонентов, проверяем по размеру
        if (!shakePanels && rectTransform.sizeDelta.x > 200 && rectTransform.sizeDelta.y > 200)
            return false;

        return true;
    }

    public void StartShake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    public void StopShake()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
            ResetAllElements();
        }
    }

    private IEnumerator ShakeCoroutine()
    {
        float timer = 0f;

        while (true)
        {
            if (mazementManager != null)
            {
                float shakeStrength = CalculateShakeStrength();

                // Обновляем начальные позиции для элементов, которые стали активными
                UpdateInitialPositions();

                // Обновляем тряску для каждого активного элемента
                foreach (var element in elementsToShake)
                {
                    if (element != null && element.gameObject.activeInHierarchy)
                    {
                        // Если это новый активный элемент, сохраняем его позицию
                        if (!initialAnchoredPositions.ContainsKey(element))
                        {
                            initialAnchoredPositions[element] = element.anchoredPosition;
                        }

                        // Разные фазы тряски для каждого элемента
                        float phaseOffset = element.GetInstanceID() * 0.1f;

                        float xShake = Mathf.PerlinNoise(timer + phaseOffset, 0) * 2 - 1;
                        float yShake = Mathf.PerlinNoise(0, timer + phaseOffset) * 2 - 1;

                        Vector2 shakeOffset = new Vector2(xShake, yShake) * shakeStrength;
                        element.anchoredPosition = initialAnchoredPositions[element] + shakeOffset;
                    }
                    else if (element != null && !element.gameObject.activeInHierarchy)
                    {
                        // Если элемент стал неактивным, удаляем его из initialAnchoredPositions
                        if (initialAnchoredPositions.ContainsKey(element))
                        {
                            initialAnchoredPositions.Remove(element);
                        }
                    }
                }

                timer += Time.deltaTime * shakeSpeed;
            }

            yield return null;
        }
    }

    private void UpdateInitialPositions()
    {
        // Обновляем начальные позиции для всех активных элементов
        foreach (var element in elementsToShake)
        {
            if (element != null && element.gameObject.activeInHierarchy)
            {
                if (!initialAnchoredPositions.ContainsKey(element))
                {
                    initialAnchoredPositions[element] = element.anchoredPosition;
                }
            }
        }
    }

    private float CalculateShakeStrength()
    {
        if (mazementManager == null)
        {
            return baseShakeMagnitude;
        }

        float normalizedY = Mathf.Clamp01(mazementManager.curPosY / 9f);
        float strength = Mathf.Lerp(baseShakeMagnitude, maxShakeMagnitude, normalizedY);

        return strength;
    }

    // Методы для динамического управления элементами
    public void AddElement(RectTransform element)
    {
        if (element != null && !elementsToShake.Contains(element))
        {
            elementsToShake.Add(element);
            if (element.gameObject.activeInHierarchy)
            {
                initialAnchoredPositions[element] = element.anchoredPosition;
            }
        }
    }

    public void RemoveElement(RectTransform element)
    {
        if (elementsToShake.Contains(element))
        {
            if (initialAnchoredPositions.ContainsKey(element))
            {
                if (element.gameObject.activeInHierarchy)
                {
                    element.anchoredPosition = initialAnchoredPositions[element];
                }
                initialAnchoredPositions.Remove(element);
            }
            elementsToShake.Remove(element);
        }
    }

    // Сброс всех элементов в исходные позиции
    private void ResetAllElements()
    {
        foreach (var kvp in initialAnchoredPositions)
        {
            if (kvp.Key != null && kvp.Key.gameObject.activeInHierarchy)
            {
                kvp.Key.anchoredPosition = kvp.Value;
            }
        }
        initialAnchoredPositions.Clear();
    }

    // Метод для отладки
    public void DebugInfo()
    {
        Debug.Log($"Всего элементов: {elementsToShake.Count}, Активных: {initialAnchoredPositions.Count}");
        Debug.Log($"MazementManager: {mazementManager != null}, curPosY: {(mazementManager != null ? mazementManager.curPosY.ToString() : "null")}");
    }
}