# Kai's Lake Day

Unity/WebGL foundation for the first LakeSafe Initiative water-safety game. The current milestone is a tested graybox runtime for three story chapters: Ready to Go, Eyes Up, and Help Safely.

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

Regenerate the three story assets and graybox scene:

```powershell
& $unity -batchmode -nographics -quit -projectPath . -executeMethod LakeSafe.Kai.Editor.KaiProjectBootstrap.Generate -logFile 'Logs/bootstrap.log'
```

After generation, open `Assets/Kai/Scenes/KaiLakeDayGraybox.unity` in Unity.

## Manual smoke checklist

1. Generate and open `KaiLakeDayGraybox`.
2. Confirm each `E / Space - Explore` sign is readable at the standard zoom.
3. Walk into one tree, rock, and every landmark body; confirm Kai stops at the visible footprint.
4. Confirm every available landmark still activates before Kai touches its solid body.
5. Choose an unsafe answer, read its supportive retry, and then choose either safe answer.
6. Finish with a dominant theme and verify its title plus the ordered safe-choice recap.
7. Replay with a tied theme total and verify `LakeSafe Champion`.
8. Confirm unsafe attempts never appear in the recap.
9. Continue Exploring and confirm movement returns.
10. Confirm the Console contains no red errors.

Build WebGL to `Builds/WebGL`:

```powershell
& $unity -batchmode -nographics -quit -projectPath . -executeMethod LakeSafe.Kai.Editor.WebGlBuild.Build -logFile 'Logs/webgl-build.log'
```

Open `Builds/WebGL/index.html` through a local HTTP server rather than directly from disk. The WebGL output is generated and is intentionally not committed.
