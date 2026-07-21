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

1. Press Play and walk to every outer edge and along the shoreline.
2. Confirm the camera follows without revealing the default Unity background.
3. Visit a later landmark first and dismiss its friendly reminder.
4. Complete each lesson using one wrong answer before the correct answer.
5. Confirm Kai cannot move while a bubble or badge is open and always regains control afterward.
6. Confirm the next landmark glows and completed landmarks show checks.
7. Confirm the final badge appears and Continue Exploring restores movement.
8. Repeat camera-edge checks in a wide and narrow Game view.
9. Confirm the Console contains no red errors.

Build WebGL to `Builds/WebGL`:

```powershell
& $unity -batchmode -nographics -quit -projectPath . -executeMethod LakeSafe.Kai.Editor.WebGlBuild.Build -logFile 'Logs/webgl-build.log'
```

Open `Builds/WebGL/index.html` through a local HTTP server rather than directly from disk. The WebGL output is generated and is intentionally not committed.
