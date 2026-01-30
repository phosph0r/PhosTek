# PhosTek - Phosphor's Technology Mod

A deep, hardcore technology overhaul mod for [Vintage Story](https://www.vintagestory.at/).

## What is PhosTek?

PhosTek transforms Vintage Story into a sprawling technological progression experience spanning thousands of hours of gameplay. Inspired by the depth and interconnected systems of GregTech: New Horizons, PhosTek is **not** a copy or port — it's built from the ground up to respect Vintage Story's unique identity, aesthetics, and survival mechanics.

Where GTNH bolts complexity onto Minecraft, PhosTek weaves it into the fabric of Vintage Story. Temporal storms, seasons, temperature, and nutrition all play a role in your industrial journey. The endgame isn't space — it's mastery over the temporal forces that shape the world.

## Design Philosophy

- **Earned Progression** — Every tier requires mastering the one before it. No skipping ahead.
- **Meaningful Complexity** — Each tier introduces new mechanics and systems, not just faster machines.
- **Interconnected Systems** — Materials, energy, circuits, and chemicals depend on each other. There are no isolated tech trees.
- **VS-Native** — Machines look like they belong in Vintage Story. Rustic iron, riveted plates, exposed gears — not sci-fi panels.
- **Depth Over Accessibility** — This is a niche, hardcore mod. If you want thousands of hours of engineering challenges, this is for you.

## Progression Overview

PhosTek adds a 16-tier progression system across four energy types:

| Phase | Energy Type | Tiers |
|-------|-------------|-------|
| Primitive | Manual | Stone, Copper, Bronze |
| Mechanical | Kinetic | Iron, Steel |
| Steam | Steam | Steam Age |
| Electrical | Electric | ULV through UV (8 voltage tiers) |
| Temporal | Temporal | Endgame VS integration |

Each tier builds on the last. You'll progress from hand-hammering copper plates to managing multi-block chemical processing plants and harnessing temporal energy.

## Key Features (Planned)

- **Multi-step ore processing** — Crush, wash, centrifuge, smelt. Get more out of every ore.
- **Tiered energy systems** — Kinetic power, steam networks, electric grids, temporal energy.
- **Circuit progression** — 10 tiers of increasingly complex electronics.
- **Chemical processing** — Electrolyze, distill, and react your way through the periodic table.
- **Multi-block machines** — Large structures for industrial-scale production.
- **VS integration** — Temporal storms affect your machines. Seasons affect power generation. Temperature matters.

## Current Status

**Phase 1: Foundation** — Core systems are under active development. This includes the energy API, material registry, recipe framework, and basic manual tools.

This mod is in early development. Expect breaking changes.

## Building from Source

### Requirements

- .NET 8 SDK
- Vintage Story installed

### Setup

1. Clone the repository.
2. Set the `VINTAGE_STORY` environment variable to your VS install path, or edit the path in `PhosTek.csproj`.
   - Default: `C:\Users\<you>\AppData\Roaming\Vintagestory`
3. Build with `dotnet build`.
4. The mod is automatically copied to your VS `Mods` folder on build.

## License

[MIT License](LICENSE) — free to use, modify, and redistribute with attribution.

## Acknowledgements

Inspired by the incredible depth of [GregTech: New Horizons](https://www.gtnewhorizons.com/). PhosTek is an independent project — not affiliated with or derived from GTNH or GregTech. Built for Vintage Story, not Minecraft.
