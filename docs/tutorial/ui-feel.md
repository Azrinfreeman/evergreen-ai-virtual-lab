# UI Feel, Colours, and Settings Guide

This guide explains where the science UI feel components, colour settings, and learner switches live in the Unity project, how to edit them in the Inspector, and what hierarchy rules to preserve.

The existing scenes use serialized Inspector fields on each component. The cosmic pilot in `Assets/Scenes/Quiz/Uji Diri 6.unity` adds a shared theme asset for runtime feedback and selected motion values.

### Entry, settings, and assistant

- In `LoginPage`, edit the nickname field and four buttons under `Canvas/Lofin/Content`. The `UiExplorerProfile` components on that panel and Dashboard's `Top/ExplorerGreeting` share the same avatar order. Change the corresponding sprites and labels in both places to replace a badge. The nickname and choice are local. A blank nickname displays `Saintis Muda`.
- In `LearningAssistant.prefab`, edit `TetapanPrompt/Panel` for the music and effects sliders, the progress-reset confirmation, and the existing switches. The master `Bunyi` switch preserves both slider levels. Audio levels scale the authored source volumes. Confirming a reset clears stages and best quiz scores, and refreshes the visible Dashboard.
- Edit the three `ChatBoxAi/Content/StarterQuestions` button labels and their matching `SendStarterQuestion` event arguments together. The buttons send through the existing tutor; the Dashboard replies for local demo mode live in `DemoTutorScript.asset`.
- `SceneController` and `NextExperimentController` keep their scene callbacks. `UiSceneTransition` handles the full-screen fade and skips it when `Kurangkan gerakan` is on. Experiment page changes within a scene still use the page controls.

### Cosmic quiz pilot

- Open `Assets/UI/Science/Settings/UiThemeAndFeelConfig.asset` in the Project window. For example, edit **Correct** to change the fill that appears when an answer is revealed, then run the quiz and choose an answer. Static surfaces, progress pill colors, and Unity button tints are currently edited on the scene components.
- In `Canvas/Question`, the **Question Controller** owns the chosen state, feedback colors, and streak label. Keep the TextMeshPro answer label as child 0 on each answer. `UiTactileButton` compresses the **Shadow** bevel with a pointer press. Its duration comes from the shared theme.
- Under `Canvas/TopRIght/Coin`, **PointsAwarded** and **PointSparkles** are optional effects driven by the existing score update. Adjust their placement on the RectTransform and the sparkle duration on **UiSparkleBurst**. The fixed star images are reused for each award.
- In `Canvas/CongratPrompt/Image/Body`, the existing **Load Score** component on the result text records the best score for stable ID `a6.ujidiri` and reveals the authored **ResultStars**. **Cuba lagi** starts a fresh attempt. **Set semula kemajuan** clears that best score along with completion state. **Kurangkan gerakan** suppresses press motion, sparkles, and stagger while leaving result signals visible.

## 1. Files and Assets

