# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Unity 6 (6000.0.73f1) 2D game using the Universal Render Pipeline (URP). A top-down collectables game where the player collects items, avoids enemies, and must finish before the timer runs out.

## Development

Open and run the project through the **Unity Editor** (Unity 6000.0.73f1). There is no CLI build command — all building, testing, and running is done inside the Unity Editor.

- Play the game: open `Assets/Scenes/SampleScene.unity` and press Play in the Editor.
- Scene 0 is the Main Menu; Scene 1 is the gameplay scene.
- Scripts live in `Assets/` (no subdirectory organization yet).

## Architecture

### Game State — `GameController.cs` (static class)
Central authority for all game state. Holds `score`, `lives`, `timer`, `collectableCount`, and `tempoFinal`. The `gameOver` property is a computed bool that becomes true when any end condition is met (all collectables gathered, lives reach 0, or timer hits 0). All scripts read from and write to this class directly. `Init()` must be called before loading the gameplay scene (done by `MenuActions`).

### Scene Flow
- `MenuActions.cs` — attached to the menu UI. Calls `GameController.Init()` then loads Scene 1. Also handles ESC-to-menu from any scene.
- `UIManager.cs` — drives the HUD (score/timer/lives via TextMeshPro) each `FixedUpdate`. Also detects the `gameOver` transition and activates the end-game panel, writing the final result text.

### Gameplay Objects
- `PlayerMovement.cs` — moves via `Rigidbody2D.MovePosition` using arrow/WASD axes. On `OnTriggerEnter2D` with tag `"Coletavel"`, plays a sound, calls `GameController.Collect()`, and destroys the collectable.
- `EnemyMovement.cs` — horizontal patrol between ±`distancia` from spawn origin. Stops when `GameController.gameOver`. On trigger with tag `"Player"`, calls `GameController.TakeDamage()`.

### Key Tags
- `"Coletavel"` — collectible objects (must be set in Unity Inspector on each prefab).
- `"Player"` — the player GameObject.

### Audio
Player has an `AudioSource` component; the collection sound is played directly via `audio.Play()` in `PlayerMovement`. The explosion sound asset is `Assets/478278__joao_janz__8-bit-explosion-1_5.wav`.
