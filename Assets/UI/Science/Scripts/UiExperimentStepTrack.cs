using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Step track in an experiment header: one dot per procedure step. It reads
/// "Langkah N daripada M" from the active page's own title, so it follows the real
/// procedure without extra data. Steps before N are done, N is current, later ones pending.
/// Read-only; page switching stays with NextExperimentController.
/// </summary>
public sealed class UiExperimentStepTrack : MonoBehaviour
{
    private static readonly Regex StepPattern = new Regex(@"Langkah\s+(\d+)\s+daripada\s+(\d+)", RegexOptions.IgnoreCase);

    [SerializeField] private Transform pages;
    [Tooltip("Children of Pages that are not procedure pages (backgrounds, header, shared overlays).")]
    [SerializeField] private Transform[] ignore;
    [SerializeField] private UiThemeConfig theme;
    [SerializeField] private Image[] dots;
    [SerializeField] private TMP_Text[] digits;
    [Tooltip("Shown only on pages that have a step title, e.g. the instruction card (hidden on result pages).")]
    [SerializeField] private GameObject[] showOnlyOnSteps;
    [SerializeField] private Color pendingDot = new Color32(46, 58, 120, 255);
    [SerializeField] private Color pendingDigit = new Color32(160, 172, 220, 255);

    private Transform shownPage;

    private void OnEnable()
    {
        shownPage = null;
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        Transform page = ActivePage();
        if (page == shownPage) return;
        shownPage = page;

        int current = 0;
        int total = 0;
        if (page != null) ParseStep(page, out current, out total);
        if (showOnlyOnSteps != null)
        {
            foreach (GameObject item in showOnlyOnSteps)
            {
                if (item != null) item.SetActive(total > 0);
            }
        }

        for (int i = 0; i < dots.Length; i++)
        {
            int step = i + 1;
            bool visible = total > 0 && step <= total;
            if (dots[i] != null) dots[i].gameObject.SetActive(visible);
            if (!visible) continue;

            Color fill = step < current ? Correct : step == current ? Gold : pendingDot;
            Color label = step < current ? Color.white : step == current ? Ink : pendingDigit;
            if (dots[i] != null) dots[i].color = fill;
            if (i < digits.Length && digits[i] != null) digits[i].color = label;
        }
    }

    private Transform ActivePage()
    {
        if (pages == null) return null;
        foreach (Transform child in pages)
        {
            if (child.gameObject.activeInHierarchy && System.Array.IndexOf(ignore ?? new Transform[0], child) < 0) return child;
        }
        return null;
    }

    private static void ParseStep(Transform page, out int current, out int total)
    {
        current = 0;
        total = 0;
        foreach (Transform child in page)
        {
            TMP_Text label = child.GetComponent<TMP_Text>();
            if (label == null || !child.gameObject.activeSelf) continue;
            Match match = StepPattern.Match(label.text);
            if (!match.Success) continue;
            current = int.Parse(match.Groups[1].Value);
            total = int.Parse(match.Groups[2].Value);
            return;
        }
    }

    private Color Gold => theme != null ? theme.Gold : new Color32(251, 191, 36, 255);
    private Color Ink => theme != null ? theme.Ink : new Color32(15, 23, 66, 255);
    private Color Correct => theme != null ? theme.Correct : new Color32(21, 128, 61, 255);
}
