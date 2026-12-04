using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class loadScore : MonoBehaviour
{
    [Tooltip("Optional line that receives a short message based on the real result.")]
    [SerializeField] private TextMeshProUGUI messageLabel;
    [SerializeField] private string quizStageId;
    [SerializeField] private UiThemeConfig quizTheme;
    [SerializeField] private GameObject[] earnedStars;
    [SerializeField] private TMP_Text starCountLabel;

    // Start is called before the first frame update
    void Start()
    {
        // 10 points per question (see QuestionController.addingmark)
        int questionCount = QuestionList.instance.questionlist.Count;
        int maxScore = questionCount * 10;
        int score = ScoreController.instance.score;
        int correct = score / 10;
        GetComponent<TextMeshProUGUI>().text =
            correct + " daripada " + questionCount + " betul (" + score + " / " + maxScore + " mata)";

        if (quizTheme != null)
        {
            UiProgress.RecordQuizResult(quizStageId, score, maxScore);
            int starCount = UiProgress.GetQuizStars(score, maxScore);
            if (starCountLabel != null)
            {
                starCountLabel.text = $"{starCount} daripada 3 bintang";
            }
            if (earnedStars != null)
            {
                StartCoroutine(RevealStars(starCount));
            }
        }

        if (messageLabel == null) return;
        string message;
        if (correct >= questionCount) message = "Hebat, semua betul!";
        else if (correct * 2 >= questionCount) message = "Bagus! Semak soalan yang salah dan cuba lagi.";
        else message = "Baca semula teori, kemudian cuba lagi.";
        messageLabel.text = message;
    }

    private IEnumerator RevealStars(int count)
    {
        for (int i = 0; i < Mathf.Min(count, earnedStars.Length); i++)
        {
            if (earnedStars[i] != null)
            {
                earnedStars[i].SetActive(true);
            }
            if (!UiMotion.Reduced && i + 1 < count)
            {
                yield return new WaitForSecondsRealtime(quizTheme.StarInterval);
            }
        }
    }

    // Update is called once per frame
    void Update() { }
}
