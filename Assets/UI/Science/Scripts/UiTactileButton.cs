using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class UiTactileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private UiThemeConfig theme;
    [SerializeField] private Shadow bevel;

    private Button button;
    private Vector2 restDepth;
    private Coroutine settling;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (bevel != null)
        {
            restDepth = bevel.effectDistance;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && button.IsInteractable() && !UiMotion.Reduced)
        {
            MoveBevel(Vector2.zero);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            MoveBevel(restDepth);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MoveBevel(restDepth);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        settling = null;
        if (bevel != null)
        {
            bevel.effectDistance = restDepth;
        }
    }

    private void MoveBevel(Vector2 depth)
    {
        if (bevel == null)
        {
            return;
        }
        if (settling != null)
        {
            StopCoroutine(settling);
            settling = null;
        }
        if (bevel.effectDistance == depth)
        {
            return;
        }
        if (theme == null || UiMotion.Reduced)
        {
            bevel.effectDistance = depth;
            settling = null;
            return;
        }
        settling = StartCoroutine(SettleBevel(depth));
    }

    private IEnumerator SettleBevel(Vector2 target)
    {
        Vector2 start = bevel.effectDistance;
        float duration = theme.PressDuration;
        for (float elapsed = 0f; elapsed < duration && !UiMotion.Reduced; elapsed += Time.unscaledDeltaTime)
        {
            float remaining = 1f - elapsed / duration;
            float ease = 1f - remaining * remaining * remaining;
            bevel.effectDistance = Vector2.Lerp(start, target, ease);
            yield return null;
        }
        bevel.effectDistance = UiMotion.Reduced ? restDepth : target;
        settling = null;
    }
}
