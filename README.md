# LunacidHandSkin
A very quickly thrown-together mod based on a Reddit post
This was put together in the course of 30-40 minutes, and tested only twice.

## To use the mod:
Drag-and-drop the folder containing the dll into your BepInEx "Plugins" folder
Run the game and load your saved character
The mod will create two sub-folders: .UserTex and .BaseTex

.UserTex is *your* texture file. This is where you will put your edited texture files.
.BaseTex is the games dumped image file for the player HAND model, ***Do not alter or remove this image***
Create a copy o the HAND2 texture and place it inside the .UserTex folder, edit to your hearts content, name whatever it is you want.

When your are finished creating/editing your HAND texture, go to the BepInEx "Config" folder
Edit DeadDreamers.lunacid.handskin.cfg

Next to the "ImageName = " line, type the name of the texture in your .UserTex folder and save the CFG file.

On your next boot your custom HAND will(should) be loaded.


## Technical information of how this mod works
This is less a mod and more a postfix patch on Weapon_scr.OnEnable, which does the following
Discover -> Dump -> Load -> Apply

It first discovers the weapon's renderers, find the one whose sharedMaterial is named Hand_mat, caches the material and caches it's current texture as the original
Then, if .BaseTex/HAND2_D.png isn't there, it writes it. The game's texture is imported with isReadable: 0, so it can't be read directly; it gets blitted into a temp RenderTexture, read back into a fresh readable texture and encoded to a PNG.
Next, if Enable is set to 'true' and ImageName is filled in with a valid filename it reads from .UserTex
Finally it applies the assigned texture to the material.

Weapon_scr is fired every time a weapon is equipped or re-equipped, so for every equip repeats step 4 onto the changed weapon.
Elsewise Unity would reload the assets and revert them back to default (Still, probably will happen. Who knows.)

## Additional context notes
The default hand texture is 128x128, and although other sizes can and will load, they won't match the rest of the game.
In terms of 'Point Filtering' the game is unfiltered, so the mod forces this onto your texture as well. What this means is that soft-gradients won't survive when loaded.
Alpha is cutout. The material runs clip with cuttoff: 0.5, so anything under 50% alpha disappears entirely; i.e. there is no partial transparency.

All weapons share *one* HAND texture. Although it would be possible to apply a different texture for every weapons HAND, this does not.

<img width="50%" alt="1" src="https://github.com/user-attachments/assets/fee2928f-813e-4820-a34e-bf0fe7157055" />
<img width="50%" alt="2" src="https://github.com/user-attachments/assets/5f6d7d26-3183-41bb-be69-e289603a9191" />