| Path | Role |
|---|---|
| `Assets/UI/Science/Scripts/UiMotion.cs` | Static `UiMotion.Reduced` switch (`PlayerPrefs` key `ui.reduceMotion`) |
| `Assets/UI/Science/Scripts/UiSound.cs` | Static `UiSound.Enabled` switch (`PlayerPrefs` key `ui.sound`, default `1`); mutes `Sfx`, `MusicLoopingController`, and `UiPlaySoundOnEnable` sources on scene load. Music and effects levels (`ui.volume.music`, `ui.volume.sfx`, default `1`) scale the authored source volumes |
| `Assets/UI/Science/Scripts/UiSettingsPrompt.cs` | Controller for the "Tetapan" dialog: motion and sound switches, music and effects sliders, and the two-step progress reset |
| `Assets/UI/Science/Scripts/UiPopOnEnable.cs` | One-shot scale pop when an object becomes active (slot `tick` children) |
| `Assets/UI/Science/Scripts/UiScaleInOnEnable.cs` | Ease-out cubic scale-in when a hidden action button (`Seterusnya`) appears |
| `Assets/UI/Science/Scripts/UiDragLift.cs` | Scales a draggable while `DragController` is active and being dragged |
| `Assets/UI/Science/Scripts/UiHideSlotCueOnTick.cs` | Hides the parent `ItemSlot`'s `Image` while the `tick` child is active |
| `Assets/UI/Science/Scripts/UiFeedbackMotion.cs` | `Pop()` and `Wobble()` on quiz answer buttons and the coin icon |
| `Assets/UI/Science/Scripts/UiCardHover.cs` | Fades a Dashboard activity card's border colour on pointer hover or keyboard selection |
| `Assets/UI/Science/Scripts/UiFocusIndicator.cs` | Drives a `UnityEngine.UI.Outline` for keyboard focus vs. resting border |
| `Assets/UI/Science/Scripts/UiFocusScope.cs` | Sets initial selection, traps modal focus, blocks underlying `CanvasGroup`s, and binds `Escape` |
| `Assets/UI/Science/Scripts/UiPlaySoundOnEnable.cs` | Plays an `AudioClip` when enabled (after the first `0.5 s` of scene load) |
| `Assets/UI/Science/Scripts/QuizProgressPills.cs` | Updates the 5–6 question status pills (`Betul` / `Salah`) in `Uji Diri 1`–`7` |
| `Assets/UI/Science/Scripts/UiActivityArrows.cs` | Shows `Aktiviti sebelum / berikut` only on Dashboard activity hubs and disables them at the ends |
| `Assets/UI/Science/Scripts/UiProgress.cs` | Static local progress store (`PlayerPrefs` keys `ui.progress.<id>`) and `ResetAll()` |
| `Assets/UI/Science/Scripts/UiProgressMarker.cs` | Sets one progress id complete when its finish object activates |
| `Assets/UI/Science/Scripts/UiProgressBadge.cs` | Shows the "Selesai" chip on a Dashboard hub station when its id is complete |
| `Assets/UI/Science/Scripts/UiProgressBadgeGroup.cs` | Refreshes every badge under the Dashboard `Into` object when it becomes active or a scene loads |
| `Assets/UI/Science/Scripts/UiExperimentGuide.cs` | Experiment guidance: Petunjuk hint, idle hint after 15 s, valid-slot glow, invalid-drop message, and `TriggerCue` rings for physics-trigger drops. It only observes `DragController` events and never completes a step |
| `Assets/UI/Science/Scripts/UiExperimentStepTrack.cs` | Reads "Langkah N daripada M" from the page title and lights the step dots |
| `Assets/UI/Science/Scripts/UiSceneTransition.cs` | Full-screen fade (`0.09 s` each way) around scene loads; skipped with `Kurangkan gerakan`. Logs a warning if a scene is missing from Build Settings |
| `Assets/UI/Science/Scripts/UiExplorerProfile.cs` | Nickname (`ui.profile.nickname`) and avatar (`ui.profile.avatar`) on LoginPage and the Dashboard greeting |
| `Assets/UI/Science/Scripts/UiActivityCardProgress.cs` | Dashboard activity card stage chips, ticks, and quiz stars |
| `Assets/UI/Science/Scripts/UiPassportSummary.cs` | Dashboard Pasport Sains totals: stars out of 21, stages out of 19, and seven activity medals |
| `Assets/UI/Science/Scripts/UiTactileButton.cs` | Press-depth motion on a button's bevel `Shadow`; reads timing from the theme |
| `Assets/UI/Science/Scripts/UiThemeConfig.cs` | Shared colour, motion, and feedback values. Asset: `Assets/UI/Science/Settings/UiThemeAndFeelConfig.asset` |
| `Assets/UI/Science/Prefabs/LearningAssistant.prefab` | Shared persistent overlay (`CanvasPrime` / `LearningAssistant`) containing the brain button, `Tetapan` chip, chat box, and `TetapanPrompt` dialog |
| `Assets/UI/Science/Sprites/SlotCue.png` | 9-sliced cyan frame (`#4FC3F7` border, faint cyan fill) used on `ItemSlot` images |
| `Assets/DragController.cs` | Existing drag script extended with `returnToOrigin` and `returnDuration` |
| `Assets/ScoreController.cs` | Existing quiz score script extended with `coinMotion` and `countDuration` |
| `Assets/QuestionController.cs` | Existing quiz controller with serialized answer/feedback colours and `progressPills` reference |

## 2. Component Reference

