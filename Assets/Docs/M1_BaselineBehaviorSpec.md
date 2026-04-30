# M1 Baseline Behavior Spec

> **Purpose:** Reference document capturing exact pre-overhaul behavior. Every M1 phase must pass against this spec before proceeding.

---

## 1. Scene List & Order

| Build Index | Scene Name | File |
|-------------|-----------|------|
| 0 | Pistons | `Assets/Scenes/Pistons.unity` |
| 1 | Tunnel | `Assets/Scenes/Tunnel.unity` |
| 2 | Over | `Assets/Scenes/Over.unity` |

**Progression:** Linear 0 → 1 → 2 → wraps back to 0.

---

## 2. Player / Rocket Behavior

### 2.1 Thrust
- **Input:** `InputAction` "Thrust" (held)
- **Physics:** `Rigidbody.AddRelativeForce(Vector3.up * 100f * Time.fixedDeltaTime)`
- **Feedback while thrusting:**
  - Plays `mainEngineSFX` via `AudioSource.PlayOneShot()` (only if not already playing)
  - Plays `mainEngineParticles` ParticleSystem (only if not already playing)
- **Feedback when released:**
  - `AudioSource.Stop()`
  - `mainEngineParticles.Stop()`

### 2.2 Rotation
- **Input:** `InputAction` "Rotation" (float axis)
- **Physics:** `transform.Rotate(Vector3.forward * ±100f * Time.fixedDeltaTime)`
  - Rotation frame: freeze Rigidbody rotation → apply → unfreeze
- **Positive input (left):** `ApplyRotation(-rotationStrength)` + left particles
- **Negative input (right):** `ApplyRotation(+rotationStrength)` + right particles
- **No input:** Both side particles stop

### 2.3 Particle Rules
- Only one side particle plays at a time (left OR right)
- Switching direction stops the opposite side first

---

## 3. Collision Behavior

### 3.1 Collision Types (tag-based)

| Tag | Behavior |
|-----|----------|
| `"Friendly"` | `Debug.Log("Everything is looking good!")` — no other effect |
| `"Finish"` | Success sequence |
| Anything else | Crash sequence |

### 3.2 Guard Conditions
- `isControllable == false` → ignore all collisions (set on success/crash)
- `isCollidable == false` → ignore all collisions (debug toggle)

### 3.3 Success Sequence
1. Set `isControllable = false`
2. Stop current audio, play `successSFX` (one-shot)
3. Play `successParticles`
4. Disable `Movement` component (`GetComponent<Movement>().enabled = false`)
5. After `levelLoadDelay` (2s): load next scene (wrap to 0 if past last)

### 3.4 Crash Sequence
1. Set `isControllable = false`
2. Stop current audio, play `crashSFX` (one-shot)
3. Play `crashParticles`
4. Disable `Movement` component
5. After `levelLoadDelay` (2s): reload current scene

---

## 4. Level Flow

| Action | Implementation |
|--------|---------------|
| Next Level | `SceneManager.GetActiveScene().buildIndex + 1` (wrap to 0) |
| Reload Level | `SceneManager.GetActiveScene().buildIndex` (reload same) |
| Wrap Behavior | If `nextScene == SceneManager.sceneCountInBuildSettings`, reset to 0 |

---

## 5. Debug Controls

| Key | Location | Action |
|-----|----------|--------|
| `L` | `CollisionHandler.Update()` | Load next level immediately |
| `C` | `CollisionHandler.Update()` | Toggle `isCollidable` on/off |
| `Escape` | `QuitApplication.Update()` | `Application.Quit()` |

---

## 6. Environmental Objects

### Oscillator
- Generic component: `Oscillator.cs`
- Moves object along `movementVector` using `Mathf.PingPong(Time.time * speed, 1f)`
- Lerps between `startPosition` and `startPosition + movementVector`
- No dependencies on other gameplay scripts

---

## 7. Architecture Coupling Map (Pre-Overhaul)

```
CollisionHandler ──direct GetComponent──▶ Movement (disables it)
CollisionHandler ──direct tag check──▶ "Friendly" / "Finish" strings
CollisionHandler ──direct SceneManager──▶ LoadScene()
Movement ──direct InputAction refs──▶ Input System
Movement ──direct AudioSource/ParticleSystem──▶ Feedback
```

**Key coupling issues to resolve:**
1. `CollisionHandler` directly disables `Movement` via `GetComponent<Movement>().enabled`
2. Tag strings hardcoded in `OnCollisionEnter` switch
3. Level loading logic embedded in collision handler
4. No game state concept — state is implicit via `isControllable` bool
5. Input, physics, and feedback all in one `Movement` class

---

## 8. Regression Checklist

Use this checklist after each M1 phase. All items must PASS.

### 8.1 Movement
- [ ] Thrust applies upward force when input held
- [ ] Thrust audio plays while holding (no overlap)
- [ ] Thrust particles play while holding
- [ ] Thrust audio stops and particles stop on release
- [ ] Rotation left applies correct direction with left particles
- [ ] Rotation right applies correct direction with right particles
- [ ] Only one side particle active at a time
- [ ] No rotation input stops both side particles

### 8.2 Collisions
- [ ] "Friendly" tag collision logs message, no other effect
- [ ] "Finish" tag collision triggers success sequence
- [ ] Any other collision triggers crash sequence
- [ ] Success: audio stops, success SFX plays, success particles play
- [ ] Crash: audio stops, crash SFX plays, crash particles play
- [ ] After success/crash, player cannot move (movement disabled)
- [ ] Double-collision guard works (no re-trigger after first hit)

### 8.3 Level Flow
- [ ] Next level loads after success delay (2s)
- [ ] Current level reloads after crash delay (2s)
- [ ] After last level, wraps to first level (index 0)
- [ ] Scene order: Pistons → Tunnel → Over → Pistons (loop)

### 8.4 Debug
- [ ] L key loads next level immediately
- [ ] C key toggles collision on/off
- [ ] Escape key quits application

### 8.5 Oscillator
- [ ] Oscillating objects move back and forth as before
- [ ] No regression in oscillation speed or range

---

## 9. Constants Reference (Preserve These)

| Constant | Value | Location |
|----------|-------|----------|
| `thrustStrength` | 100f | `Movement.cs` |
| `rotationStrength` | 100f | `Movement.cs` |
| `levelLoadDelay` | 2f | `CollisionHandler.cs` |
| Tag: Friendly | `"Friendly"` | Scene objects |
| Tag: Finish | `"Finish"` | Scene objects |
