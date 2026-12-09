BREAKOUT MODIFICATION - based on professor's BreakoutStep1

Open BreakoutStep1.sln in Visual Studio 2022. Requires the .NET 9 SDK (your starter already targets .NET 9). MonoGame framework/content packages remain version 3.8.6. Select BreakoutStep1 as Startup Project. Restore packages, then F5.

Controls:
Left/Right or A/D: paddle
Space or Up: launch; continue after a level clear; restart after win/loss
R: restart the entire game
Escape: quit

Three lives, three levels. One point per destroyed block. Warm-tinted blocks need two hits; a first hit changes their texture. Later levels increase speed from 260 to 325 to 390 pixels/sec and reduce paddle width from 112 to 96 to 80 pixels. Clear all three levels to win; missing three balls loses. Lives carry across levels.

Read Documentation/TechnicalBrief.txt and Documentation/TestChecklist.txt before submitting. A patch diff is included to compare against the supplied starter. The source is based on the Step1 folder in the provided archive; it is not presented as a Step3 baseline.

If Windows blocks local tools again, open PowerShell in this folder and run:
Unblock-File .\BreakoutStep1\.config\dotnet-tools.json
Unblock-File .\MonoGameLibrary\.config\dotnet-tools.json

The framework/content build package version was already 3.8.6; both tool manifests are now aligned to it. For tool restore failures, run dotnet tool restore from each project folder and inspect the first error. Keep .config folders when sharing the source.

Run graphics-independent checks from this folder:
dotnet run --project Tests/RulesChecks.csproj

This workspace has no .NET SDK or Windows graphics runtime. The included C# checks have NOT been executed here. Project XML, source/content references, layouts, and an independent Python numeric model of the swept collision math were checked. Launch and play-test on Windows before submission. No screenshots or claimed play-test results are fabricated.

To inspect the work:
1. Run the game and test paddle top/edge returns.
2. Hit a warm brick twice: only the second hit scores.
3. Miss three balls and restart.
4. Clear levels and confirm faster balls/smaller paddle.
5. Verify final win state and replay.
6. Record results in Documentation/TestChecklist.txt.

Assets and MonoGameLibrary come from the supplied professor archive. Modified/new gameplay code and documentation were developed with ChatGPT assistance. Review and understand the source, personalize the technical brief if requested, and follow your course disclosure requirements.
