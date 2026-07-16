# Rules of Entry — Visual Milestone 1A

**Studio:** Trooper Studios  
**Engine:** Unity 6000.5.2f1  
**Pipeline:** HDRP 17.5.0  
**Status:** Implementation in Progress

This package implements the approved first frontend milestone:

1. Trooper Studios splash using the supplied TS thin-blue-line emblem
2. Photosensitivity and legal acknowledgment
3. Rules of Entry title reveal
4. Approved cinematic loading artwork with a real animated progress bar
5. Scene transition into a deliberate main-menu handoff screen
6. Keyboard, mouse, and controller acknowledgment support
7. Procedurally generated studio hit, title rise, and ambient room tone
8. Automatic scene generation and Build Settings configuration

## Installation

1. Close Unity.
2. Extract this ZIP into the **root of the Rules-of-Entry Unity project**.
3. Allow folders to merge. Do not place the package inside the `Assets` folder a second time.
4. Open the project in Unity 6000.5.2f1.
5. Wait until the Console finishes compiling.
6. Run:

   `Tools > Trooper Studios > Rules of Entry > Build Visual Milestone 1A`

7. Unity will generate and open:

   `Assets/_Project/Scenes/Frontend/ROE_Boot.unity`

8. Press Play.

The setup tool places `ROE_Boot` first in Build Settings and configures it as the Editor play-mode start scene.

## Controls

- `Enter`, `Numpad Enter`, `Space`, controller `A`: acknowledge legal screen
- Mouse click: press the legal-screen button
- `Escape` or controller `Start`: skip the studio/title hold during development
- The legal screen and loading operation cannot be skipped

## Expected Sequence

- Trooper Studios logo fades in over a restrained blue-black background.
- The photosensitivity/legal panel waits for acknowledgment.
- The Rules of Entry title reveals with the approved doorway/blue-light motif.
- The approved game splash/loading art appears.
- The actual progress bar reaches 100%.
- Unity changes scenes to `ROE_MainMenuHandoff`.
- The handoff screen clearly states that Milestone 1A completed its scene transition.

## Approval Gate

This package does **not** mark the milestone complete automatically.

Milestone 1A remains in **Implementation in Progress** until:

- the Unity Console has no errors,
- the sequence plays from beginning to end,
- the artwork scales correctly at the user's resolution,
- input works,
- audio works,
- the build loads the handoff scene,
- the user approves the final in-engine result.

No work should begin on Visual Milestone 1B until those conditions are met.

## Troubleshooting

### The Tools menu does not appear

Wait for Unity to finish compiling. Check the Console for the first red compiler error.

### The logo or loading art is missing

Re-extract the package into the project root and confirm these files exist:

- `Assets/_Project/Art/Branding/TrooperStudios_TS_Transparent.png`
- `Assets/_Project/Art/Frontend/Milestone1A/ROE_LoadingScreen_Approved.png`

Then rerun the setup tool.

### Play starts in the wrong scene

Run the setup tool again, or open:

`Assets/_Project/Scenes/Frontend/ROE_Boot.unity`

### Reset the legal screen

Run:

`Tools > Trooper Studios > Rules of Entry > Reset Legal Acknowledgment`
