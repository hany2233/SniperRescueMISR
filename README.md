# SniperRescue_MISR - Full Unity Project (Ready for Cloud Build)

This package contains a ready-to-edit Unity project skeleton prepared for Android (Landscape).
It includes cartoonified daytime backgrounds, your hostage sprites, simple audio clips, and scripts.

IMPORTANT: To build an APK via Unity Cloud Build you must push the ENTIRE project folder (the parent folder that contains Assets and ProjectSettings) to a Git repository (GitHub recommended).

Files included:
- Assets/Resources/
  - hostage_sprite_1.png
  - hostage_sprite_2.png
  - bg_cairo_day_cartoon.png
  - bg_giza_day_cartoon.png
- Assets/Scripts/
  - PlayerSniper.cs
  - Hostage.cs
  - TargetDummy.cs
  - GameManager.cs
  - LevelTimer.cs
- Assets/Audio/
  - gun_shot.wav
  - hostage_cheer.wav
- ProjectSettings/ProjectVersion.txt

Follow the instructions inside the earlier README for setting up scenes and UI in Unity Editor (you will need access to a PC or a cloud Unity editor to finalize scene assignments and build settings), or you can push as-is to GitHub and configure Unity Cloud Build to attempt a build (you may need to assign scenes in ProjectSettings/EditorBuildSettings.asset from the editor).

If you want, I can now upload this ZIP for you to download directly on your phone. After downloading:
1. Unzip and push the folder to a Git repo (GitHub).
2. Use Unity Dashboard -> Cloud Build to connect the repo and start an Android build.
