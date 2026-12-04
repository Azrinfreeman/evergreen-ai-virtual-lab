using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class UiSparkleBurst : MonoBehaviour
{
    [SerializeField] private Image[] stars;
    [SerializeField, Range(0.1f, 0.5f)] private float duration = 0.26f;

    private Coroutine burst;

    public void Play()
    {
        if (UiMotion.Reduced || !isActiveAndEnabled || stars == null || stars.Length == 0)
        {
            return;
        }
        if (burst != null)
        {
            StopCoroutine(burst);
        }
        burst = StartCoroutine(Animate());
    }

    private void OnDisable()
    {
        if (burst != null)
        {
            StopCoroutine(burst);
            ResetStars();
        }
    }

    private IEnumerator Animate()
    {
        for (float elapsed = 0f; elapsed < duration && !UiMotion.Reduced; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / duration;
            float remaining = 1f - progress;
            float distance = 1f - remaining * remaining;
            for (int i = 0; i < stars.Length; i++)
            {
                Image star = stars[i];
                star.gameObject.SetActive(true);
                float angle = (i + 0.25f) * Mathf.PI * 2f / stars.Length;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                star.rectTransform.anchoredPosition = direction * (14f + 46f * distance);
                star.rectTransform.localScale = Vector3.one * (0.65f + 0.35f * remaining);
                star.canvasRenderer.SetAlpha(remaining);
            }
            yield return null;
        }
        ResetStars();
    }

    private void ResetStars()
    {
        foreach (Image star in stars)
        {
            star.gameObject.SetActive(false);
        }
        burst = null;
    }
}
