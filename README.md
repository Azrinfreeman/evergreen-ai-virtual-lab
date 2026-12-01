# Evergreen STEM Virtual Lab

**A Malay-language science lab for secondary school students, with an AI tutor that gives clues instead of answers.**

Students learn through guided lessons, run drag-and-drop lab experiments, test themselves with quizzes, and ask a ChatGPT-style science tutor for help at any point. The tutor guides them toward the answer and never just hands it over. Built in Unity as a client project at Techies Inc and tested by pupils at a Malaysian secondary school.

`Unity 6` `C#` `OpenAI API` `uGUI` `TextMeshPro` `Claude Code` `Unity MCP`

[**⬇️ Download for Windows (pre-release)**](https://github.com/Azrinfreeman/evergreen-ai-virtual-lab/releases) · Windows 64-bit · the download uses scripted tutor replies

[![Watch the 74-second learner's journey teaser](trailer/out/player-journey-teaser-poster.png)](trailer/out/player-journey-teaser.mp4)

[Watch the teaser](trailer/out/player-journey-teaser.mp4) (74 seconds): login, Aktiviti 4, a lesson, dragging apparatus in the lab, two questions to the tutor, and the Uji Diri quiz. The tutor replies in the videos are the app's scripted demo replies, not live AI output.

## Why it was built

The client wanted a ChatGPT-like assistant inside the app that students could ask about anything in the science topics. The catch: students use the same app for quizzes and experiments, so the assistant must never give away answers during a test. It can only give clues, ask guiding questions and point students back to the lesson. The app was built for and tested with pupils in a Malaysian secondary school.

## Features

| Area | What it does |
| --- | --- |
| Lessons | Seven activities, each with lesson pages, an experiment where it applies, and a quiz |
| Virtual lab | Five drag-and-drop experiments, including DNA cloning, microbial fuel cells and rubber-film technology; each step checks the action before moving on |
| Quizzes | Seven *Uji Diri* quizzes with progress, a coin score, retry and a result summary |
| AI tutor | A floating chat assistant on every screen that gives clues and guiding questions, never direct answers |
| Screen-aware help | The tutor switches its instructions to match the activity or experiment the student is on |
| Settings | Reduced motion and sound settings, plus local progress with a reset option |

The whole interface is in Bahasa Melayu and follows the KPS science curriculum.

## Architecture

```mermaid
flowchart LR
    Student["Student"] --> Scenes["Lessons, lab and quiz scenes"]
    Scenes --> Behaviour["Current screen key"]
    Student --> Chat["Tutor chat (persistent canvas)"]
    Behaviour --> Chat
    Chat --> Mode{"Tutor mode"}
    Mode -->|"Editor or development build with a key"| OpenAI["OpenAI Chat Completions"]
    Mode -->|"Release build, web demo or no key"| Demo["Scripted demo replies"]
    Scenes --> Progress[("Local progress")]
```

Each request sends a system message first: the current screen's instructions plus a shared clue-only rule. The rule goes with every request, so it applies on every screen, including the quizzes, and it tells the tutor to keep to it even when a student asks it not to.

## Design decisions and tradeoffs

| Decision | Why | Cost |
| --- | --- | --- |
| Clue-only rule sent as a system message on every request | Makes it much harder for students to get quiz answers by asking directly or by telling the tutor to ignore its rules | Students who are truly stuck get hints, not the answer |
| Instructions chosen per screen | Replies stay on the topic the student is studying | Each new activity needs its own instructions |
| Release builds never call OpenAI | No API key is ever shipped to or read on a student's computer | A live tutor in a shipped build needs a backend that holds the key |
| Scripted demo replies when offline | The chat can be tried in the download and the web demo without an account | Demo replies cover a fixed set of questions |
| Progress saved only on the device | No accounts or student data leave the computer | Progress does not follow a student to another device |

## Testing and current status

- The client's version of the tutor was tested with a live OpenAI model by pupils at a Malaysian secondary school.
- The clue-only rule in this repository was added on 1 December 2026 and has **not yet been re-tested against the live model**.
- The UI revamp's EditMode tests pass (10 of 10), and the Windows build starts cleanly at 1280×720.
- **Still open:** a full hands-on playthrough with mouse and keyboard, audio checks in every experiment, checks at every supported resolution, and a teacher review of the Aktiviti 7 content.

Progress and evidence are in the [revamp notes](docs/notes/IMPLEMENTATION.md).

## Get started

**Try it:** download the Windows build from [Releases](https://github.com/Azrinfreeman/evergreen-ai-virtual-lab/releases), unzip it, keep the files together and run `Evergreen.exe`.

**Open the project:** install Unity 6000.6.7f1, open this folder, then open `Assets/Scenes/LoginPage.unity` and press Play. For the live tutor in the Editor, set your own key first:

```powershell
setx OPENAI_API_KEY "<your key>"
```

Restart Unity afterwards. Without a key, the tutor uses the scripted demo replies. The [OpenAI setup guide](docs/OPENAI_SETUP.md) and [demo mode guide](docs/tutorial/tutor-demo-mode.md) have the details.

**Browser demo:** install Web Build Support, select the Web platform in **File > Build Profiles**, then run **Tools > Portfolio > Build Web Demo**. It exports to `Build/PortfolioWeb` and always uses the scripted tutor.

## How AI was used to build it

The project was built and revamped with AI coding agents (Claude Code) driving the Unity Editor directly through the [Unity MCP](https://github.com/CoplayDev/unity-mcp) bridge. They inspected and edited scenes, prefabs and UI, and took Play Mode screenshots as evidence. The rules the agents follow are in [AGENTS.md](AGENTS.md), and the stage-by-stage record is in the [revamp notes](docs/notes/IMPLEMENTATION.md).

## Source map

| Folder | What is inside |
| --- | --- |
| `Assets/Scenes/` | Login, Dashboard, experiments `akt3`–`akt7` and quizzes *Uji Diri 1–7* |
| `Assets/Samples/OpenAI Unity/0.2.2/ChatGPT/` | AI tutor, clue-only rule, screen-aware instructions and demo mode |
| `Assets/UI/Science/` | Science UI scripts and prefabs: motion, focus, sound, settings and local progress |
| `Assets/` (top level) | Lab mechanics: drag and drop, step checks and quiz engine |
| `docs/` | OpenAI setup, tutorials, [code documentation (PDF)](docs/Evergreen-Code-Documentation.pdf) and curriculum reviews |
| `docs/notes/` | UI revamp plan and implementation record |
| `trailer/` | Trailer capture scripts, editing project and videos |

## Ownership

Client work built at Techies Inc and published here with permission as a portfolio piece. It is not open source, and no license is granted to copy or reuse its code or content. Third-party packages such as [OpenAI-Unity](https://github.com/srcnalt/OpenAI-Unity) keep their own licenses.
