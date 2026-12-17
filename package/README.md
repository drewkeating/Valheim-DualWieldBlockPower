# Dual Wield Block Power

A small companion for **Dual Wield**. When you dual wield, the game only blocks with the left-hand weapon, so the right-hand weapon's block power is wasted. This mod adds it back, scaled by a percentage you choose.

## What it does
While you block with two dual-wielded one-handed weapons of the same type (two swords, two axes, two clubs or two knives):

`block power = (left weapon + right weapon) x percentage`

Example: two Black Metal swords have 39 block power each. At the default 80%, the pair blocks at (39 + 39) x 0.8 = 62.4. At 100% it would be 78, the same as a Black Metal shield, so pick a percentage that keeps the pair a little behind a shield.

- Block power includes each weapon's quality level and your Blocking skill, the same as vanilla.
- A one-handed weapon with a shield is not changed.
- The change only applies while blocking. Item tooltips still show each weapon's own value.
- Parry timing and the parry bonus stay as they are; the parry bonus multiplies the new, higher block power.

## Config
The file is `BepInEx/config/scooby_drew902.valheim.dualwieldblockpower.cfg`, laid out like Dual Wield's config. You can also change settings in game with the Configuration Manager (F1).

- `[1 - General] Enabled` - turn the whole effect on or off.
- `[1 - General] Log details` - when on, every combined block writes a line to the BepInEx log with both weapons' block power and the result. Off by default.
- `[2 - Axes]`, `[2 - Clubs]`, `[2 - Knives]`, `[2 - Swords]` `Block power` - the percentage of the two weapons' block power added together, 0 to 200, default 80. 100 adds both in full; 0 keeps only the left weapon's own value.

## Multiplayer
Settings are synced from the server and only admins can change them, if the server has this mod installed. Without it on the server, each player uses their own config. Players without the mod can still join a server that has it.

## Install
- Requires Dual Wield (Smoothbrain) and Jotunn.
- Install it on the server too if you want the percentages enforced for everyone.
- Tested with Dual Wield 1.0.12 and Valheim 1.0.30.

## How to check it works
Look for this line in `BepInEx/LogOutput.log`:

`Dual Wield Block Power 1.0.0 loaded.`

Turn on `Log details`, equip two weapons of the same type and block a hit. You should see a line like `Block: left ... 60.4 + right ... 60.4 x 80% = 96.6`.

## Credits
Dual Wield is by blaxxun-boop (Smoothbrain). This mod contains none of its code; it only patches the game's block power at runtime.

## License
GPL-3.0. Source code is linked from this mod's website.
