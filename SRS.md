Software Requirements Specification (SRS)
PhisGo – An Interactive Cybersecurity Awareness Game
Course: CSCI 4830
Document version: 1.0
Date: December 9, 2026
Repository: PhisGo
1. Introduction
1.1 Purpose
This document consolidates the functional and non-functional requirements established by the PhisGo project team. It provides a reference for development, testing, and final project evaluation.
1.2 Scope
PhisGo is an interactive cybersecurity awareness game that teaches players to recognize phishing through simulated email scenarios. Players inspect messages, classify them, and receive scores and feedback. The project is developed using Unity and C#.
1.3 Stakeholders
- Players, including beginners learning cybersecurity concepts.
- Game administrators and content managers.
- Project developers and testers.
1.4 Team members
Name	GitHub username
Katie Prelerson	kPrelerson
Keely Lopez	keely616
Thomas Anderson	MadRanger117
Oghenetejiri Omadevuae	Oomadevuae
Srowyesha Deshar	srowyeshad
Karim Bernal	Stickshiftboi3
2. Overall Description
The game presents a simulated user environment with a profile, email inbox, and notepad. Players register or log in, receive instructions, inspect simulated messages, and decide whether each message is phishing or legitimate. Scores and level feedback communicate their performance. The interface is intended to be accessible to users without a technical background.
3. Functional Requirements
The following requirements summarize the original GitHub issues. The priority numbers reproduce the original requirement priorities, not the revised sprint backlog ordering. Each source link provides the original goal, description, and other requirement metadata.
ID	Requirement	Specification	Priority	Source
FR1	User account registration	The system shall provide a registration form, validate submitted account information, create an account when valid, and communicate success or invalid input.	1	#5
FR2	User login	Players shall be able to sign in with their username and password. Valid credentials shall provide access to the dashboard and saved profile, score, and progress; invalid credentials shall produce an error and allow another attempt. New players shall have a signup option.	2	#14
FR3	Welcome and instructions	After login, the game shall greet the player by username, explain gameplay, and provide a Start button. Returning players shall be able to bypass instructions.	3	#15
FR4	User screen	The home screen shall provide a profile showing username, score and progress, an email inbox, and a notepad for recording observations. Saved player data shall be restored on login.	4	#16
FR5	Fictional profile	Selecting the profile control shall reveal scenario-related profile information, including the user's name and score.	5	#10
FR6	Populate inbox	Each level shall present a predefined quantity of simulated phishing or legitimate emails, with sender and subject information.	6	#11
FR7	View message content	Selecting an inbox entry shall display the sender, subject, and complete message in the right-hand viewing area.	7	#12
FR8	Message classification	Players shall choose whether an opened message is phishing or legitimate. Correct and incorrect classifications shall affect their score.	8	#13
FR9	Message interaction	Players shall be able to follow simulated message links or reply to messages, with these choices recorded for scoring. Deferred to a future release.	9	#1
FR10	Cybersecurity notepad	Selecting the notepad icon shall show cybersecurity guidance relevant to the current level. A close control shall dismiss it.	10	#2
FR11	Difficulty-appropriate messages	Inbox messages shall be selected from the difficulty level currently in effect.	11	#3
FR12	Difficulty progression	Successful completion shall advance difficulty by one level; unsuccessful completion shall retain the current difficulty. Deferred to a future release.	12	#4
FR13	Display Phish score	The profile shall display the player's cumulative score, initialized to 500 points and represented as a nonnegative integer.	13	#6
FR14	Level feedback	A dismissible popup shall identify the topic covered and report the number of correct responses and total questions without revealing individual answers. A score of 80% or higher shall indicate a pass.	14	#7
FR15	Score adjustment	The original scoring requirement specifies a gain of 25 points per correct response for levels completed with 80–100% accuracy, and a loss of 25 points per incorrect response for levels below 80% accuracy. The score shall not fall below zero.	15	#8
4. Non-Functional Requirements
ID	Requirement	Specification	Priority	Source
NFR1	Visual accessibility	Testing shall include grayscale and color-vision simulations. Features shall be distinguishable through symbols and shapes as well as color. Flashing patterns shall be avoided.	16	#9
NFR2	Usability for nontechnical users	Educational content shall be understandable to beginners and usable by instructors. Technical terminology shall be explained before use.	17	#17
NFR3	Browser compatibility	The game shall support launch through a user's preferred web browser, including the browser families identified in the original requirement (Safari, Chrome and Firefox).	18	#18
NFR4	Graphical user interface	The game shall provide a clear, accessible, unobtrusive graphical interface that supports learning without unnecessary visual disruption.	19	#19
NFR5	User information confidentiality	Login information shall be kept private and protected against disclosure. Simulated game information shall be fictional and shall not expose personal user data. The original issue specifies private database storage.	20	#20
5. Release Scope and Verification
FR9 and FR12 were deferred to a later release, as recorded in their GitHub issues and the post-Sprint 2 product backlog. They remain part of the requirements baseline but are not claimed as delivered features in this release.

