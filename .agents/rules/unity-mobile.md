---
trigger: glob
globs: "**/*.cs"
description: Unity 6 mobile performance, shared single/multiplayer architecture, and localization standards for Lukamari.
---

# Unity 6 Mobile C# Rules (Lukamari)

- **Zero Per-Frame Allocations**: Never allocate memory (`new`, LINQ queries, `foreach` over non-struct enumerators, or string concatenation) inside `Update()`, `FixedUpdate()`, or `LateUpdate()`. Cache component references in `Awake()`.
- **Object Pooling**: Use `UnityEngine.Pool.ObjectPool<T>` for all sound ripple rings, pebble projectiles, footstep dust particles, and floating UI indicators.
- **Unified Input Abstraction**: Keep gameplay logic agnostic of Single-Player vs. Multiplayer. Route all character movement and actions through `IInputProvider` so AI bots and remote network players share identical physics and state transitions.
- **Data-Driven Configuration**: Read map layouts, hiding spot concealment ratings, and star objectives from `LevelConfig` JSON definitions (`docs/lukamari_data_schemas.json`) rather than hardcoding scene values.
- **Localization**: Never hardcode UI strings in C# scripts. Always reference localization table keys supporting both English (`en`) and Nepali (`ne`).
