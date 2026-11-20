# <Game name>

## Overview
What the game is, who it is for, and the core loop in one line each. `/unity-factory:bootstrap` fills this in.

## Platform profile
- Platforms: Android
- Slowest target device and frame rate: mid-range Android, 60 FPS
- Dimension: 2D; renderer: URP 2D Renderer (`Settings/Rendering/URP-2D`); `URP-3D` (Universal Renderer) is kept for the 3D profiles
- Orientation: portrait; Canvas reference: 1080 x 1920, match 0.5
- Input: touch
- Optimisation profile: Mobile 2D from `unity-factory:unity-optimize`

These are the template's defaults; the bootstrap replaces them with the project's answers.

## Unity
- Editor: `6000.6.4f1`; open `Assets/_Project/Scenes/MainMenuScene.unity` and press Play.
- Tests (fast): `.claude/hooks/fast-tests.sh` (EditMode tests when scripts changed, through the open Editor).
- Tests (full): `unity command test run --mode editor --result-only --project-path .` with the Editor open, or `unity test . --mode EditMode` with it closed.
- Build: File > Build Profiles > Android > Build into `Builds/` (git-ignored). See `unity-factory:unity-android-build`.
- Editor automation: the Unity CLI and the `com.unity.pipeline` package are a local development tool only, kept out of commits and removed before release builds (`unity-factory:unity-editor-drive`).

## Branches
- `dev`: default branch, active development. Every feature PR targets `dev`.
- `main`: released builds, promoted from `dev` by PR.
- Never commit or force-push directly to `dev` or `main`.

## Map
- `Assets/_Project/Scenes`: `MainMenuScene` → (`LoadingScene`) → `GameScene`. Every scene change goes through `Loader.Load(Loader.Scene.X)`; the Build Profiles order matches the `Loader.Scene` enum.
- `Scripts/Core`: `GameManager` (CountdownToStart, GamePlaying, GamePaused, GameOver; score and best score), `GameInput` (`OnTapAction`, `OnPauseAction`), `Loader`, `LoaderCallback`.
- `Scripts/Audio`: `SoundManager` (effects from `AudioClipRefsSO`, mute), `MusicManager` (one music source kept across scenes).
- `Scripts/UI`: `MainMenuUI`, `GamePlayingUI`, `CountdownUI`, `GamePauseUI`, `GameOverUI`, `MuteButtonUI`, `ButtonClickSoundUI`, `SafeArea`.
- `Scripts/World`: `PooledObject` (self-releasing pool member), `LoopingScroll` (parallax/ground loop). `World/Demo` is the sample game; delete it when the real game starts.
- `ScriptableObjects`: `Difficulty.asset` (`DifficultySO`), `AudioClipRefs.asset` (`AudioClipRefsSO`).
- `Tests/EditMode`: EditMode tests (asmdef `Game.Tests.EditMode`, game code in asmdef `Game`).

## Conventions
Follow `unity-factory:unity-standards` for everything in `Assets/`: singleton managers with `EventHandler` events, one UI script per screen that starts active and hides itself, `*SO` data, pooled spawning, `Loader` for scenes, no namespaces, essentially no comments, Unity built-ins over hand-written code. World objects check `GameManager.Instance.IsGamePlaying()` before moving, so the countdown and pause need no extra code. Commits use Conventional Commits.

## Definition of done
- Every spec acceptance criterion and edge case has an EditMode test (logic) or a recorded Play-mode check (gameplay, UI).
- EditMode tests pass and the console shows no errors from project code.
- Performance-relevant changes come with Profiler numbers.
- Docs touched where behaviour changed.

## Never
- Never hand-edit `.unity`, `.prefab` or `.asset` YAML; change them in the Editor.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` or the Pipeline package.
- Never commit keystores or store credentials.
- Never rename a PlayerPrefs key (`BestScore`, `Muted`) in a released game; players lose their data.

## Factory
This repo runs on the Unity Factory: `/unity-factory:spec` → `/unity-factory:plan` → `/unity-factory:build` → `/unity-factory:review` → `/unity-factory:ship` → `/unity-factory:learn`. Every feature PR needs a filled Factory block, the `fast-lane` label, or an override filed with `/unity-factory:override` and approved by an approver other than its author. Reviewers send back anything else. This project's tech leads and backup approvers are listed in `.github/factory.yml`; fallback approvers (org admins, or the owner of a personal repo) can also approve.
