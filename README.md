<p align="center">
  <img src="docs/banner.png" alt="Orbyte: bend gravity, find the way home">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.3.9f1-000000?logo=unity" alt="Unity 6000.3.9f1">
  <img src="https://img.shields.io/badge/C%23-game%20code-512BD4" alt="C#">
  <img src="https://img.shields.io/badge/platform-Android-3DDC84?logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/levels-30-FF7A59" alt="30 levels">
</p>

**Orbyte** is a 2D physics puzzle game for mobile. A small alien is stranded far from home with no fuel left. Place planets, let their gravity bend the ship's path, and hop from wormhole to wormhole until it gets back.

<p align="center">
  <img src="docs/gameplay.gif" width="324" alt="Placing planets and launching the ship on levels 3, 17 and 28">
</p>

## How it plays

1. **Plan.** Time is frozen. Drag planets from the inventory onto the field; a dotted line previews the start of the path.
2. **Launch.** The ship leaves in the direction of the arrow, and only gravity steers it from there.
3. **Adjust.** If it crashes or drifts away, your layout stays in place and the last path remains as a faint trail.

Each level awards up to three stars: reach the wormhole, collect the crystal, and stay within the planet limit.

| Planning | Flight | Levels |
| :---: | :---: | :---: |
| <img src="docs/planning.png" width="240" alt="Planning phase of level 28"> | <img src="docs/flight.png" width="240" alt="Ship in flight on level 26"> | <img src="docs/levels.png" width="240" alt="Level select with three worlds"> |

## What's out there

| | Object | What it does | First seen |
| :---: | --- | --- | :---: |
| <img src="orbyte_assets/gezegen_kucuk.png" height="36" alt=""> | Small planet | Weak pull for fine corrections | 1 |
| <img src="orbyte_assets/gezegen_buyuk.png" height="36" alt=""> | Big planet | Strong pull for sharp turns | 3 |
| <img src="orbyte_assets/gezegen_sabit.png" height="36" alt=""> | Locked planet | Pulls, but can't be moved | 6 |
| <img src="orbyte_assets/asteroit.png" height="36" alt=""> | Asteroid | No gravity, just something to crash into | 8 |
| <img src="orbyte_assets/gezegen_itici.png" height="36" alt=""> | Repulsor | Pushes the ship away | 15 |
| <img src="orbyte_assets/kara_delik.png" height="30" alt=""> | Black hole | Pulls very hard and swallows anything too close | 16 |
| <img src="orbyte_assets/delik_giris.png" height="30" alt=""> | Portal | Enter green, exit yellow with the same speed and direction | 17 |

## Under the hood

- **Deterministic flight.** The ship doesn't use Unity's physics engine. [`Sim.cs`](Orbyte/Assets/Orbyte/Scripts/Sim.cs) advances it in fixed 0.02 s steps with `a = G·M / r²`, and each body acts only inside its visible ring.
- **One simulation for everything.** The path preview, the real flight and the level checker all run the same code, so the preview matches the flight.
- **Levels are data.** Each of the 30 levels is a `ScriptableObject` holding positions, inventory, star limit and a sample solution.
- **Levels are checked before a build.** The Android build menu first flies every sample solution and stops if one misses the wormhole or the crystal.

## Run it

1. Clone the repository and open the inner `Orbyte/` folder with **Unity 6000.3.9f1**.
2. Open `Assets/Orbyte/Scenes/Oyun.unity`.
3. Set the Game view to a portrait size such as 1080×1920 and press Play.

To build for Android, choose **Orbyte → Android APK Al** in the Unity menu. The result is written to `Orbyte/Builds/Orbyte.apk`. This needs Unity's Android Build Support module.

To check the levels after editing them, choose **Orbyte → Bölümleri Doğrula**.

## Project layout

```
Orbyte/Assets/Orbyte/
├── Scripts/            Sim (physics), Board (field), Game (flow and screens), Ui
├── Resources/Levels/   Level01–Level30
├── Resources/          Sprites, audio, fonts
├── Editor/             Build and level-check menus
└── Scenes/Oyun.unity   The only scene
orbyte_assets/          Original artwork
docs/                   Images used in this README
```

## Status

All 30 levels, the story, menus, sound and saved progress are in, and the game runs on Android. The in-game text is Turkish. Still open:

- [ ] Rewarded ad for the full-path hint (the hint is currently free)
- [ ] iOS build
- [ ] Store release

The full design is in the [game design document](docs/GAME_DESIGN.md).

## Credits

Made by [Vural039](https://github.com/Vural039). In-game typeface: [Inter](https://rsms.me/inter/), SIL Open Font License.
