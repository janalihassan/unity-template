# Unity Template

The starting point for every new game on the [Unity Factory](https://github.com/janalihassan/unity-factory): a Unity 6 URP project with the scene flow, managers, UI screens, audio, pooling and mobile settings already in place, plus the factory's repo standard.

## Start a new game

In Claude Code with the `unity-factory` plugin:

```
/unity-factory:bootstrap
```

It creates your repo from this template, asks the platform, devices, 2D/3D, orientation, input and approvers, applies the matching optimisation profile and opens the setup PR.

By hand: **Use this template** on GitHub, clone, open in Unity `6000.6.4f1`, then fill in `CLAUDE.md` and `.github/factory.yml`.

## What is inside

| Area | Contents |
| --- | --- |
| Scenes | `MainMenuScene` → `LoadingScene` → `GameScene`, switched through `Loader` |
| Core | `GameManager` (3-2-1 countdown, playing, paused, game over; score and best score), `GameInput` (tap and back-button events), `Loader` + `LoaderCallback` |
| Audio | `SoundManager` (effects, mute saved), `MusicManager` (music continues across scenes) |
| UI | Main menu, HUD, countdown, pause and game over screens; mute and click-sound buttons; safe area |
| World | `PooledObject` (object-pool member that releases itself), `LoopingScroll` (parallax) |
| Data | `DifficultySO`, `AudioClipRefsSO` |
| Demo | `World/Demo`: tap the falling coins before they reach the bottom. It exercises every system above; delete it when your game starts |
| Settings | URP 2D (and a URP 3D asset for 3D games), portrait 1080x1920 canvas, IL2CPP ARM64, Optimized Frame Pacing, Good Latency audio, trimmed physics matrix, gameplay and UI sprite atlases |
| Factory | `CLAUDE.md`, `.claude/` settings and hooks, `.github/factory.yml`, PR template, `docs/specs`, `docs/plans`, `docs/adr` |
| Tests | EditMode tests in `Assets/_Project/Tests/EditMode` |

## Credits

- UI, icons, coin sprites and font: [Kenney](https://kenney.nl) UI Pack, Game Icons, Jumper Pack and Kenney Fonts (CC0)
- Sound effects: Kenney Digital Audio and Interface Sounds (CC0)
- Music: "Quirky Runner" from [OpenGameArt](https://opengameart.org) (CC0)
