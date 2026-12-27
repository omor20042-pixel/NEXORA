NEXORA SURVIVAL — Unity 6 Android Offline Game Prototype
==========================================================

এই প্রজেক্টটি 2D top-down offline battle-survival game prototype।

Android:
- App name: NEXORA Survival
- Package ID: com.nexora.battleroyale
- Target SDK: 35
- Screen: Landscape
- Unity project version: Unity 6 (6000.x)

Gameplay:
- Main Menu, Play, Pause, Restart ও Main Menu
- Top-down 2D arena, roads, buildings ও trees
- Mobile movement joystick
- Hold-to-fire button; nearest enemy auto-target
- Enemy AI, health, kills ও ammo
- Reload এবং medkit
- Ammo/medkit loot auto-pickup
- Shrinking Safe Zone এবং outside-zone damage
- 5 waves; শেষ wave clear করলে BOOYAH
- Player health শেষ হলে GAME OVER

Controls:
- বাম পাশের MOVE pad ধরে টেনে player চালান।
- FIRE ধরে রাখলে নিকটতম enemy-কে গুলি করবে।
- RELOAD চাপলে magazine reload হবে।
- MEDKIT চাপলে health 40 পর্যন্ত বাড়বে।
- PAUSE চাপলে game pause হবে।

Build:
- Unity Cloud Build target: NEXORA Android
- Branch: main
- Scene: Assets/NEXORA/Scenes/TrainingArena.unity
- Editor builder scene-এ BattleSurvival2D entry point যোগ করে।
- Unity project import/compile ও Android build সফল হয়েছে কি না Build Log-এ যাচাই করতে হবে।

সীমাবদ্ধতা:
- এটি offline single-player prototype; online multiplayer বা 50-player match নয়।
- Art primitive shapes দিয়ে তৈরি; commercial quality character animation/model নয়।
- Unity Editor-এ এই source code compile/run করে এখানে পরীক্ষা করা সম্ভব হয়নি।
- তাই APK সফলভাবে তৈরি ও ফোনে চলবে—এটি এখনো নিশ্চিত নয়।