| Component | Attached to | Inspector fields and defaults |
|---|---|---|
| `UiPopOnEnable` | `ItemSlot` `tick` child (`GetChild(0)`) | `startScale` `0.6`, `overshoot` `1.08`, `duration` `0.16` s |
| `UiScaleInOnEnable` | Hidden step `Button` (`Seterusnya`) | `startScale` `0.85`, `duration` `0.2` s |
| `UiDragLift` | Same GameObject as `DragController` | `liftScale` `1.08` |
| `UiHideSlotCueOnTick` | `ItemSlot` `tick` child | None (reads `transform.parent.GetComponent<Image>()`) |
| `UiFeedbackMotion` | Quiz answer buttons (`A`–`D`) and `Coin` | `popScale` `1.04`, `popDuration` `0.16` s, `wobbleDegrees` `1.5`, `wobbleDuration` `0.18` s |
| `UiCardHover` | Dashboard card border `Graphic` | `restColor` `#46556B`, `activeColor` `#0B0B3B`, `duration` `0.12` s |
| `UiFocusIndicator` | Focusable `Button`s (requires `Outline`) | `focusColor` `#0B0B3B`, `outlineWidth` `4`, `borderColor` `#46556B`, `borderWidth` `1.5` |
| `UiPlaySoundOnEnable` | Slot `tick`s, `Seterusnya` buttons, `CompletionCard` | `clip` (`touchglass` or `yay`), `volume` `0.55` (`0.28` on steps, `0.6` on completion), `pitch` `1` (`1.15` on steps) |
| `DragController` | Experiment draggables | `returnToOrigin` (enabled in `akt6`, off elsewhere), `returnDuration` `0.18` s |
| `ScoreController` | Quiz score manager | `coinMotion` (`UiFeedbackMotion`), `countDuration` `0.4` s |
| `UiExperimentGuide` | One per experiment scene | `pages` (page container), `ignore`, `slotRules` (slot type → item name), `triggerCues`, `hintButton` (Petunjuk), `messageRoot`/`messageLabel`, `hintMessage`, `invalidDropMessage`, `idleSeconds` `15` |
| `UiExperimentStepTrack` | Experiment step track in the header | `pages`, `ignore`, `dots`, `digits`, `showOnlyOnSteps`, `pendingDot`, `pendingDigit` |
| `UiTactileButton` | Quiz and experiment buttons with a bevel `Shadow` | `theme` (`UiThemeConfig`), `bevel` (`Shadow`) |
| `UiSettingsPrompt` | `TetapanPrompt` in `LearningAssistant.prefab` | Motion and sound switches with labels, `musicVolume` and `effectsVolume` sliders with value labels, `onColor` `#166534`, `offColor` `#46556B`, reset button and confirmation |

## 3. Common Manual Edits

### Change a duration or scale

1. Open the target scene (for example `Assets/Scenes/Experiments/akt6.unity` or `Assets/Scenes/Quiz/Uji Diri 6.unity`).
2. Select the object that owns the effect:
   - **Tick pop:** `Canvas/Experiments/Content/<page>/.../collider2d/tick` → `UiPopOnEnable`.
   - **Next button scale-in:** `Canvas/Experiments/Content/<page>/Button` → `UiScaleInOnEnable`.
   - **Drag lift or return speed:** draggable object → `UiDragLift` (`liftScale`) or `DragController` (`returnDuration`).
   - **Quiz score count-up:** `ScoreController` object → `ScoreController` (`countDuration`).
3. Adjust the slider in the Inspector and save the scene (`Ctrl+S`).
4. **Expected result:** In Play Mode (with `Kurangkan gerakan` set to `Mati`), the animation runs with the new timing or scale. Because values are per-instance on scene objects, edit the other scenes if you want the change everywhere.

### Change a button or quiz colour

Button states and quiz feedback colours are stored on standard uGUI / custom components rather than Preset files:

- **Primary action buttons (`Mula eksperimen`, `Seterusnya`, `Masuk makmal`):** select the `Button` component and edit its `ColorBlock`:
  - `Normal Color` and `Selected Color`: `#3D5AFE`
  - `Highlighted Color`: `#5C74FF`
  - `Pressed Color`: `#2A44D4`
  - `Disabled Color`: `#A0A9B9`
  - Keep `Selected Color` equal to `Normal Color` so keyboard selection shows the `UiFocusIndicator` outline instead of a permanent fill.
