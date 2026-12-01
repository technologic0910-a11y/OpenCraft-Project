# BetaVoxel Android-ready Unity project

This project now includes the supplied 256x256 terrain atlas at `Assets/Resources/BetaTerrainAtlas.png`.
It is imported at runtime with point filtering and used for block-face UVs. The atlas file is kept
unchanged; no color-key transparency has been applied.

## Open in Unity
- Recommended editor: Unity 2022.3 LTS (Built-in Render Pipeline).
- Open this folder as a Unity project.
- Add a scene with World (`VoxelWorld`), Player (`CharacterController`, `PlayerController`,
  `HungerAndCombat`, `CreativeAndHUD`, `MobileTouchControls`) and a child Camera.
- Assign references as described below and in the earlier starter readme.
- `VoxelWorld.player` should point to Player; assign World to the player scripts.
- Add Directional Light and assign it to `VoxelWorld.sun`.
- Add AudioSource to Player and assign to `HungerAndCombat.audioSource`.
- Add a Canvas Text HUD if desired; assign to `CreativeAndHUD.statusText`.

## Android build
Install Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
Build Settings / Build Profiles > Android > Switch Platform.
Player Settings: ARM64, IL2CPP, Landscape Left, Auto Graphics API or OpenGLES3.
Build as APK. Test on the Galaxy Tab A11+ and adjust chunk render distance if needed.

## WebGL build
Switch platform to WebGL. Start with render distance 2 and test memory/performance.
Host the output over HTTPS with correct compression and `.wasm` MIME type.

## Prototype limitations
This remains an early prototype. The touch UI and atlas wiring are starter implementations.
Atlas tile coordinates are approximate for the supplied terrain sheet and may need visual adjustment.
This is not a compiled APK; Unity Editor + Android toolchain must build it.
The current world does not yet include complete inventory, village generation, bow projectiles,
full Enderman block manipulation, or production greedy meshing/chunk unloading.