Requirements are traceable through the linked GitHub issues. Implementation and verification evidence should be consulted in the repository source code, Unity/NUnit tests, pull requests, and final project documentation. This specification describes intended behavior and is not a certification that every requirement has been tested or satisfied.

The headings for NFR3 and NFR4 use the issue titles and stated goals rather than the inconsistent feedback-related headings inside their issue bodies. The original FR8 and FR15 scoring descriptions, and the FR4 and FR10 notepad descriptions, may require clarification if the team wishes to establish a more precise future requirements baseline. Database storage and browser compatibility are original requirements, not independently verified deployment claims.
6. Supporting Documentation
- Project repository
- Project Wiki
- Product backlog
- GitHub issues
- [README](README.md)
- [Installation guide](Installation.md)

    To pick up a draggable item, press the space bar.
    While dragging, use the arrow keys to move the item.
    Press space again to drop the item in its new position, or press escape to cancel.
  
NFR3. Feedback After Each Level
Goal:The game can be launched through a web browser of the user’s preference.
Stakeholders: Game Administrators/Content Managers
Description: Utilizing a web browser rather than an application is not only more feasible for our group’s goals and scope, but it also will be easier for quick access. Allowing multiple web browsers (Safari, Google, FireFox, etc.) to quickly access the content removes much of the hassle regarding compatibility.
Origin: Group discussion
Version: 1.0
Date: 10/09/26
Priority: 18



what to do
There is an inconsistency in your team's NFR3 requirement.
- Title: Feedback After Each Level
- Goal: Allow the game to run through a web browser.
- Description: Browser accessibility and cross-browser compatibility.
The title appears to be a mistake, since the goal and description are both about browser accessibility.

More importantly, your team developed a Unity desktop application instead of a browser-based game. Therefore, adding an Installation.md file does not technically satisfy the original NFR3 requirement.
1. What should you do?
Since your teammate specifically requested an installation guide, it is possible that your team decided to change NFR3 during development from browser accessibility to desktop application accessibility.

I would confirm this with your teammates by sending:
2. Create Installation.md anyway
Regardless of the NFR3 inconsistency, your professor explicitly requires an installation file, so you should create one.

Go to GitHub → Code → main → Add file → Create new file.

Name it Installation.md and paste the following:

# PhisGo Installation Guide

## Overview

PhisGo is an interactive cybersecurity awareness game
developed using Unity and C#.

## Running the Desktop Application

1. Download the compiled game package provided by the team.
2. Extract the ZIP file, if applicable.
3. Keep the executable and all accompanying game files
   in the same folder.
4. Launch the game using the executable.
5. Register a new account or log in using an existing account.
6. Click Continue to enter the main game.

## Running from Source Code

1. Install Unity Hub.
2. Install the Unity Editor version specified in
   ProjectSettings/ProjectVersion.txt.
3. Clone or download the GitHub repository.
4. Open the project through Unity Hub.
5. Allow Unity to import all required assets and packages.
6. Open Assets/Scenes/RegistrationScene.unity.
7. Press Play to launch the game.

## Building the Application

1. Open the project in Unity.
2. Navigate to File > Build Profiles or Build Settings.
3. Select the Windows platform.
4. Ensure RegistrationScene and MainScene are enabled,
   with RegistrationScene listed first.
5. Click Build and select an output directory.

## Troubleshooting

- Verify that the correct Unity Editor version is installed.
- Ensure all required packages are imported.
- Check the Unity Console for compilation errors.
- Keep the executable and accompanying data files together.

## Platform Limitation

The current version of PhisGo is designed as a desktop
application. Browser-based execution and cross-browser
compatibility have not been implemented or verified.