- **Neutral buttons (`Kembali`, `Tutup`, `Laman utama`, `Cuba lagi`):** white `Image` (`#FFFFFF`), `Selected Color` = `Normal Color` (`#FFFFFF`), with `UiFocusIndicator` providing the `#46556B` resting border and `#0B0B3B` focus ring.
- **Quiz answer and reveal colours:** open `Assets/Scenes/Quiz/Uji Diri 1.unity`–`7.unity`, select the object with `QuestionController`, and edit:
  - `answerColor`: `#E8EFF8` (resting answer fill)
  - `correctAnswerColor`: `#DDEFE1` (revealed correct option)
  - `otherAnswerColor`: `#F8E7E7` (other options after reveal)
- **Quiz progress pills:** on `Canvas/QuizProgress` (`QuizProgressPills`), edit `pendingColor` (`#DCE5EF`), `currentColor` (`#FFFFFF`), `correctColor` (`#166534`), and `wrongColor` (`#B91C1C`).
- **Tetapan switch labels:** open `Assets/UI/Science/Prefabs/LearningAssistant.prefab` and edit `onColor` (`#166534`) and `offColor` (`#46556B`) on the root `UiSettingsPrompt`.

### Add the pop, cue hide, and sound to a new `ItemSlot` tick

1. Ensure the `tick` GameObject is **child index 0** of the `ItemSlot` (`ItemSlot.Awake()` calls `transform.GetChild(0)`).
2. On the `ItemSlot` GameObject itself, assign `Assets/UI/Science/Sprites/SlotCue.png` to its `Image` component (`Image Type = Sliced`, `Color = #FFFFFF`).
3. Select the `tick` child (which should start inactive) and add:
   - `UiPopOnEnable` (`startScale = 0.6`, `overshoot = 1.08`, `duration = 0.16`)
   - `UiHideSlotCueOnTick`
   - `AudioSource` (`Play On Awake = false`, `Loop = false`, `Spatial Blend = 0`)
   - `UiPlaySoundOnEnable` (`clip = Assets/sfx/touchglass.wav`, `volume = 0.55`, `pitch = 1`)
4. **Expected result:** When an item is dropped into the slot and `tick` activates, the cyan slot border hides, the tick pops to `1.08×` and settles at its original scale, and `touchglass` plays once.

### Add a placement cue (physics-trigger drops)

Use this for drops that go through a physics trigger rather than an `ItemSlot`, as in akt4. The cue only shows the target. It never completes a step, so the existing trigger script still decides success.

1. Select the scene's `UiExperimentGuide` object and add an entry to `triggerCues`:
   - `pageName`: the page root's name, for example `3 (1)`. `*` matches every page; empty matches nothing.
   - `itemName`: the dragged item that reveals the cue. Leave empty or `*` for any draggable.
   - `target`: the receiving trigger's `RectTransform`.
   - `outline`: an `Image` with `Raycast Target` off, using `Assets/UI Rich/circle_frame_medium.png`.
   - `outlinePadding` and `label`: a Malay action label.
2. **Rules:** Petunjuk or idle time shows every matching ring on the page, so one page can show two. A target that is already inactive (used) shows no ring. Any drag start clears hint rings. Releasing the drag hides the cue.
3. **Current entries:** `3 (1)` plasmid2 → tube trigger; `2 (2)` plasmid → both petri-dish tubes; `5 (3)` `Image` → `colliderCircle`.
4. **Expected result:** a matching drag shows its ring, an unrelated drag shows none, and dropping into the target hides it.

## 4. Learner Settings (`Tetapan`)

The learner can open **Tetapan** from the chip directly under the top-right brain button in every scene (owned by `Assets/UI/Science/Prefabs/LearningAssistant.prefab`):

