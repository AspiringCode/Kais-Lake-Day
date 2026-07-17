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

Testing, graybox generation, and WebGL build commands are added as those workflows land.
