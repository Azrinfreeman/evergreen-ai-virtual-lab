using UnityEngine;

/// <summary>
/// Local completion progress for the Dashboard activity hubs, saved in PlayerPrefs.
/// Each stage has an explicit id of the form "a{activity}.{stage}", for example "a6.eksperimen".
/// Stages: belajar (lesson), eksperimen, ujidiri. Markers and badges carry the id in the Inspector,
/// so it does not depend on which scene is active or on object names.
/// </summary>
public static class UiProgress
{
    public static event System.Action ProgressReset;
    private const string KeyPrefix = "ui.progress.";
    private const string BestScoreSuffix = ".bestScore";
    private const int ActivityCount = 7;
    private static readonly string[] Stages = { "belajar", "eksperimen", "ujidiri" };

    public static bool IsComplete(string id)
    {
        return !string.IsNullOrEmpty(id) && PlayerPrefs.GetInt(KeyPrefix + id, 0) == 1;
    }

    public static void SetComplete(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        PlayerPrefs.SetInt(KeyPrefix + id, 1);
        PlayerPrefs.Save();
    }

    public static int GetQuizStars(int score, int maximum)
    {
        if (maximum <= 0 || score <= 0)
        {
            return 0;
        }
        if (score >= maximum)
        {
            return 3;
        }
        if (score * 5L >= maximum * 3L)
        {
            return 2;
        }
        return score * 5L >= maximum ? 1 : 0;
    }

    public static int GetBestQuizScore(string quizStageId)
    {
        return PlayerPrefs.GetInt(KeyPrefix + quizStageId + BestScoreSuffix, 0);
    }

    public static void RecordQuizResult(string quizStageId, int score, int maximum)
    {
        if (string.IsNullOrEmpty(quizStageId) || maximum <= 0)
        {
            return;
        }

        int boundedScore = Mathf.Clamp(score, 0, maximum);
        if (boundedScore > GetBestQuizScore(quizStageId))
        {
            PlayerPrefs.SetInt(KeyPrefix + quizStageId + BestScoreSuffix, boundedScore);
            PlayerPrefs.Save();
        }
    }

    public const int Activities = ActivityCount;

    /// <summary>Stages that exist for an activity: 1–2 have no experiment (19 stages in total).</summary>
    public static string[] GetActivityStages(int activity)
    {
        return activity <= 2
            ? new[] { "belajar", "ujidiri" }
            : new[] { "belajar", "eksperimen", "ujidiri" };
    }

    /// <summary>Maximum quiz score per activity: 10 points per question (Uji Diri 7 has six questions).</summary>
    public static int GetQuizMaximum(int activity)
    {
        return activity == 7 ? 60 : 50;
    }

    public static int GetActivityQuizStars(int activity)
    {
        return GetQuizStars(GetBestQuizScore("a" + activity + ".ujidiri"), GetQuizMaximum(activity));
    }

    public static int CountCompletedStages(int activity)
    {
        int count = 0;
        foreach (string stage in GetActivityStages(activity))
        {
            if (IsComplete("a" + activity + "." + stage)) count++;
        }
        return count;
    }

    /// <summary>Clears every stage of every activity. Called by "Set semula kemajuan".</summary>
    public static void ResetAll()
    {
        for (int activity = 1; activity <= ActivityCount; activity++)
        {
            foreach (string stage in Stages)
            {
                PlayerPrefs.DeleteKey(KeyPrefix + "a" + activity + "." + stage);
            }
            PlayerPrefs.DeleteKey(KeyPrefix + "a" + activity + ".ujidiri" + BestScoreSuffix);
        }

        // Keys written by the first version (scene name + stage number) are removed too.
        string[] legacyScenes =
        {
            "Dashboard", "akt3", "akt4", "akt5", "akt6", "akt7",
            "Uji Diri 1", "Uji Diri 2", "Uji Diri 3", "Uji Diri 4", "Uji Diri 5", "Uji Diri 6", "Uji Diri 7"
        };
        foreach (string scene in legacyScenes)
            for (int stage = 0; stage <= 2; stage++)
                PlayerPrefs.DeleteKey(KeyPrefix + scene + ".stage" + stage);

        PlayerPrefs.Save();
        ProgressReset?.Invoke();
    }
}
