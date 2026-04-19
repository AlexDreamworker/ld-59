using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ResultDisplay : MonoBehaviour
{
    [Header("Images (до 4 штук)")]
    public Image[] resultImages;

    [Header("Спрайты")]
    public Sprite acceptSprite;
    public Sprite declineSprite;

    [Header("Цвета")]
    public Color acceptColor = Color.green;
    public Color declineColor = Color.red;

    [Header("Настройки анимации")]
    public float delayBetween = 0.3f;
    public float finalDelay = 1f;

    private void Start()
    {
        // Изначально все изображения выключены
        foreach (var img in resultImages)
            if (img != null) img.gameObject.SetActive(false);
    }

    public void Show(bool[] results)
    {
        // Останавливаем все текущие анимации (если есть)
        DOTween.Kill(this);
        StopAllCoroutines();

        // Выключаем все
        foreach (var img in resultImages)
            if (img != null) img.gameObject.SetActive(false);

        // Запускаем показ
        StartCoroutine(ShowCoroutine(results));
    }

    private IEnumerator ShowCoroutine(bool[] results)
    {
        int count = Mathf.Min(results.Length, resultImages.Length);
        for (int i = 0; i < count; i++)
        {
            var img = resultImages[i];
            if (img == null) continue;

            // Настраиваем внешний вид
            img.sprite = results[i] ? acceptSprite : declineSprite;
            img.color = results[i] ? acceptColor : declineColor;

            // Включаем
            img.gameObject.SetActive(true);
            
            // Небольшая анимация появления (опционально)
            img.transform.localScale = Vector3.zero;
            img.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);

            // Ждём перед следующим
            yield return new WaitForSeconds(delayBetween);
        }

        // После показа всех ждём finalDelay и завершаем
        yield return new WaitForSeconds(finalDelay);
        OnDisplayComplete();
    }

    private void OnDisplayComplete()
    {
       GameController.I.SwitchSceneToHands();
    }
}