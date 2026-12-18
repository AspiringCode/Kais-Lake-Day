# Kai's Lake Day

[Play Kai’s Lake Day](https://kais-lake-day.vercel.app/)

## AI disclosure

I used AI to generate images for Kai’s Lake Day. The website that hosts the game was also AI-generated. I asked the AI to build the Unity game for WebGL (I made the game, I used it to learn how to export using WebGL)

Unity/WebGL foundation for the first LakeSafe Initiative water-safety game. The current milestone is a tested pixel-art playable campaign with three learning stages: Ready to Go, Eyes Up, and Help Safely.

## Editor

- Unity `6000.0.39f1`
- WebGL Build Support

## Commands

Run all commands from the repository root. Generated logs and test results are ignored by Git.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.0.39f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -projectPath . -logFile 'Logs/import.log'
```

Run Edit Mode tests:

```powershell
& $unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults 'TestResults/editmode.xml' -logFile 'Logs/editmode.log'
```

Run Play Mode tests:

```powershell
& $unity -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults 'TestResults/playmode.xml' -logFile 'Logs/playmode.log'
```

Regenerate the campaign content and pixel-art scene:

```powershell
& $unity -batchmode -nographics -quit -projectPath . -executeMethod LakeSafe.Kai.Editor.KaiProjectBootstrap.Generate -logFile 'Logs/bootstrap.log'
```

After generation, open `Assets/Kai/Scenes/KaiLakeDayGraybox.unity` in Unity.

Generation requires the committed art folders under `Assets/Kai/Art/ThirdParty/RetroPixelArt` and `Assets/Kai/Art/Original`. The third-party Retro Pixel Art source and raw sprites are retained only for this private repository; do not publish or redistribute them separately without a new rights review. See `Assets/Kai/Art/ThirdParty/RetroPixelArt/PROVENANCE.md` before any release.

## Manual smoke checklist

1. Confirm the environment-pack provenance and bundled terms before testing a release build.
2. Regenerate and open `KaiLakeDayGraybox`; confirm the Console has no red errors.
3. Walk the reachable map at 16:9, 16:10, and 4:3; check for no Unity background, tile gaps, or visible seams.
4. Confirm paths, water, trees, rocks, and decorations form a coherent lake environment.
5. Walk Kai behind and in front of tall scenery; confirm the sorting looks natural.
6. Confirm Kai matches the approved reference and has correct idle/walk animation in up, down, left, and right directions.
7. Confirm Kai cannot cross water, trees, rocks, or landmark bodies, while every lesson trigger remains reachable.
8. Complete both questions at each of the three landmarks.
9. Try every unsafe answer once; confirm the supportive retry does not add score, progress, or a recap entry.
10. Complete runs for Prepared Protector, Thoughtful Lake Steward, Helpful Trail Guide, and LakeSafe Champion.
11. For every outcome, confirm the distinct illustration, action, title, palette, and cinematic line are correct.
12. Confirm each ending illustration is original, contains no baked-in text, and has no copied reference-game elements.
13. Expand `What Kai learned`; confirm the personalized safe-choice recap is accurate, ordered, readable, and excludes unsafe attempts.
14. Use Continue Exploring and confirm Kai can move again.
15. Use Replay and confirm the campaign restarts with no stale progress.

Build WebGL to `Builds/WebGL`:

```powershell
& $unity -batchmode -nographics -quit -projectPath . -executeMethod LakeSafe.Kai.Editor.WebGlBuild.Build -logFile 'Logs/webgl-build.log'
```

Open `Builds/WebGL/index.html` through a local HTTP server rather than directly from disk. The WebGL output is generated and is intentionally not committed.