- **Kurangkan gerakan (`UiMotion.Reduced`, key `ui.reduceMotion`):** when set to `Hidup`, `UiPopOnEnable`, `UiScaleInOnEnable`, `UiDragLift`, `UiFeedbackMotion`, `UiCardHover`, `ScoreController`, and `DragController` skip their animations and apply the final state immediately.
- **Bunyi (`UiSound.Enabled`, key `ui.sound`):** when set to `Mati`, `UiSound.Apply()` mutes all `AudioSource`s under the `Sfx` root, `MusicLoopingController` background music, and all `UiPlaySoundOnEnable` components across scene loads.
- **Muzik and Kesan bunyi sliders (`ui.volume.music`, `ui.volume.sfx`):** each scales its own authored source volume and leaves the other unchanged. Master `Bunyi` off mutes both, and the levels are kept for when it is turned back on.
- **Set semula kemajuan:** the first press asks for confirmation. Confirming calls `UiProgress.ResetAll()`, which clears all 21 stage ids and the best quiz scores, then refreshes the Dashboard. Cancelling keeps all progress.
- **Starter questions:** the three one-tap questions in the assistant send through the existing tutor. Local mode answers from `DemoTutorScript.asset`.
- **Kurangkan gerakan** also turns off `UiTactileButton` press motion, the experiment hint pulse and the scene fade in `UiSceneTransition`. Final states still apply immediately.

> **Testing tip:** If `UiDragLift` or `UiPopOnEnable` appears to do nothing in the Editor, open `Tetapan` in Play Mode (or check `PlayerPrefs.GetInt("ui.reduceMotion")`) and verify that `Kurangkan gerakan` is `Mati`.

### Local progress ("Selesai" chips)

Progress is saved per stage with an explicit id, `a{1-7}.belajar`, `a{1-7}.eksperimen` or `a{1-7}.ujidiri`. The id is set in the Inspector, not derived from scene or object names.

- **Finish marker:** `UiProgressMarker` goes on the object that completes a stage (the last lesson button, the experiment's final button, or the quiz's result object). Set its `progressId`. It writes the id when it activates.
- **Hub badge:** `UiProgressBadge` goes on each station's `ProgressBadge` under `Into/Content/N`. Its `progressId` must match the marker that completes that stage.
- **Reset:** the "Set semula kemajuan" button in `Tetapan` calls `UiProgress.ResetAll()`, which clears all 21 ids and the keys from the first version.
- **Hubs 1 and 2:** both lessons share one Belajar id (`a1.belajar`, `a2.belajar`), so finishing either lesson ticks that hub's Belajar station.

## 5. Non-Obvious Constraints and Contracts

- **Never reorder or wrap gameplay children:**
  - `ItemSlot` requires `tick` at `transform.GetChild(0)`.
  - `QuestionController` requires the answer label `TextMeshProUGUI` at `answerBtn[i].GetChild(0)` and the three avatar faces at `avatarState` children `0`–`2`.
  - `MenuSlideController` (`Canvas/Container/Into/Content` in `Dashboard`) and `NextExperimentController` iterate direct children by sibling index.
  - `ConditionalCheck` parses the numeric prefix of its GameObject name (`0 (2)`, `3 (1)`).
  - Attach new feel scripts directly to existing objects, or add purely visual objects (`StepDoneLabel`, `CompletionCard`, `PageIndicator`) as **last children** with `raycastTarget = false`.
- **Collider scaling during drag:** `UiDragLift` scales the dragged `Transform`, which also scales its `BoxCollider2D`. In `akt6` and `akt7` (`ItemSlot.OnTriggerStay2D`), re-test drops after increasing `liftScale`.
- **Trigger-drop delay on `returnToOrigin`:** `DragController.ReturnToStart()` waits **two `FixedUpdate` steps** after `OnEndDrag` before checking whether the item was reparented or disabled by `ItemSlot.OnTriggerStay2D`. Do not remove those waits, or `akt6` physics drops will snap back before the trigger fires.
- **Experiment guidance is read-only:** `UiExperimentGuide` mirrors each `ItemSlot`'s accept rules and each `TriggerCue`. It never places items or completes steps, so step outcomes stay with the existing scripts.
- **akt6 decorative wires:** the 45 `wayar (N)` pieces have `DragController` and `UiDragLift` disabled, not removed. A drag on a wire goes to its electrode or nowhere. Re-enable them only if a wire becomes a real drop item.
- **akt4 burner and `Dawai (1)` wire loop (pages `4`–`5 (4)`):** these sit under each page's `Content` child, which is inactive in the scene. No script activates them, and their logic is akt3-only. Leave them as they are.
- **Scene-load sound guard:** `UiPlaySoundOnEnable.OnEnable()` ignores activations while `Time.timeSinceLevelLoad < 0.5f` so objects that start active in a scene do not play a sound cue on load.

