# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. A technical problem I encountered while building my final was that the kick animation for my player was playing several times with one spacebar press. First, I thought this was an issue because my attack Lifetime variable in Kick Attack was too long, so I simply shortened it down to roughly the same duration as the kick animation itself. However, this still did not fix the issue, so then I thought it was how I got the KeyPress through Input.GetKey() which would cause multiple calls to the Kick() function if the spacebar was held down for more than 1 Update() frame, due to the lack of an attack cooldown. Therefore, I then switched Input.GetKey() to Input.GetKeyDown() to only register the spacebar once, but even then, it still looped multiple times, although the amount of times decreased. Finally, after looking at the animator, I noticed that the animation itself seemed to be looping itself multiple times before transitioning, so I disabled Loop Time on the animation, to ensure it would only run once, and thus it fixed the problem.


### Milestone 2
A technical problem I encountered while building my final was how to prevent players from jumping midair, if they fell off a platform but had not used their jump earlier. To fix this, I decided to track whenever the player left a platform, similar to how I tracked whenever the player landed on a platform or the ground, using OnCollision. This time, I used OnCollsionExit2D, which triggers whenever the player leaves contact with an Collider. It checks the gameObject's tag, and if it is a "Ground" object it will manually set _isGrounded to False, preventing a midair jump.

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
Final 2D

Everything works fine, and the map is very fun to explore. The UI is a little too big (some of the text is very slightly off screen), but it is still perfectly legible. Collision hitboxes seem to be a little inconsistent and sometimes items would explode directly on the platform when kicked, though most were fine and acted normally.

#### Report 2
Final 2D

The environment is very colorful and the animations are incredibly fluid. The level design is good, though I wish the platforms were a slightly more distinct color, and a little smaller, so they were easier to distinguish from the background. The kick could have a little more force behind it, and it seems to have a relatively inconsistent hitbox, as sometimes I would kick an item and it would not explode on hitting the ground. 

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
