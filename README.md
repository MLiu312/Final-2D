# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. A technical problem I encountered while building my final was that the kick animation for my player was playing several times with one spacebar press. First, I thought this was an issue because my attack Lifetime variable in Kick Attack was too long, so I simply shortened it down to roughly the same duration as the kick animation itself. However, this still did not fix the issue, so then I thought it was how I got the KeyPress through Input.GetKey() which would cause multiple calls to the Kick() function if the spacebar was held down for more than 1 Update() frame, due to the lack of an attack cooldown. Therefore, I then switched Input.GetKey() to Input.GetKeyDown() to only register the spacebar once, but even then, it still looped multiple times, although the amount of times decreased. Finally, after looking at the animator, I noticed that the animation itself seemed to be looping itself multiple times before transitioning, so I disabled Loop Time on the animation, to ensure it would only run once, and thus it fixed the problem.


### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
To: Henri (Isabelle) Ericksson, 3D

The game itself seems to work (mostly) fine, but the camera speed is extremely fast, and the map feels a little too big for the amount of collectibles itself. 

Bugs:
The lizards like to do tiny spins when running away from the player, and sometimes run backwards, or walk extremely slowly away

#### Report 2
To: Luke Sheng, 3D

The game mostly works, but the camera speed is also too fast, and the map is extremely large for the lack of items present. 

Bugs:
Restart button doesn't work

Houses can be walked through

In game over screen, the camera seems to fall over

The deer can sometimes float above ground when walking up slopes.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
