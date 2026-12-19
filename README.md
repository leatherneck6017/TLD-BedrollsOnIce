# Bedrolls On Ice

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-BedrollsOnIce/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-BedrollsOnIce/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-BedrollsOnIce/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-BedrollsOnIce/releases/latest)

<img width="960" height="540" alt="Bedrolls On Ice" src="imgs/BedrollsOnIce-thumbnail.png" />

In vanilla The Long Dark, the game won't let you put a bedroll down on ice. Bedrolls On Ice takes that rule away, so you can set one up on a frozen lake or right next to your ice fishing holes.

It only touches the bedroll's "not on ice" check. The game still decides everything else about where a bedroll can go, and it's still just as cold out on the ice.

## Features

- Place a bedroll on ice, including frozen lakes and ice fishing areas.
- Only bedrolls are affected. Every other item and piece of furniture is placed exactly like vanilla.
- Walls, objects in the way, uneven ground and every other normal placement rule still apply.
- You still can't place anything on ice that has already broken, or in a spot where the ice would give way under you.
- No settings and nothing to configure.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader v0.7.2

## Installation

<details><summary>Instructions</summary>

1. Download the latest release and extract it.
2. Copy the `BedrollsOnIce` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── BedrollsOnIce
           ├── BedrollsOnIce.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Launch the game.

</details>

## Pairs Well With

- [Cozy Cushions](https://github.com/DigitalzombieTLD/CozyCushions): lets you sit on a bedroll for a warmth bonus, so you can set a bedroll down next to your fire and tip-ups out on the ice and stay warm while you wait on a bite.
- [Warm Fishing Holes](https://github.com/leatherneck6017/TLD-WarmFishingHoles): keeps nearby ice fishing holes from freezing over while your fire is burning, rounding out the full fireside ice-fishing camp.

## Good to know

- Ice can still crack under you where it normally would.

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/BedrollsOnIce/BedrollsOnIce.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll` and `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `BedrollsOnIce.dll` and `manifest.json` into `Mods\BedrollsOnIce\` automatically.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- The TLD Modding Discord for feedback and guidance

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-BedrollsOnIce/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were used during development for research and troubleshooting. All code was reviewed and tested in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
