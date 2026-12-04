using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class UiSceneTransition : MonoBehaviour
{
    private const float FadeDuration = 0.09f;
    private static UiSceneTransition active;

    public static void Load(string sceneName, bool synchronous = false)
    {
        if (active != null)
        {
            return;
        }
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"UiSceneTransition: scene '{sceneName}' is not in Build Settings.");
            return;
        }

        // A dedicated canvas keeps the fade above every scene, including direct entry and LoginPage.
        var overlay = new GameObject("SceneTransition", typeof(RectTransform), typeof(Canvas),
            typeof(GraphicRaycaster), typeof(CanvasGroup), typeof(Image), typeof(UiSceneTransition));
        DontDestroyOnLoad(overlay);
        active = overlay.GetComponent<UiSceneTransition>();
        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        overlay.GetComponent<Image>().color = new Color32(10, 14, 66, 255);
        active.StartCoroutine(active.Navigate(sceneName, synchronous));
    }

    private IEnumerator Navigate(string sceneName, bool synchronous)
    {
        var curtain = GetComponent<CanvasGroup>();
        curtain.alpha = 0;
        if (!UiMotion.Reduced)
        {
            yield return Fade(curtain, 0, 1);
        }

        if (synchronous && UiMotion.Reduced)
        {
            SceneManager.LoadScene(sceneName);
            yield return null;
        }
        else
        {
            yield return SceneManager.LoadSceneAsync(sceneName);
        }

        if (!UiMotion.Reduced)
        {
            yield return Fade(curtain, 1, 0);
        }
        curtain.blocksRaycasts = false;
        Destroy(gameObject);
    }

    private static IEnumerator Fade(CanvasGroup curtain, float start, float end)
    {
        for (float elapsed = 0; elapsed < FadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            curtain.alpha = Mathf.Lerp(start, end, elapsed / FadeDuration);
            yield return null;
        }
        curtain.alpha = end;
    }
}
