# Test Unity

A Unity 6 (6000.5) 2D sample with a main menu and three self-contained demos. The app boots from `Bootstrap`, then loads scenes additively through a shared loading screen.

**Renderer:** Universal Render Pipeline (2D)  
**Targets:** Windows, Android, iOS, Web (desktop and mobile)

## Getting started

1. Open the project in **Unity 6000.5.4f1**.
2. Make sure `Assets/Scenes/Bootstrap.unity` is first in **File > Build Settings**.
3. Press Play. The bootstrap scene initializes persistent services and loads **Main Menu**.

From the menu you can open any demo and return with the back button.

## Scenes

| Scene | Purpose |
| --- | --- |
| `Bootstrap` | Entry point. Creates persistent managers, then loads Main Menu. |
| `Loading` | Overlay with a progress bar. Loaded additively during scene changes. |
| `MainMenu` | Hub with buttons for the three demos. |
| `AceOfShadows` | Card stack animation. Cards fly from one deck to another along a spline. |
| `MagicWords` | Dialogue viewer. Fetches lines and avatars from a remote API. |
| `PhoenixFlame` | Fire VFX showcase. |

## Architecture

Persistent objects live on the bootstrap scene (`DontDestroyOnLoad`):

- **`GameSceneManager`** — additive load/unload with a minimum loading duration. Unloads the previous gameplay scene, keeps Bootstrap alive, and reports progress to `LoadingScreen`.
- **`SceneServicesEnforcer`** — with multiple scenes loaded, only the active scene’s cameras, audio listeners, and event systems stay enabled.
- **`NetworkService`** — UnityWebRequest helpers for JSON and textures.

```
Bootstrap  →  MainMenu  →  AceOfShadows | MagicWords | PhoenixFlame
                 ↑                              │
                 └──────── back button ─────────┘
```

## Demos

### Ace of Shadows

A 52-card source deck is duplicated until the configured count (default **144**). Only the top N cards stay visible in the stack.

`CardFlier` pulls the top card, plays `SplineAnimate` along a `DynamicSpline` path, then adds it to the destination deck. Deck counts update in the UI.

Key types: `Card`, `CardDeck`, `CardDeckData`, `CardFlier`, `DynamicSpline`, `UIDeckCounter`.

### Magic Words

`DialogueManager` downloads JSON from:

`https://private-624120-softgamesassignment.apiary-mock.com/v3/magicwords`

It loads speaker avatars, maps tokens such as `{laughing}` to emoji, and shows one line at a time. Click / tap advances. Speakers appear on the left or right from the API `position` field.

Key types: `DialogueManager`, `DialogueActor`, `MagicWordsData`, `NetworkService`.

### Phoenix Flame

A visual-effects scene using the PolyOne fire prefabs. Includes an FPS counter for a quick performance check.

## Script layout

```
Assets/Scripts/
  Core/          Bootstrap, scene loading, networking, splines, singletons
  Cards/         Deck, card view, flying animation, ScriptableObject data
  UI/            Menu, loading screen, dialogue, HUD
  Editor/        DynamicSpline inspector tools
```

Reusable prefabs and data live under `Assets/Resources/` (`Card`, `CardDeck`, `CardDeckData`, fire effects, fonts).
