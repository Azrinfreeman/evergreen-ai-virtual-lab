using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pasport Sains on the Dashboard header: total quiz stars (out of 21), completed stages
/// (out of 19) and one medal per activity that lights up once every stage of it is complete.
/// Read-only; values come from UiProgress.
/// </summary>
public sealed class UiPassportSummary : MonoBehaviour
{
    [SerializeField] private UiThemeConfig theme;
    [SerializeField] private TMP_Text starsLabel;
    [SerializeField] private TMP_Text stagesLabel;
    [SerializeField] private Image[] medals;
    [SerializeField] private TMP_Text[] medalLabels;
    [SerializeField] private Color pendingMedal = new Color32(46, 58, 120, 255);
    [SerializeField] private Color pendingMedalText = new Color32(160, 172, 220, 255);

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
        int stars = 0;
        int stages = 0;
        int totalStages = 0;
        for (int activity = 1; activity <= UiProgress.Activities; activity++)
        {
            stars += UiProgress.GetActivityQuizStars(activity);
            int done = UiProgress.CountCompletedStages(activity);
            int count = UiProgress.GetActivityStages(activity).Length;
            stages += done;
            totalStages += count;

            int index = activity - 1;
            bool medal = done == count;
            if (medals != null && index < medals.Length && medals[index] != null)
            {
                medals[index].color = medal ? Gold : pendingMedal;
            }
            if (medalLabels != null && index < medalLabels.Length && medalLabels[index] != null)
            {
                medalLabels[index].color = medal ? Ink : pendingMedalText;
            }
        }

        if (starsLabel != null) starsLabel.text = stars + "/" + (UiProgress.Activities * 3);
        if (stagesLabel != null) stagesLabel.text = stages + "/" + totalStages + " tahap";
    }

    private Color Gold => theme != null ? theme.Gold : new Color32(251, 191, 36, 255);
    private Color Ink => theme != null ? theme.Ink : new Color32(15, 23, 66, 255);
}
