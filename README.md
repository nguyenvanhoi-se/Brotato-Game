# Game Brotato

**A single-player 2D survival game built in Unity and inspired by Brotato.** In this university project, you move through four arenas, aim with the mouse, and survive waves of enemies while your weapon fires automatically. A separate combat arena lets you test Gun, Melee, and Mage builds.

![Main menu concept with the three combat styles and the Forest arena](demos/brotato-main-menu/screenshots/concept-b-720p.png)

*Main menu concept from the [web demo](demos/brotato-main-menu/README.md).*

## Quick start

1. In Unity Hub, install the Unity Editor version listed in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). The current branch uses **6000.3.22f1**.
2. Clone the repository.

   ```bash
   git clone https://github.com/nguyenquanghuy12052005/game_brotato.git
   ```

3. In Unity Hub, add the cloned `game_brotato` folder containing `Assets`, `Packages`, and `ProjectSettings`. Open it and wait for packages and assets to import.
4. In Unity's Project window, open **Assets → Scenes → GameScene**, then press **Play**. To start from the menu, open **MainMenu** instead and click **Bắt đầu** (Start).

The checked-in [scene list](ProjectSettings/EditorBuildSettings.asset) starts a build in `GameScene`. To make the menu the entry point for a local build, open **File → Build Profiles → Scene List** and put `MainMenu` first while keeping `GameScene` enabled.

## Gameplay

### Survival run

Survive the timer in **Forest → Moon → Inferno → Tundra**. The checked-in scene uses one 30-second wave per arena and allows up to 10 living enemies at a time. Between arenas, the game clears the remaining enemies, moves you to the next arena, and restores your HP. Clear Tundra to win. If your HP reaches zero, the run ends. Select **Play Again** to start a fresh run.

### Combat and progression

Open `Gameplay.unity` to try the shared progression system. Defeat enemies to gain XP, choose a combat style and specialization at level 4, and build toward two skill cores and an ultimate. The trial supports up to 50 levels and pauses combat when upgrade cards are available.

| Style | Build identity |
| --- | --- |
| **Gun** | Ranged fire, critical hits, and projectile upgrades such as ricochet and piercing. |
| **Melee** | Close-range strikes, life steal, and special attacks. |
| **Mage** | Fire, Ice, Light, and Dark specializations with elemental effects and bonus XP. |

### Controls

| Input | Action |
| --- | --- |
| **W A S D** | Move. |
| **Mouse** | Aim ranged attacks. Basic attacks trigger automatically. |
| **Q / E / R** | Use unlocked abilities in `Gameplay`. The standalone `Magical` scene uses **Q** for its active skill and **E** for its ultimate. |
| **N / M** | In `GameScene`, skip the current wave or jump to the next arena for testing. |

## Unity scenes

| Scene | What to try |
| --- | --- |
| [GameScene](Assets/Scenes/GameScene.unity) | The main survival run, with a health and timer HUD, victory, and retry. |
| [MainMenu](Assets/Scenes/MainMenu.unity) | Vietnamese menu, settings, and guide. **Bắt đầu** opens Forest. **Chơi tiếp** (Continue) is currently disabled. |
| [Gameplay](Assets/Scenes/Gameplay.unity) | Gun, Melee, and Mage progression, upgrade cards, and practice enemies. |
| [GunSkillTest](Assets/Scenes/GunSkillTest.unity), [HexcoreSkillPreview](Assets/Scenes/HexcoreSkillPreview.unity), [Magical](Assets/Scenes/Magical.unity) | Preview individual weapons, melee animations and effects, and mage abilities. |
| [CharacterProgressionTest](Assets/Scenes/CharacterProgressionTest.unity) | A second test arena for the shared combat and progression controller. |
| [AudioPreviewScene](Assets/Scenes/AudioPreviewScene.unity) | Audition sound cues and compare variations alongside combat previews. Keep the `demos/brotato-audio` folder in the checkout. |

## Project structure

The project uses **C#**, **Unity 2D**, **URP**, and the **Unity Input System**.

| Path | Contents |
| --- | --- |
| [Assets/Scripts](Assets/Scripts) | Gameplay state, player and enemy behavior, weapons, abilities, waves, and UI. |
| [Assets/Scenes](Assets/Scenes), [Assets/Prefabs](Assets/Prefabs) | Playable scenes, test arenas, and reusable objects. |
| [Assets/Art](Assets/Art), [Assets/Tilesets](Assets/Tilesets), [Assets/Resources](Assets/Resources) | Sprites, tiles, effects, audio, and other runtime assets. |
| [Assets/Editor](Assets/Editor) | Editor tools for configuring scenes and checking combat behavior. |
| [demos](demos), [docs](docs) | Web previews and development documentation. |

In the main scene, `GameManager` handles game states and retry, `WaveManager` runs the timer, `MapManager` switches arenas, and `EnemySpawner` enforces the enemy cap. The progression arena uses `CharacterProgressionTest` to coordinate the three styles and `GameplayProgressionRules` to configure XP and upgrade milestones.

## Development status

The four-arena survival run and the three-style progression arena are available as separate scenes. Integrating progression into the survival run, balancing a full run, and validating a standalone build remain open.

- [Gameplay progression and tuning](docs/HUONG_DAN_GAMEPLAY_EXP.md)
- [Weapon testing guide](docs/HUONG_DAN_TEST_SUNG.md)
- [Unity audio preview guide](docs/HEXCORE_UNITY_AUDIO_PREVIEW.md)
- [Original project roadmap](ke_hoach_do_an_game_2d_brotato_like.md)

## Asset credits

- **Kenney** artwork packs. [Top-down Shooter](kenney_top-down-shooter/License.txt) · [Roguelike RPG](kenney_roguelike-rpg-pack/License.txt) · [Extended Enemies](kenney_platformer-art-extended-enemies/license.txt)
- **Roboden** tilesets. [Tileset license](Assets/Tilesets/Roboden/LICENSE.txt)
- **PixelFX** effects and other melee art sources. [PixelFX license](Assets/Art/Mage/PixelFX-LICENSE.txt) · [Melee asset credits](docs/Melee/HEXCORE_ASSET_SOURCE_LICENSES.md)
- **Audio preview** samples and Foley. [Audio source credits](demos/brotato-audio/LICENSES.md)
