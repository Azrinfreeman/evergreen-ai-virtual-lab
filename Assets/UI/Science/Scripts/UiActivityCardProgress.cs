using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Read-only progress on a Dashboard activity card: one chip per stage (Belajar, Eksperimen,
/// Uji diri) that fills in when the stage is complete, and three stars from the best quiz score.
/// Chips and stars are assigned in the scene; the chip order matches UiProgress.GetActivityStages.
/// </summary>
public sealed class UiActivityCardProgress : MonoBehaviour
{
    [SerializeField, Range(1, 7)] private int activity = 1;
    [SerializeField] private UiThemeConfig theme;
    [SerializeField] private Image[] stageChips;
    [SerializeField] private TMP_Text[] stageLabels;
    [SerializeField] private GameObject[] stageChecks;
    [SerializeField] private Image[] stars;
    [SerializeField] private TMP_Text summaryLabel;
    [SerializeField] private Color pendingStar = new Color32(77, 87, 133, 255);

    private void OnEnable()
    {
        UiProgress.ProgressReset += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        UiProgress.ProgressReset -= Refresh;
    }

    public void Refresh()
    {
        string[] stages = UiProgress.GetActivityStages(activity);
        for (int i = 0; i < stageChips.Length && i < stages.Length; i++)
        {
            bool done = UiProgress.IsComplete("a" + activity + "." + stages[i]);
            Color stageColor = StageColor(stages[i]);
            if (stageChips[i] != null)
            {
                stageChips[i].color = done ? stageColor : Color.Lerp(stageColor, Color.white, 0.86f);
            }
            if (i < stageLabels.Length && stageLabels[i] != null)
            {
                stageLabels[i].color = done ? Color.white : stageColor;
            }
            if (i < stageChecks.Length && stageChecks[i] != null)
            {
                stageChecks[i].SetActive(done);
            }
        }

        int earned = UiProgress.GetActivityQuizStars(activity);
        Color gold = theme != null ? theme.Gold : new Color32(251, 191, 36, 255);
        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null) stars[i].color = i < earned ? gold : pendingStar;
        }

        if (summaryLabel != null)
        {
            summaryLabel.text = UiProgress.CountCompletedStages(activity) + "/" + stages.Length + " selesai";
        }
    }

    private Color StageColor(string stage)
    {
        if (theme == null) return new Color32(36, 63, 212, 255);
        switch (stage)
        {
            case "belajar": return theme.Theory;
            case "eksperimen": return theme.Experiment;
            default: return theme.Choice;
        }
    }
}
