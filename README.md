# VR Quality Control Inspection

A VR training app for manufacturing quality assurance. The trainee stands at a virtual inspection table, examines a component, and decides whether to ACCEPT or REJECT it using a controller pointer. The app gives instant feedback and a final score out of 3.

## The 3 inspection cases
1. Good part: 4 bolts, no damage (ACCEPT)
2. Missing bolt (REJECT)
3. Visible crack or damage (REJECT)

## Features
- Virtual inspection room with a table, an instruction board and a component
- World-space UI with large ACCEPT, REJECT and RESTART buttons
- Controller ray selection using XR Interaction Toolkit
- Correct/Wrong feedback after every choice
- Final score out of 3 and a Restart button
- C# logic in one script (InspectionManager)

## Tech stack
- Unity 6000.6.8f1
- C#
- XR Interaction Toolkit 3.6.1
- OpenXR with the Meta Quest feature
- Target: Meta Quest 2 / 3 (Android, ARM64)

## How it works
`InspectionManager.cs` stores the correct answer for each case. When the trainee presses a button, the script compares the choice with the stored answer, updates the score, shows feedback, and switches to the next case. After the last case it shows the final score and the RESTART button.

## How to run
1. Install Unity 6000.6.8f1 with Android Build Support.
2. Clone this repository and add the folder in Unity Hub.
3. Open `Assets/Scenes/InspectionRoom`.
4. Desktop test: tick the XR Interaction Simulator object, then press Play.
5. Quest: download the APK from the Releases page and install it with SideQuest or Meta Quest Developer Hub (Developer Mode must be on).

## Status
- Desktop simulator version: working
- Quest build: working

## Author
DEVANSH VIKRAM SINGH
