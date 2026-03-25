# 🚀Orbyte

A physics-based 2D game where the player launches a ball and uses gravitational forces from nearby objects to navigate through space and reach a target.

## 🎮 Gameplay

* Player launches a ball with an initial velocity
* Gravity objects (planets) pull the ball based on distance
* The trajectory is dynamically previewed before launching
* Goal: reach the target using smart positioning and gravity mechanics

---

## 🧠 Core Mechanics

### 1. Gravity System

Each gravity object applies force to the ball:

* Force decreases with distance
* Only active within a certain radius (`pullRadius`)
* Formula used:

```
F ∝ gravityStrength / distance²
```

---

### 2. Trajectory Prediction

The game calculates the future path of the ball before launch using:

* Velocity updates
* Gravity forces
* Linear damping
* Time-based simulation steps

This allows the player to plan shots precisely.

---

### 3. Physics Simulation

Custom simulation loop includes:

* Acceleration: `a = F / m`
* Velocity update
* Damping (drag effect)
* Position update

All calculated manually for preview accuracy.

---

## 🧩 Scripts Overview

### `TrajectoryPreview.cs`

* Simulates and renders predicted path
* Uses `LineRenderer`
* Recalculates every frame
---

<img width="277" height="498" alt="Ekran görüntüsü 2026-03-25 125855" src="https://github.com/user-attachments/assets/2a7a537e-30dd-4cb1-a7ed-f164ecc5fdbd" />


---
<img width="278" height="496" alt="Ekran görüntüsü 2026-03-25 125912" src="https://github.com/user-attachments/assets/b1b988f6-a90d-4cd5-9b01-bb2fd8d34026" />


### `Planet.cs`

* Defines gravity behavior
* Key variables:

  * `gravityStrength`
  * `pullRadius`

### `BallSpawner.cs`

* Controls ball spawning
* Tracks whether a ball is active (`haveBall`)

---

## ⚙️ Configurable Parameters

| Parameter         | Description             |
| ----------------- | ----------------------- |
| `maxPoints`       | Max trajectory points   |
| `timeStep`        | Simulation step size    |
| `gravityStrength` | Pull force of planets   |
| `pullRadius`      | Effective gravity range |

---

## 🛠️ Technical Notes

* Uses `FindObjectsOfType<GravityBall>()` to detect gravity sources
* Only **active objects** are included
* Trajectory is simulated, not using Unity physics engine directly
* Camera bounds limit simulation

---

## ⚠️ Known Limitations

* No bounce system yet
* Uses simple Euler integration (can be improved)
* Performance may drop with too many gravity objects

---

## 💡 Future Improvements

* Add bounce mechanics
* Use more accurate integration (RK4)
* Optimize gravity lookup (spatial partitioning)
* Polish
* More detailed sprites

---

## 📦 Requirements

* Unity 2D project
* Rigidbody2D system
* LineRenderer component

---

## 🧑‍💻 Author

Developed as a physics-based game experiment focusing on gravity simulation and trajectory prediction.
