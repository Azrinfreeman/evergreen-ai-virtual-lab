using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Experiment guidance that sits on top of the existing step logic and never decides a step:
/// - while an item is dragged, the slots that accept it glow (accepted names mirror ItemSlot's rules; "*" matches any);
/// - when an item glides back after an invalid drop, a short message appears;
/// - "Petunjuk" (or idle time, once per page) pulses what the learner can use next.
/// Any click, drag or key cancels a running hint.
/// </summary>
public sealed class UiExperimentGuide : MonoBehaviour
{
    [System.Serializable]
    public struct SlotRule
    {
        public string slotType;
        public string itemName;
    }

    [SerializeField] private Transform pages;
    [Tooltip("Children of Pages that are not procedure pages (backgrounds, header, shared overlays).")]
    [SerializeField] private Transform[] ignore;
    [SerializeField] private UiThemeConfig theme;
    [SerializeField] private Button hintButton;
    [SerializeField] private GameObject messageRoot;
    [SerializeField] private TMP_Text messageLabel;
    [SerializeField, Min(0f)] private float idleSeconds = 15f;
    [SerializeField, Min(0.5f)] private float messageSeconds = 3.5f;
    [SerializeField] private string hintMessage = "Petunjuk: cuba bahagian yang bercahaya.";
    [SerializeField] private string invalidDropMessage = "Belum tepat. Letakkan pada tempat yang bercahaya.";
    [SerializeField] private SlotRule[] slotRules =
    {
        new SlotRule { slotType = "anod", itemName = "anodElektrod" },
        new SlotRule { slotType = "anod2", itemName = "anodElektrod2" },
        new SlotRule { slotType = "katod", itemName = "katodElektrod" },
        new SlotRule { slotType = "katod2", itemName = "katodElektrod2" },
    };
    [Header("Trigger targets (pages whose drops are physics triggers, not ItemSlots)")]
    [SerializeField] private TriggerCue[] triggerCues = new TriggerCue[0];

    /// <summary>
    /// One receiving trigger area per rule. The outline is an input-transparent ring the
    /// Inspector assigns; the script keeps it aligned to the target while it is shown, so its
    /// bounds stay independent of the apparatus and physics objects. itemName null or "*"
    /// matches every draggable on the page.
    /// </summary>
    [System.Serializable]
    public struct TriggerCue
    {
        [Tooltip("Name of the page root this cue belongs to, e.g. \"3 (1)\". \"*\" matches every page; empty matches none.")]
        public string pageName;
        [Tooltip("Name of the dragged item that reveals the cue while dragging. Leave empty or \"*\" for any draggable.")]
        public string itemName;
        [Tooltip("Receiving trigger area the outline is drawn around.")]
        public RectTransform target;
        [Tooltip("Input-transparent outline ring shown around the target while the cue is active.")]
        public Image outline;
        [Tooltip("Extra space between the outline and the target's rect, in canvas units.")]
        public float outlinePadding;
        [Tooltip("Malay action label shown with the outline.")]
        public string label;
    }

    private readonly List<Graphic> glowing = new List<Graphic>();
    private readonly Dictionary<Graphic, Color> glowRestore = new Dictionary<Graphic, Color>();
    private readonly Dictionary<Transform, Vector3> scaleRestore = new Dictionary<Transform, Vector3>();
    private Coroutine hintRoutine;
    private Coroutine messageRoutine;
    private readonly List<TriggerCue> activeCues = new List<TriggerCue>();
    private Transform idlePage;
    private float lastInputTime;
    private bool idleHintShown;
    private bool dragging;

    private void OnEnable()
    {
        DragController.BeganDrag += OnBeganDrag;
        DragController.EndedDrag += OnEndedDrag;
        DragController.ReturnedToOrigin += OnReturnedToOrigin;
        if (hintButton != null) hintButton.onClick.AddListener(ShowHint);
        if (messageRoot != null) messageRoot.SetActive(false);
        lastInputTime = Time.unscaledTime;
    }

    private void OnDisable()
    {
        DragController.BeganDrag -= OnBeganDrag;
        DragController.EndedDrag -= OnEndedDrag;
        DragController.ReturnedToOrigin -= OnReturnedToOrigin;
        if (hintButton != null) hintButton.onClick.RemoveListener(ShowHint);
        StopHint();
        ClearGlow();
        DeactivateCue();
        HideMessage();
    }

