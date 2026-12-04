using UnityEngine;

[CreateAssetMenu(menuName = "Evergreen/UI Theme and Feel")]
public sealed class UiThemeConfig : ScriptableObject
{
    [Header("Surfaces and text")]
    [SerializeField] private Color frame = new Color32(10, 14, 66, 255);
    [SerializeField] private Color paper = new Color32(248, 250, 255, 255);
    [SerializeField] private Color ink = new Color32(15, 23, 66, 255);

    [Header("Actions and feedback")]
    [SerializeField] private Color primary = new Color32(224, 24, 94, 255);
    [SerializeField] private Color primaryHover = new Color32(230, 24, 94, 255);
    [SerializeField] private Color primaryPressed = new Color32(184, 17, 75, 255);
    [SerializeField] private Color choice = new Color32(36, 63, 212, 255);
    [SerializeField] private Color choiceHover = new Color32(52, 82, 240, 255);
    [SerializeField] private Color choicePressed = new Color32(26, 47, 166, 255);
    [SerializeField] private Color gold = new Color32(251, 191, 36, 255);
    [SerializeField] private Color correct = new Color32(21, 128, 61, 255);
    [SerializeField] private Color wrong = new Color32(185, 28, 28, 255);
    [SerializeField] private Color muted = new Color32(67, 80, 122, 255);
    [SerializeField] private Color focusOnDark = new Color32(226, 255, 50, 255);

    [Header("Activity wayfinding")]
    [SerializeField] private Color theory = new Color32(109, 40, 217, 255);
    [SerializeField] private Color experiment = new Color32(14, 116, 144, 255);

    [Header("Motion")]
    [SerializeField, Range(0.05f, 0.3f)] private float pressDuration = 0.12f;
    [SerializeField, Range(0.05f, 0.3f)] private float starInterval = 0.12f;

    public Color Frame => frame;
    public Color Paper => paper;
    public Color Ink => ink;
    public Color Primary => primary;
    public Color PrimaryHover => primaryHover;
    public Color PrimaryPressed => primaryPressed;
    public Color Choice => choice;
    public Color ChoiceHover => choiceHover;
    public Color ChoicePressed => choicePressed;
    public Color Gold => gold;
    public Color Correct => correct;
    public Color Wrong => wrong;
    public Color Muted => muted;
    public Color FocusOnDark => focusOnDark;
    public Color Theory => theory;
    public Color Experiment => experiment;
    public float PressDuration => pressDuration;
    public float StarInterval => starInterval;
}
