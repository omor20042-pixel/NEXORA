NEXORA — Unity 6 Android Offline 3D Training Prototype
======================================================

প্রজেক্ট:
- নাম: NEXORA
- Package ID: com.nexora.battleroyale
- Unity Editor: 6000.0.40f1
- Android Minimum SDK: 23
- Android Target SDK: 35
- Screen Orientation: Landscape

বর্তমান গেমপ্লে:
- Offline third-person 3D shooting training
- Player soldier ও third-person follow camera
- Mobile MOVE ও AIM touch pad
- FIRE, SCOPE ও RELOAD controls
- Ammo ও player health HUD
- Practice targets, damage এবং respawn
- Training ground, buildings, barricades ও trees

গুরুত্বপূর্ণ সীমাবদ্ধতা:
- এটি এখনো পূর্ণ Free Fire-ধরনের Battle Royale নয়।
- Online multiplayer, 50-player match, lobby, character selection, emotes, events, vehicles ও advanced animations এখনো তৈরি হয়নি।
- Soldier ও environment primitive 3D shapes দিয়ে তৈরি; commercial-quality models/animations নয়।
- Unity Editor দিয়ে C# compile, Android APK build এবং ফোনে gameplay test আলাদাভাবে করতে হবে।
- GitHub Project Preflight কেবল project files, JSON ও settings-এর কিছু static check করে; এটি Unity compilation বা APK build নয়।

Build Scene:
Assets/NEXORA/Scenes/TrainingArena.unity

Scene bootstrap:
Assets/NEXORA/Scripts/Core/BattleSurvival2D.cs

Training runtime:
Assets/NEXORA/Scripts/Core/RuntimeMatch.cs

Unity Editor scene preparation:
Assets/Editor/NEXORAProjectBuilder.cs