    private void Update()
    {
        Transform page = ActivePage();
        if (page != idlePage)
        {
            idlePage = page;
            idleHintShown = false;
            lastInputTime = Time.unscaledTime;
        }

        if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            lastInputTime = Time.unscaledTime;
            if (hintRoutine != null && !IsHintButtonClick()) StopHint();
            // A cue shown by Petunjuk or idle time ends on the next input; a drag cue stays
            // until the drag ends.
            if (activeCues.Count > 0 && !dragging && !IsHintButtonClick()) DeactivateCue();
        }

        if (!idleHintShown && !dragging && idleSeconds > 0f && page != null && Time.unscaledTime - lastInputTime >= idleSeconds)
        {
            idleHintShown = true;
            ShowHint();
        }
    }

    public void ShowHint()
    {
        StopHint();
        Transform page = ActivePage();
        List<TriggerCue> cues = CuesFor(page, null);
        if (cues.Count > 0) ActivateCues(cues, false);
        List<Transform> targets = HintTargets(page);
        if (targets.Count == 0) return;
        hintRoutine = StartCoroutine(PulseTargets(targets));
        if (cues.Count == 0) ShowMessage(hintMessage);
    }

    private void OnBeganDrag(DragController item)
    {
        dragging = true;
        lastInputTime = Time.unscaledTime;
        StopHint();
        ClearGlow();
        HideMessage();
        DeactivateCue();
        Transform page = ActivePage();
        List<TriggerCue> cues = page != null && item.transform.IsChildOf(page) ? CuesFor(page, item.name) : new List<TriggerCue>();
        if (cues.Count > 0)
        {
            // The outlines are the feedback on trigger pages; they stay until the drag ends.
            ActivateCues(cues, true);
            return;
        }
        foreach (ItemSlot slot in OpenSlots(ActivePage()))
        {
            if (Accepts(slot, item.name)) Glow(slot.GetComponent<Graphic>());
        }
    }

    private void OnEndedDrag(DragController item)
    {
        dragging = false;
        lastInputTime = Time.unscaledTime;
        ClearGlow();
        DeactivateCue();
        HideMessage();
    }

    private void OnReturnedToOrigin(DragController item)
    {
        if (!isActiveAndEnabled || !item.transform.IsChildOf(pages)) return;
        ShowMessage(invalidDropMessage);
    }

    private bool Accepts(ItemSlot slot, string itemName)
    {
        foreach (SlotRule rule in slotRules)
        {
            bool slotMatches = rule.slotType == "*" || rule.slotType == slot.jenisAnodKatod;
            bool itemMatches = rule.itemName == "*" || rule.itemName == itemName;
            if (slotMatches && itemMatches) return true;
        }
        return false;
    }

    private List<Transform> HintTargets(Transform page)
    {
        var targets = new List<Transform>();
        if (page == null) return targets;

        // Draggable items that an open slot on this page is waiting for.
        List<ItemSlot> open = OpenSlots(page);
        foreach (DragController item in page.GetComponentsInChildren<DragController>(false))
        {
            if (!item.enabled) continue;
            foreach (ItemSlot slot in open)
            {
                if (!Accepts(slot, item.name)) continue;
                targets.Add(item.transform);
                targets.Add(slot.transform);
                break;
            }
        }

        // Visible bench buttons, then the page's own forward button.
        foreach (Button button in page.GetComponentsInChildren<Button>(false))
        {
            if (!button.interactable || button.transform.parent == page) continue;
            if (button.GetComponent<NextExperimentController>() != null) continue;
            Graphic graphic = button.targetGraphic;
            if (graphic == null || !graphic.enabled || graphic.color.a < 0.1f) continue;
            targets.Add(button.transform);
        }
        if (targets.Count == 0)
        {
            foreach (Transform child in page)
            {
                if (child.gameObject.activeInHierarchy && child.GetComponent<NextExperimentController>() != null) targets.Add(child);
            }
        }
        return targets;
    }

    private static List<ItemSlot> OpenSlots(Transform page)
    {
        var open = new List<ItemSlot>();
        if (page == null) return open;
        foreach (ItemSlot slot in page.GetComponentsInChildren<ItemSlot>(false))
        {
            Transform tick = slot.transform.childCount > 0 ? slot.transform.GetChild(0) : null;
            if (tick == null || !tick.gameObject.activeSelf) open.Add(slot);
        }
        return open;
    }

    private IEnumerator PulseTargets(List<Transform> targets)
    {
        foreach (Transform target in targets)
        {
            if (!scaleRestore.ContainsKey(target)) scaleRestore.Add(target, target.localScale);
            Glow(target.GetComponent<Graphic>());
        }

        const float cycle = 0.6f;
        const int cycles = 3;
        for (float t = 0f; t < cycle * cycles; t += Time.unscaledDeltaTime)
        {
            if (!UiMotion.Reduced)
            {
                float s = 1f + 0.08f * Mathf.Sin(t / cycle * Mathf.PI * 2f) * Mathf.Sin(t / cycle * Mathf.PI * 2f);
                foreach (KeyValuePair<Transform, Vector3> entry in scaleRestore)
                {
                    if (entry.Key != null) entry.Key.localScale = entry.Value * s;
                }
            }
            yield return null;
        }
        if (UiMotion.Reduced) yield return new WaitForSecondsRealtime(1f);
        hintRoutine = null;
        RestoreScale();
        ClearGlow();
    }

    private void StopHint()
    {
        if (hintRoutine != null)
        {
            StopCoroutine(hintRoutine);
            hintRoutine = null;
        }
        RestoreScale();
        ClearGlow();
    }

    private void RestoreScale()
    {
        foreach (KeyValuePair<Transform, Vector3> entry in scaleRestore)
        {
            if (entry.Key != null) entry.Key.localScale = entry.Value;
        }
        scaleRestore.Clear();
    }

    private void Glow(Graphic graphic)
    {
        if (graphic == null || glowRestore.ContainsKey(graphic)) return;
        glowRestore.Add(graphic, graphic.color);
        glowing.Add(graphic);
        // Slot cues and chips keep their own art; the gold tint marks them as the place to act.
        graphic.color = Color.Lerp(graphic.color, Gold, 0.85f);
    }

    private void ClearGlow()
    {
        foreach (Graphic graphic in glowing)
        {
            if (graphic != null) graphic.color = glowRestore[graphic];
        }
        glowing.Clear();
        glowRestore.Clear();
    }

    /// <summary>Every cue for this page (and item, while dragging) whose target is still active.
    /// A receiver that has already been used is usually deactivated by its own script, so its ring is skipped.</summary>
    private List<TriggerCue> CuesFor(Transform page, string itemName)
    {
        var cues = new List<TriggerCue>();
        if (page == null) return cues;
        foreach (TriggerCue cue in triggerCues)
        {
            if (cue.target == null || !cue.target.gameObject.activeInHierarchy) continue;
            bool pageMatch = cue.pageName == "*" || cue.pageName == page.name;
            if (!pageMatch) continue;
            bool itemMatch = itemName == null || string.IsNullOrEmpty(cue.itemName) || cue.itemName == "*" || cue.itemName == itemName;
            if (itemMatch) cues.Add(cue);
        }
        return cues;
    }

    private void ActivateCues(List<TriggerCue> cues, bool persist)
    {
        DeactivateCue();
        foreach (TriggerCue cue in cues)
        {
            activeCues.Add(cue);
            if (cue.outline == null) continue;
            cue.outline.raycastTarget = false;
            cue.outline.transform.SetParent(cue.target.parent, false);
            var rt = (RectTransform)cue.outline.transform;
            rt.anchorMin = cue.target.anchorMin;
            rt.anchorMax = cue.target.anchorMax;
            rt.pivot = cue.target.pivot;
            rt.anchoredPosition = cue.target.anchoredPosition;
            float pad = cue.outlinePadding;
            rt.sizeDelta = cue.target.sizeDelta + new Vector2(pad, pad) * 2f;
            cue.outline.gameObject.SetActive(true);
            cue.outline.transform.SetAsLastSibling();
        }
        ShowMessage(cues[0].label, persist);
    }

    private void DeactivateCue()
    {
        foreach (TriggerCue cue in activeCues)
        {
            if (cue.outline != null) cue.outline.gameObject.SetActive(false);
        }
        activeCues.Clear();
    }

    private void ShowMessage(string text)
    {
        ShowMessage(text, false);
    }

    private void ShowMessage(string text, bool persist)
    {
        if (messageRoot == null || messageLabel == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageLabel.text = text;
        messageRoot.SetActive(true);
        if (persist) return;
        messageRoutine = StartCoroutine(HideMessageLater());
    }

    private void HideMessage()
    {
        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
            messageRoutine = null;
        }
        if (messageRoot != null) messageRoot.SetActive(false);
    }

    private IEnumerator HideMessageLater()
    {
        messageRoot.SetActive(true);
        yield return new WaitForSecondsRealtime(messageSeconds);
        messageRoot.SetActive(false);
        messageRoutine = null;
    }

    private bool IsHintButtonClick()
    {
        if (hintButton == null) return false;
        var system = UnityEngine.EventSystems.EventSystem.current;
        return system != null && system.currentSelectedGameObject == hintButton.gameObject;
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

    private Color Gold => theme != null ? theme.Gold : new Color32(251, 191, 36, 255);
}
