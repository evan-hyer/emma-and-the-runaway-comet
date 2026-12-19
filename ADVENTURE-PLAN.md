# Emma and the Runaway Comet
## The lunch bell mystery • Windows production plan

### Goal
Make the missing S matter all the way to the finale. Emma can stand up to Kingston or ask for help. Once he apologizes, he has to help repair the damage. The team discovers why the school’s mechanical mascot is still serving lunch after the bell. A successful repair lights the way for the paper comet. Keep the original school, characters, song puzzle, mirrors, optional helpers and nine-ring flight.

### Playable sequence
1. Explore the four existing areas. Gather three ribbons, recruit helpers, find stars and resolve Kingston’s sign prank. Bring the S to the comet to open the new chapter. Existing saves with the S can start here.
2. Cut to the cafeteria. Kingston’s magic trick set off a lunch launcher. Show the incoming food, pan to the team and let the player advance or skip the dialogue. No classmates are targets.
3. Run left and right to catch five flying snacks before they smash the science fair display. Telegraph the landing lane and arc each throw. Misses cost time only. Switch between Emma, Eleanor and Mosley with 1–3. Emma catches with a wide tray, Eleanor slows the volley with music, and Mosley sprints. Show the power and catch count on screen.
4. The jammed machine knocks apart the display. Move to the scattered project pieces, use the indicated teammate and press E. Make each repair visible, with a sound and a new objective. Reveal a lift under the repaired model.
5. Descend into a fictional workshop. Reveal a giant mechanical cat with moving ears, eyes and paws. Restore three stations in a different order. The song calms the mascot, the mirror redirects its signal and Emma repairs the controls. Give Kingston a part in resolving the mess. End on the comet decoration choice, flight and class celebration.

### Direction and accessibility
Use the existing 3D cast and school palette, warm cafeteria tiles and lunch tables, cool underground machinery, luminous control lights and a gold mascot. Frame each speaker and the machine with moving cameras. Keep action readable from the wider gameplay camera. Pair audio with text, shapes and counters. Allow repeat attempts, pausing, a saved return to title and replay after completion.

### Save contract
Use one local profile on this PC. Preserve earlier PlayerPrefs keys for ribbons, stars, crew, returned sign, sound and flight record. Add a versioned checkpoint for Emma’s location, puzzle selections, chapter, teammate, catches, repair progress, decoration, flight position, score, remaining assists and ending. Save at milestones, on pause, periodically during movement and on normal quit. Provide explicit Save & Title and Continue. Resume live challenges paused. Restart requires confirmation and retains sound and lifetime flight record. Dialogue resumes at a safe beat. Avoid changing the player’s real save during tests.

### Implementation and release checks
1. Isolate save handling, chapter logic and environment construction in partial C# files. Reuse the existing UI and cast animations. Deactivate the stage and restore all transforms on exit.
2. Compile and inspect the Unity Console. Test legacy loading, partial puzzles, both character powers and misses, the complete repair chain, paused flight, replay and the ending.
3. Inspect the cafeteria and workshop in Game view. Check that text, characters, landing markers and the giant mascot remain visible. Adjust camera and timing.
4. Build Windows x64. Check save and resume across separate sessions. Package the executable with its data and runtime, excluding Unity backup folders. Report any unverified paths.
