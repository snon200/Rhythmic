# Rhythmic

Procedurally generated rhythm runner in Unity. The game reads songs from the device, analyzes the spectrum, and spawns notes and obstacles that you jump or swipe through. Scores go to a Firebase leaderboard.

<img width="2048" height="921" alt="image" src="https://github.com/user-attachments/assets/4a004e11-0b5a-4d74-8caa-47a4fb1058ee" />

## Links

- [Snon Apps on Google Play](https://play.google.com/store/apps/dev?id=8134158059265445905) (Rhythmic is published under this developer account)

## Gameplay

- Load music from local storage (Android storage permission on first launch)
- Notes spawn from volume/tone changes in the track
- Easy / Medium / Hard change note speed, HP, and obstacle size
- Username, high scores, and settings persist with PlayerPrefs
- Online leaderboard via Firebase Realtime Database

## Project

- Engine: Unity 2019.2
- Company: Acappella Games
- Product name: Rhythmic
- Android application ID: `com.AcappellaGames.Rhythmic`
- Gameplay scripts: `Assets/scripts/` (`MenuScript`, `NoteSpawner`, `PlayMusic`, `DifficultySettings`, `Leaderboard`)

## Open in Unity

1. Install Unity 2019.2.17f1 (this project is on an older editor).
2. Open this folder as a Unity project.
3. Configure Firebase if you need live leaderboards; without keys, local play still works after granting storage access.

APKs, AABs, debug symbol packages, and Android keystores are not in this repo. GitHub may warn about a large Firebase native plugin under `Assets/Plugins/`.
