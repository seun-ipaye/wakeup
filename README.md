# Wake Up! -- Return 0; Interactive
A COMP3770 Game Development Project from University of Windsor

[Game Website](https://emilylynne77.github.io/wakeup_game-card/)

[Game Website GitHub Repo](https://github.com/EmilyLynne77/wakeup_game-card)

## Download the Game

Download the latest build here:
[Wake Up!](https://github.com/seun-ipaye/wakeup/releases/tag/v1.0.0)

**Installation and Running:**
- Download the Wake Up.zip file attached in the above link.
- Extract the ZIP file.
- Open the extracted folder.
- Run the Wake Up Game.exe executable to start the game.

## Game Design Document, Technical Design Document, & SharePoint
[GDD File](https://uwin365.sharepoint.com/:b:/r/sites/COMP3770-1-R-2026F-Game07/Shared%20Documents/Forms/AllItems.aspx?id=%2Fsites%2FCOMP3770%2D1%2DR%2D2026F%2DGame07%2FShared%20Documents%2FGame07%20%2D%20Final%20Submission%2FCOMP%203770%20%2D%20Milestone%205%20%2D%20GDD%2Epdf&parent=%2Fsites%2FCOMP3770%2D1%2DR%2D2026F%2DGame07%2FShared%20Documents%2FGame07%20%2D%20Final%20Submission&p=true&share=cQqD7c%2D2qRpxQp0YkavwNT32EgUB74Kmq65%5F%2DdhHo6XSF1KOSw)

[TDD File](https://uwin365.sharepoint.com/:b:/r/sites/COMP3770-1-R-2026F-Game07/Shared%20Documents/Forms/AllItems.aspx?id=%2Fsites%2FCOMP3770%2D1%2DR%2D2026F%2DGame07%2FShared%20Documents%2FGame07%20%2D%20Final%20Submission%2FCOMP3770%20%2D%20M5%20%2D%20TDD%2Epdf&parent=%2Fsites%2FCOMP3770%2D1%2DR%2D2026F%2DGame07%2FShared%20Documents%2FGame07%20%2D%20Final%20Submission&p=true&share=cQp%5Fha5llEbvRrdftKBRS6JFEgUBLoS%2DMzhk5ZcH2ceNQBMb5w)

[SharePoint](https://uwin365.sharepoint.com/sites/COMP3770-1-R-2026F-Game07/Shared%20Documents/)

## Vision
Wake Up! is a 3D psychological horror game about completing a morning routine while identifying anomalies (strange occurrences) to determine whether the player is actually awake or still dreaming.
The player must observe their surroundings, complete their morning tasks, and decide whether to continue their routine and leave for work or go back to bed. By the end of the experience, the player should have a greater appreciation for how ordinary responsibilities can become stressful when combined with fatigue, guilt, uncertainty, and the fear of making the wrong decision.

## Parameters
We picked five parameters that shape how Wake Up! feels to play, and each one has a target we can check in playtesting.

Realism: The house is semi-realistic, dimly lit, and built at real-world scale. The player walks at about 2.5 m/s with no sprint and a 70–80° field of view. Keeping “normal” believable is what makes an anomaly stand out.
Difficulty: Each morning has either no anomaly or exactly one, and the chance rises from about 50% on day 1 to 80% on day 5. Going back to bed repeats the day, but only twice, and a new player should need around 2–4 attempts to win.
Tension: There are no enemies or jump scares. The unease comes from not knowing whether something is wrong, and we’re aiming for an average survey rating of about 3.5/5.
Time Pressure: A wall clock is the only timer, with no countdown on screen. Each morning lasts about 4 minutes, which is enough to look around but not enough to relax.
Accessibility: A first-time player should be able to finish the tutorial day without any text instructions, using only W/A/S/D, the mouse, and E.

## Project Scope
The scope of Wake Up! will have to be limited, due to constraints of time and limited team members. The game will have about 5 morning tasks, 10-15 anomalies in a single map, and will include simple object interactions. It will be released for Windows PC as a single-player experience, and will not be ported to console platforms. Game assets will be created in-house mainly, but audio and some textures will be acquired from 3rd-party sources.

## In-and-Out Formalization

### Inputs
The game inputs were formalized as:
`Inputs = (P, S, G)`
- **P** – Player action
- **S** – Current game state
- **G** – Game parameters

### Game State
The game state was defined as:
`S = (D, M, K, T, A)`
Where:
- **D** – Current day
- **M** – Current map state
- **K** – Tasks for the current day
- **T** – Current timer value
- **A** – Selected anomaly

### Game Parameters
The game parameters were defined as:
`G = (D_max, PA, T_max, K_r)`
These control the maximum number of days, anomaly probability, timer limit, and required number of tasks.

### Outputs
The outputs were formalized as:
`Outputs = (S + 1, F, W, L)`
- **S + 1** – Updated game state
- **F** – Player feedback, such as visuals, sounds, task updates, and anomaly effects
- **W** – Win condition
- **L** – Lose condition

## Architecture Sketch
*Wake Up!* is focused on exploration, routine tasks, anomaly detection, and decision-making. The player will complete morning tasks while observing their surroundings, then choose to return to bed or leave for work, determining whether they retry, progress, or lose.

The game uses WASD for movement, mouse look, and E to interact, with prompts indicating interactable objects. It uses a first-person camera and the player will likely have no visible body.

The game will be developed in Unity using C#. Task and anomaly data may be stored in ScriptableObjects, configuration files, or C# scripts. Most visual assets will be created in-house, with some third-party assets. The Sound Production Lead will oversee audio consistency and atmosphere.

## How to Open This Project in Unity
To open this project in Unity:

1. Clone this repository to a local location on your computer, or use **Add from repository** in Unity Hub to clone it.
2. If you cloned the repository manually, open Unity Hub and click **Add** > **Add project from disk**.
3. Navigate to the cloned project folder and select it. Make sure you select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
4. Open the project in Unity Hub.

## Code Documentation
Wake Up! uses Doxygen to generate documentation for the C# scripts used in Wake Up Game.

### Documentation Location
The generated documentation is located in the Documentation folder (Documentation/)

To view:
- Download or clone the GitHub repository.
- Navigate to Documentation/html/
- Open index.html in a web browser
- Use the navigation menu to explore classes, methods, properties, and their descriptions.

### Recreating the Documentation
To update the documentation after modifying scripts:

- Download and install Doxygen from https://www.doxygen.nl/download.html
- Open Doxywizard
- Load the DoxyFile configuration located in the Documentation folder
- Navigate to the Run Tab
- Click Run Doxygen
- The updated HTML documentation will be in the Documentation/html folder



