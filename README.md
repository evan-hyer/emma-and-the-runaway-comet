# Emma and the Runaway Comet

Catch flying apples, pilot a paper comet through nine golden rings, and follow a mysterious postcard to the Lantern Festival.

[![Emma flying the paper comet through golden rings. Click to download the one-minute trailer.](docs/trailer.jpg)](https://github.com/evan-hyer/emma-and-the-runaway-comet/releases/download/trailer-v1/emma-and-the-runaway-comet.mp4)

**[Download the official trailer](https://github.com/evan-hyer/emma-and-the-runaway-comet/releases/download/trailer-v1/emma-and-the-runaway-comet.mp4)** · 60 seconds · MP4 · English narration and optional captions

## Main menu

Choose **New Game** to begin in the classroom without losing your earlier progress. **Saves** switches between adventures. **Continue** returns to your last chapter, and **Chapters** shows all five levels and how to unlock them. Use the mouse or arrow keys and Enter. Escape goes back. Press F11 at any time to switch between fullscreen and windowed mode. The game remembers your choice.

## Unity project

Use Unity 6000.7.0f1 with the Universal Render Pipeline. Open Assets/Scenes/SampleScene.unity and press Play. EmmaAdventure builds the school and characters when the scene starts, so Edit mode shows the template camera and light. The game runs locally with no cloud player account.

Use the arrow keys or WASD to walk, Shift to run and E to talk. You can also click the floor to move and use the mouse for puzzles. Approach a golden star to discover a note. The aqua star marks the next character. The pause menu lets you restart. Collect all three ribbons, then find the paper comet in the courtyard.

## Source guide

The C# scripts are in Assets/Adventure. School3 and Cast3 describe the environment and actors. Model3 turns them into Unity meshes. EmmaAdventure coordinates navigation, story, audio, cameras and the ending. CometUI builds the interface. CometStory tracks the puzzles. The Resources folder contains the illustrated cover and original sound files.

## Five adventures

Find the missing letter, fix a mechanical cat, and fly through nine rings in the school show. The ride home unlocks a musical garden, a moonlit boat puzzle, and a windmill full of lanterns. Each adventure saves locally on the current PC.

| Adventure | Controls |
| --- | --- |
| School show | Walk with WASD, interact with E, switch teammates with 1 to 3, steer with A and D |
| Window Seat Club | D to walk, Space to sketch, number keys for rhythm and choices |
| Firefly Choir | 1 to 5 to play, R to listen again, H for a hint |
| Moonlit Millpond | Arrow keys to glide, R to reset, H for a hint |
| Windmill Night | Arrow keys to cross, 1 to 5 to play the finale |

Press Escape to pause during play. The school and story are fictional.
