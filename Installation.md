
# PhisGo – Installation Guide

PhisGo is an interactive cybersecurity awareness game developed
using Unity and C#.

## 1. System Requirements

- Windows computer
- Unity Hub (for running the project from source)
- Compatible Unity Editor version
- Git (optional, for cloning the repository)

The required Unity version can be found in
`ProjectSettings/ProjectVersion.txt`.

## 2. Running the Game from an Executable

If a Windows build is available:

1. Download the game build provided by the development team.
2. Extract the downloaded ZIP file, if applicable.
3. Keep the executable and its accompanying data files together.
4. Double-click the game executable to launch PhisGo.

Unity is not required to run the compiled game.

## 3. Running the Game from Source Code

### Clone the Repository

Open a terminal and run:

```bash
git clone https://github.com/UNO-CSCI4830/PhisGo-AnInteractiveCybersecurityAwarenessGame.git
```

Alternatively, download the repository as a ZIP file from GitHub
and extract it.

### Open the Project in Unity

1. Install Unity Hub.
2. Install the Unity Editor version specified in
   `ProjectSettings/ProjectVersion.txt`.
3. Open Unity Hub.
4. Select Add project from disk.
5. Select the downloaded or cloned PhisGo project folder.
6. Open the project and allow Unity to import the required assets
   and packages.

### Launch the Game

1. Navigate to `Assets/Scenes`.
2. Open `RegistrationScene.unity`.
3. Click the Play button in Unity.
4. Register a new account or log in using an existing account,
   if the login feature has been included in the selected version.
5. Click Continue to enter the main game.

## 4. Building the Game

1. Open the project in Unity.
2. Navigate to File > Build Profiles (or Build Settings,
   depending on the Unity version).
3. Select the Windows platform.
4. Ensure RegistrationScene and MainScene are enabled,
   with RegistrationScene listed first.
5. Select Build.
6. Choose an output folder.
7. Launch the generated executable.

## 5. Troubleshooting

- Ensure the correct Unity Editor version is installed.
- Allow Unity to finish importing all assets and packages.
- Check the Unity Console for compilation errors.
- Ensure RegistrationScene and MainScene are included
  in the build scene list.
- Do not move the executable away from its accompanying
  Unity data files.
