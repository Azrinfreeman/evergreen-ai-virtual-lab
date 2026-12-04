using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreController : MonoBehaviour
{
    public static ScoreController instance;

    public int score;

    public TextMeshProUGUI textScore;

    [Header("Feedback (optional)")]
    [SerializeField] private UiFeedbackMotion coinMotion;
    [SerializeField, Range(0.1f, 0.8f)] private float countDuration = 0.4f;
    [SerializeField] private TMP_Text pointsAwardedLabel;
    [SerializeField] private UiSparkleBurst pointSparkles;

    private Coroutine counting;
    private Coroutine pointsFeedback;
    private int previousScore;

    void Awake()
    {
        instance = this;
    }

    public void SetScore()
    {
        int increase = score - previousScore;
        previousScore = score;
        if (increase > 0 && pointSparkles != null)
        {
            pointSparkles.Play();
        }
        if (increase > 0 && pointsAwardedLabel != null)
        {
            if (pointsFeedback != null)
            {
                StopCoroutine(pointsFeedback);
            }
            pointsAwardedLabel.gameObject.SetActive(false);
            pointsAwardedLabel.text = $"+{increase} mata";
            pointsAwardedLabel.gameObject.SetActive(true);
            pointsFeedback = StartCoroutine(HidePointsFeedback());
        }

        if (counting != null) StopCoroutine(counting);
        if (UiMotion.Reduced || !isActiveAndEnabled)
        {
            textScore.text = score.ToString();
            return;
        }
        if (coinMotion != null) coinMotion.Pop();
        counting = StartCoroutine(CountUp());
    }

    private IEnumerator HidePointsFeedback()
    {
        yield return new WaitForSecondsRealtime(1.1f);
        pointsAwardedLabel.gameObject.SetActive(false);
        pointsFeedback = null;
    }

    private IEnumerator CountUp()
    {
        int.TryParse(textScore.text, out int from);
        for (float t = 0f; t < countDuration; t += Time.unscaledDeltaTime)
        {
            textScore.text = Mathf.RoundToInt(Mathf.Lerp(from, score, t / countDuration)).ToString();
            yield return null;
        }
        textScore.text = score.ToString();
        counting = null;
    }

    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
