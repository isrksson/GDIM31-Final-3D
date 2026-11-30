# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
I had a technical issue where the newest object's local position in the sphere is a little off. To solve this issue, I watched in the inspector how each new item and older items' positions change. Releasing their positions are different, I went back into the code to read the `SetSpherePosition()` function in the katamari and saw how `_sphereTransform.position` was calculate and then applied to each item in the `_katamariCollection`. Using this information, I rearranged my script to add the collectable first and then called `SetSpherePosition()` so it can handle the positioning for me.

I was very passionate about the lizard too. Love that thing.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Everything works.
Theres a glitch where some object position in the katamari get messed up when first added to the katamari. Remember to fix the restart button ^^

#### Report 2
In the itch dashboard for this game you can change the dimensions of the game since some of the ui is getting chopped off due to the small screen size :3
I think I put 900 x 640?

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
