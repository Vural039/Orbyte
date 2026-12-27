# Orbyte: Game Design Document

Dec 25, 2026 · @Vural

## Overview

The player uses the gravity of planets to guide a spaceship to a wormhole.

| Area | Decision |
| --- | --- |
| Genre | 2D physics-based puzzle |
| Platform | Mobile: Android and iOS |
| Orientation | Portrait |
| Session length | 30 s – 2 min per level |
| Audience | Casual players who enjoy short puzzles |

**Design principles**

- Learn the rule by seeing it: every new mechanic is introduced in an easy level with a short text.
- The same layout always gives the same result; success never depends on luck.
- After a failure, one tap is enough to try again.

## Story and character

An alien stranded far from home tries to get back to its own planet by travelling through wormholes. Every level is one jump, and every level is a galaxy a little closer to home.

- **Main character:** A small, curious alien. It is visible through the ship's window and reacts to every attempt with its facial expression.
- **Storytelling:** 4 screens that tell the story when the game is first opened.
- **Ending:** The last wormhole brings the alien out at its own planet.

## Game loop and controls

A level has two phases: first planning, while time is frozen, then the flight simulation.

1. The level opens: the ship, the wormhole, and the fixed and movable planets are visible.
2. The player drags planets from the inventory or repositions the movable ones.
3. The player presses **Launch**; the ship sets off with the direction and speed shown by the arrow in the level.
4. If the ship enters the wormhole, the level ends and stars are awarded.
5. If the ship crashes, leaves the field or fails to arrive within 15 s, the game returns to planning with the layout kept.

| Action | Result |
| --- | --- |
| Drag from the inventory | Places a planet |
| Drag a placed planet | Moves it |
| Drag back to the inventory | Takes the planet back |
| Hold a planet | Shows its gravity field |
| Stop during flight | Returns to planning |
| Tap the hint button | Shows the full path after a rewarded ad is watched |

## Physics, planets and inventory

Only planets and black holes affect the ship; these objects do not affect each other. This keeps the outcome readable.

- Gravitational acceleration: a = G × M / r², directed towards the planet's centre.
- Every planet has a limited, visible area of effect.
- The inventory is specific to each level; the player does not have to use every planet provided.
- Planets cannot be placed on top of each other or on the ship's starting point.

| Object | Behaviour | Introduced in level |
| --- | --- | --- |
| Small planet | Weak pull, fine steering | 1 |
| Big planet | Strong pull, sharp turns | 3 |
| Fixed planet | Cannot be moved | 6 |
| Asteroid | Does not pull; destroys the ship on impact | 8 |
| Repulsor planet | Pushes the ship away | 15 |
| Black hole | Very strong pull; swallows a ship that gets close | 16 |
| Small wormhole | A fixed entrance–exit pair; the ship continues from the exit with the same speed and direction. Cannot be placed from the inventory | 17 |

## Level design and progression

The first release targets 3 worlds and 30 levels.

| World | Levels | Focus |
| --- | --- | --- |
| 1 | 1–6 | Dragging, gravity, bending the trajectory |
| 2 | 7–14 | Asteroids, chaining more than one planet |
| 3 | 15–30 | Repulsor planet and black hole |

**Star system:** reaching the wormhole, collecting the crystal along the way and finishing with a set number of planets each award one star.

**Difficulty:** The number of planets increases first, then the margin of error for the correct layout narrows. At least one solution of every level is tested by hand.

## Interface, visuals and audio

Most of the screen is the play field; the inventory is at the bottom, within reach of the thumb.

- **Game screen:** inventory and Launch button at the bottom; level number, restart, hint and pause at the top.
- **Other screens:** main menu, world/level map, level complete, settings.
- **Visual style:** simple 2D cartoon; dark space background, brightly coloured planets. A planet's size conveys the strength of its gravity.
- **Feedback:** the ship leaves a trail in flight; the trail of the previous attempt remains, faded.
- **Audio:** calm ambient music; effects for placement, launch, crash and wormhole.

## Technical plan and scope

The game is developed with Unity 2D and C#; the gravity code from the old Orbyte prototype can serve as a starting point.

- Ship movement runs on our own calculation inside `FixedUpdate`, so the same layout produces the same path.
- Levels are stored as `ScriptableObject`s: ship position and speed, wormhole, planets, inventory.
- Progress is stored on the device; the first release has no server.

**Stages**

- [x] Prototype: one ship, one planet, drag and launch
- [x] Core: inventory, wormhole, failure and retry
- [x] First 10 levels
- [ ] Playtest with friends
- [x] Remaining 20 levels, star system, menus
- [x] Audio and visual polish
- [ ] Rewarded ad integration and store preparation

## Decisions

- [x] Can planets be moved during flight? No, the game should remain a puzzle.
- [x] Will there be a trajectory preview? Yes. A path line that fades with distance is visible at first; watching a rewarded ad for a hint reveals the full path.
- [x] Does the player set the ship's initial speed? No.
- [x] What will the game be called? Orbyte.
- [x] Revenue model: free, with rewarded ads.
