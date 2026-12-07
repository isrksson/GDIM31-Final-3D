# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
I had a technical issue where the newest object's local position in the sphere is a little off. To solve this issue, I watched in the inspector how each new item and older items' positions change. Releasing their positions are different, I went back into the code to read the `SetSpherePosition()` function in the katamari and saw how `_sphereTransform.position` was calculate and then applied to each item in the `_katamariCollection`. Using this information, I rearranged my script to add the collectable first and then called `SetSpherePosition()` so it can handle the positioning for me.

I was very passionate about the lizard too. Love that thing.

### Milestone 2
An issue I encounter was that the NPCs had issues with navigating around the houses. To fix this, I first check how the NavMesh was baking and noticed that the "cutouts" were mayhaps too precise, causing the NPCs to travel too close to the house which resulted in probable collision issues. To fix this, I first researched how to increase the cutouts and found out about the radius variable. Increasing said variable increase the cutout holes so it wasn't apart of the walkable area. I also increased the NPCs' angular speed to smooth out their movement. I also tried flattening the terrain to help with NavAgent navigate better. 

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
Are you turning off the colliders of the items in the katamari? i somehow glitched under the floor when running into a building. Other than that the speed of the game feels really good 

#### Report 2
Hii major bug found LOL, if you run into this specific house the katamari gets stuck inside 😭. Also I can't exactly tell what happens to the gecko when I remove it from the katamari? I never hear the explosion sfx so either it got destroyed already or it's super far up and I'm waiting for it to fall down. Maybe also add in a few more NPCs!! Everything else seems to be working so good job!

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
