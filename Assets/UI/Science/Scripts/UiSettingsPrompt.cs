using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings dialog with reduce-motion, sound, and progress-reset actions. The switches and the
/// progress reset are saved in PlayerPrefs, so they survive scene changes and restarts.
/// Toggle labels are text, never colour alone.
/// </summary>
public sealed class UiSettingsPrompt : MonoBehaviour
{
    [Header("Switches")]
    [SerializeField] private Button reduceMotionButton;
    [SerializeField] private TMP_Text reduceMotionLabel;
    [SerializeField] private Button soundButton;
    [SerializeField] private TMP_Text soundLabel;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private Slider effectsVolume;
    [SerializeField] private TMP_Text musicValue;
    [SerializeField] private TMP_Text effectsValue;

    [Header("Open and close")]
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;

    [Header("Local progress reset")]
    [SerializeField] private Button resetProgressButton;
    [SerializeField] private TMP_Text resetProgressLabel;
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private TMP_Text resetStatus;
    private bool confirmingReset;

    [SerializeField] private Color onColor = new Color32(22, 101, 52, 255);
    [SerializeField] private Color offColor = new Color32(70, 85, 107, 255);

    private void Awake()
    {
        if (openButton != null) openButton.onClick.AddListener(Open);
        if (reduceMotionButton != null) reduceMotionButton.onClick.AddListener(ToggleReduceMotion);
        if (soundButton != null) soundButton.onClick.AddListener(ToggleSound);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (resetProgressButton != null) resetProgressButton.onClick.AddListener(ResetProgress);
        if (confirmResetButton != null)
        {
            confirmResetButton.onClick.AddListener(ConfirmReset);
        }
        if (musicVolume != null)
        {
            musicVolume.onValueChanged.AddListener(SetMusicVolume);
        }
        if (effectsVolume != null)
        {
            effectsVolume.onValueChanged.AddListener(SetEffectsVolume);
        }
    }

    private void OnEnable()
    {
        Refresh();
    }

    public void Open()
    {
        if (promptRoot == null) return;
        confirmingReset = false;
        SetResetStatus("");
        Refresh();
        promptRoot.SetActive(true);
    }

    public void Close()
    {
        if (promptRoot == null) return;
        confirmingReset = false;
        promptRoot.SetActive(false);
        PlayerPrefs.Save();
    }

    public void ToggleReduceMotion()
    {
        UiMotion.Reduced = !UiMotion.Reduced;
        Refresh();
    }

    public void ToggleSound()
    {
        UiSound.Enabled = !UiSound.Enabled;
        Refresh();
    }

    public void ResetProgress()
    {
        confirmingReset = !confirmingReset;
        SetResetStatus(confirmingReset ? "Padam semua kemajuan dan skor terbaik?" : "");
        RefreshResetLabel();
    }

    private void ConfirmReset()
    {
        if (!confirmingReset)
        {
            return;
        }
        UiProgress.ResetAll();
        confirmingReset = false;
        SetResetStatus("Kemajuan telah diset semula.");
        RefreshResetLabel();
        if (UnityEngine.EventSystems.EventSystem.current != null && resetProgressButton != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(resetProgressButton.gameObject);
        }
    }

    private void SetMusicVolume(float value)
    {
        UiSound.SetMusicVolume(value);
        UpdateVolumeLabel(musicValue, value);
    }

    private void SetEffectsVolume(float value)
    {
        UiSound.SetEffectsVolume(value);
        UpdateVolumeLabel(effectsValue, value);
    }

    private static void UpdateVolumeLabel(TMP_Text label, float value)
    {
        if (label != null)
        {
            label.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
    }

    private void SetResetStatus(string text)
    {
        if (resetStatus != null)
        {
            resetStatus.text = text;
        }
    }

    private void Refresh()
    {
        SetSwitch(reduceMotionLabel, UiMotion.Reduced);
        SetSwitch(soundLabel, UiSound.Enabled);
        if (musicVolume != null)
        {
            musicVolume.SetValueWithoutNotify(UiSound.MusicVolume);
        }
        if (effectsVolume != null)
        {
            effectsVolume.SetValueWithoutNotify(UiSound.EffectsVolume);
        }
        UpdateVolumeLabel(musicValue, UiSound.MusicVolume);
        UpdateVolumeLabel(effectsValue, UiSound.EffectsVolume);
        RefreshResetLabel();
    }

    private void RefreshResetLabel()
    {
        if (resetProgressLabel == null) return;
        resetProgressLabel.text = confirmingReset ? "Batal" : "Set semula kemajuan";
        if (resetProgressButton != null && resetProgressButton.image != null)
        {
            resetProgressButton.image.color = confirmingReset
                ? new Color32(36, 63, 212, 255)
                : new Color32(185, 28, 28, 255);
        }
        if (confirmResetButton != null)
        {
            confirmResetButton.gameObject.SetActive(confirmingReset);
        }
    }

    private void SetSwitch(TMP_Text label, bool on)
    {
        if (label == null) return;
        label.text = on ? "Hidup" : "Mati";
        label.color = on ? onColor : offColor;
    }
}