### Adjust the desktop layout

- In **Dashboard**, the Canvas Scaler uses **Expand** with a 1920 × 1080 reference. The lesson illustrations have vertical room at 2560 × 1080. The **PasportSains** RectTransform under the Overview header uses a horizontal anchor of 0.8 so the medals stay clear of the assistant as the viewport widens.
- In **akt3, akt5, akt6, and akt7**, edit the top-right **Uji diri** button on the scene Canvas to adjust its placement. Check it beside the assistant at 1024 × 768 and 1280 × 1024 after editing.
- In **akt4**, the apparatus buttons labeled **Buka** and **Masukkan** use their existing Image and Button components. Keep both RectTransform dimensions at least 92 reference units to retain a 48 px target at 1024 × 768. The completion note in **akt3** is editable under `Canvas/Experiments/Content/17/Button/CompletionCard`.

## 6. Verification Status and Limitations

Status as of 2026-12-04. Evidence is in `IMPLEMENTATION.md` (approved cosmic rollout) and in `Temp/qa_screens/` (local, not committed). "Scripted" means Play Mode with synthetic events, not physical input.

- **Verified, scripted in Play Mode (Unity 6000.6.7f1):**
  - `Uji Diri 1`–`7`: answer feedback, score and stars, streak, progress pills, retry, best-score persistence, and quiz start and result at six sizes with reduced motion on and off. Scores matched baseline (40/50 on quizzes 1–5, 50/60 on quiz 7).
  - Dashboard: Overview, activity cards, Pasport Sains totals, lesson chains, and hub navigation at six sizes. Arrow keys move between cards.
  - `akt3`–`akt7`: step track, instruction card, Petunjuk and idle hints, valid-slot glow, invalid-drop message, tick pop, `Seterusnya` scale-in, and `Langkah selesai`. Smallest hit target at 1024 × 768 was 49 px in `akt3`/`akt4`/`akt5`/`akt7` and 57 px in `akt6`.
  - `akt6` `returnToOrigin` on valid, outside, and wrong-electrode drops. Decorative wires move nothing.
  - `akt4` placement cues on `3 (1)`, `2 (2)`, and `5 (3)` at 1024 × 768 and 2560 × 1080. Rings and labels appear and clear as described above.
  - Entry and settings: nickname and avatar, one-tap default entry, music and effects volumes, confirmed reset, scene fade with reduced motion, and one assistant and one EventSystem on direct and routed entry.
  - `Tetapan` switches persist in `PlayerPrefs` and mute `Sfx`, music, and `UiPlaySoundOnEnable` across scene loads.
  - Console had 0 errors in each December pass.
- **Standalone build:** the Windows player at 1280 × 720 (slice 5) ran LoginPage → Aktiviti 1 lesson → akt7 → Uji Diri 1 → retry → exit. That build predates the December restyle, so rebuild `Temp/ScienceUIBuild` before the next player check.
- **Not verified:**
  - Physical mouse and keyboard passes. Owner pass still open for the Dashboard, lessons, restyled quizzes, and experiments.
  - Full `akt6` run to the final measurement.
  - Experiment branches listed as open in `IMPLEMENTATION.md`: `akt3` final observation screen, `akt4` timed gates and alternate states, `akt5` Hasil views, and `akt7` dialog and retry.
  - Live tutor. Every check used the local demo tutor.
  - Malay apparatus labels. Review needs a verified term list from the owner or a teacher. The only wording added so far is the cue labels.
  - Cue label `5 (3)` "Gerakkan tiub di atas plat" needs owner review.
  - `akt4` at 4:3: the bench draws small because the canvas scales by width. Every experiment shares that setting, so it needs a decision.
  - Audio cues in a rebuilt player.
  - Progress chips through real finish routes. Only `a6.eksperimen` and `a4.belajar` were exercised by activating the marker in Play Mode. The other ids were set by script.
