using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeScript : MonoBehaviour
{
    public float fadeOutSpeed = 0.5f;    // Скорость затемнения
    public float fadeInSpeed = 0.3f;     // Скорость осветления
    public Color fadeColor = Color.black;
    public bool destroyAfterFade = true; // Опция уничтожения после завершения

    private CanvasGroup fadePanel;
    private Image fadeImage;
    private Canvas fadeCanvas;
    private GameObject fadeOverlay;
    public bool isFading = false;
    public bool isFade = false;

    private void Start()
    {
        // Для обратной совместимости
        fadePanel = GetComponent<CanvasGroup>();
        if (fadePanel == null)
        {
            fadePanel = gameObject.AddComponent<CanvasGroup>();
        }

        fadeImage = GetComponent<Image>();
    }

    private void CreateFullscreenFadeOverlay()
    {
        // Создаем новый Canvas для затемнения
        GameObject canvasObj = new GameObject("FadeCanvas");
        fadeCanvas = canvasObj.AddComponent<Canvas>();
        fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fadeCanvas.sortingOrder = 9999; // Максимальный порядок отрисовки

        // Создаем панель затемнения
        fadeOverlay = new GameObject("FadeOverlay");
        fadeOverlay.transform.SetParent(canvasObj.transform);

        // Настраиваем RectTransform на весь экран
        RectTransform rectTransform = fadeOverlay.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;

        // Добавляем Image компонент
        Image overlayImage = fadeOverlay.AddComponent<Image>();
        overlayImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);

        // Добавляем CanvasGroup
        CanvasGroup overlayGroup = fadeOverlay.AddComponent<CanvasGroup>();
        overlayGroup.alpha = 0f;
        overlayGroup.blocksRaycasts = false;
        overlayGroup.interactable = false;
    }

    private void DestroyFadeOverlay()
    {
        if (fadeCanvas != null)
        {
            Destroy(fadeCanvas.gameObject);
        }
        fadeOverlay = null;
        fadeCanvas = null;
    }

    public void UnFade()
    {
        if (isFading) return;
        StartCoroutine(FadeIn());
    }

    public void Fade()
    {
        if (isFading) return;
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        isFading = true;

        // Создаем overlay если его нет
        if (fadeOverlay == null)
        {
            CreateFullscreenFadeOverlay();
        }

        CanvasGroup overlayGroup = fadeOverlay.GetComponent<CanvasGroup>();
        Image overlayImage = fadeOverlay.GetComponent<Image>();

        // Начинаем с текущего значения альфы
        float t = overlayGroup.alpha;

        while (t > 0f)
        {
            t -= Time.deltaTime * fadeInSpeed; // Используем скорость осветления
            t = Mathf.Clamp01(t);

            // Обновляем overlay
            overlayGroup.alpha = t;
            Color newColor = overlayImage.color;
            newColor.a = t;
            overlayImage.color = newColor;

            // Для обратной совместимости
            fadePanel.alpha = t;

            yield return null;
        }

        // Делаем панель полностью неинтерактивной после исчезновения
        overlayGroup.alpha = 0f;
        overlayGroup.blocksRaycasts = false;
        overlayGroup.interactable = false;

        fadePanel.blocksRaycasts = false;
        fadePanel.interactable = false;

        // Уничтожаем overlay если нужно
        if (destroyAfterFade)
        {
            DestroyFadeOverlay();
        }

        isFade = false;
        isFading = false;
    }

    private IEnumerator FadeOut()
    {
        isFading = true;

        // Создаем overlay если его нет
        if (fadeOverlay == null)
        {
            CreateFullscreenFadeOverlay();
        }

        CanvasGroup overlayGroup = fadeOverlay.GetComponent<CanvasGroup>();
        Image overlayImage = fadeOverlay.GetComponent<Image>();

        // Начинаем с текущего значения альфы
        float t = overlayGroup.alpha;

        // Делаем панель интерактивной перед появлением
        overlayGroup.blocksRaycasts = true;
        overlayGroup.interactable = true;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeOutSpeed; // Используем скорость затемнения
            t = Mathf.Clamp01(t);

            // Обновляем overlay
            overlayGroup.alpha = t;
            Color newColor = overlayImage.color;
            newColor.a = t;
            overlayImage.color = newColor;

            // Для обратной совместимости
            fadePanel.alpha = t;

            yield return null;
        }

        // Убеждаемся, что достигли полной непрозрачности
        overlayGroup.alpha = 1f;
        Color finalColor = overlayImage.color;
        finalColor.a = 1f;
        overlayImage.color = finalColor;
        fadePanel.alpha = 1f;

        isFading = false;
        isFade = true;

        UnFade();
    }

    // Дополнительные методы для удобства
    public void FadeTo(float targetAlpha, float duration)
    {
        if (isFading) return;
        StartCoroutine(FadeToCoroutine(targetAlpha, duration));
    }

    // Метод с автоматическим выбором скорости в зависимости от направления
    public void FadeToWithAutoSpeed(float targetAlpha)
    {
        if (isFading) return;

        if (fadeOverlay == null)
        {
            CreateFullscreenFadeOverlay();
        }

        CanvasGroup overlayGroup = fadeOverlay.GetComponent<CanvasGroup>();
        float currentAlpha = overlayGroup.alpha;

        // Автоматически выбираем скорость в зависимости от направления
        float speed = targetAlpha > currentAlpha ? fadeOutSpeed : fadeInSpeed;
        float duration = Mathf.Abs(targetAlpha - currentAlpha) / speed;

        StartCoroutine(FadeToCoroutine(targetAlpha, duration));
    }

    private IEnumerator FadeToCoroutine(float targetAlpha, float duration)
    {
        isFading = true;

        if (fadeOverlay == null)
        {
            CreateFullscreenFadeOverlay();
        }

        CanvasGroup overlayGroup = fadeOverlay.GetComponent<CanvasGroup>();
        Image overlayImage = fadeOverlay.GetComponent<Image>();

        float startAlpha = overlayGroup.alpha;
        float elapsedTime = 0f;

        // Обновляем интерактивность
        bool shouldBlock = targetAlpha > 0.1f;
        overlayGroup.blocksRaycasts = shouldBlock;
        overlayGroup.interactable = shouldBlock;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            // Обновляем overlay
            overlayGroup.alpha = currentAlpha;
            Color newColor = overlayImage.color;
            newColor.a = currentAlpha;
            overlayImage.color = newColor;

            // Для обратной совместимости
            fadePanel.alpha = currentAlpha;

            yield return null;
        }

        // Финальные значения
        overlayGroup.alpha = targetAlpha;
        Color finalColor = overlayImage.color;
        finalColor.a = targetAlpha;
        overlayImage.color = finalColor;
        fadePanel.alpha = targetAlpha;

        // Обновляем интерактивность
        shouldBlock = targetAlpha > 0.1f;
        overlayGroup.blocksRaycasts = shouldBlock;
        overlayGroup.interactable = shouldBlock;
        fadePanel.blocksRaycasts = shouldBlock;
        fadePanel.interactable = shouldBlock;

        // Уничтожаем если полностью прозрачно и нужно уничтожать
        if (targetAlpha <= 0f && destroyAfterFade)
        {
            DestroyFadeOverlay();
        }

        isFading = false;
    }

    // Метод для принудительного скрытия и уничтожения затемнения
    public void ForceHideAndDestroyFade()
    {
        if (fadeOverlay != null)
        {
            CanvasGroup overlayGroup = fadeOverlay.GetComponent<CanvasGroup>();
            Image overlayImage = fadeOverlay.GetComponent<Image>();

            overlayGroup.alpha = 0f;
            Color newColor = overlayImage.color;
            newColor.a = 0f;
            overlayImage.color = newColor;
            overlayGroup.blocksRaycasts = false;
            overlayGroup.interactable = false;
        }

        fadePanel.alpha = 0f;
        fadePanel.blocksRaycasts = false;
        fadePanel.interactable = false;

        DestroyFadeOverlay();
    }

    // Метод для очистки при уничтожении объекта
    private void OnDestroy()
    {
        DestroyFadeOverlay();
    }
}