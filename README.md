# Power Diode

A RimWorld mod that adds a one-way power valve: a pair of buildings that let
power flow from one power network to another without merging them.

Build a **power diode intake** on the network you want to draw from, and a
**power diode outlet** directly adjacent to it, wired into whatever network
you want to feed - the outlet is just a normal power producer as far as that
network is concerned. The two buildings link automatically, and power only
ever flows from the intake's side to the outlet's side, never back the other
way. The outlet:

- has a wattage cap slider, and never feeds more than that cap,
- never feeds more than its network currently needs, including charging
  batteries,
- never feeds more than the intake's network currently has to spare, so it
  can't drag the source network into a brownout, and leaves enough for that
  network's own devices that are waiting for power to switch back on,
- has a battery reserve slider, letting you keep a configured amount of
  stored energy (in watt-days) untouched in batteries on the intake's
  network, so the diode won't drain a backup battery bank dry to feed
  another network.

Both buildings behave safely when unpaired or when their partner is
destroyed, dropping to 0 W with no errors. If some other wiring elsewhere on
the map ends up joining the intake's and outlet's networks into one, the
diode detects the shared grid and disables itself, with an on-map indicator.

Both buildings also come in wall-mounted variants, built into an existing
wall to save space in compact setups. Any intake can pair with any outlet.
All of them can be uninstalled and reinstalled elsewhere.

## Operating modes

A gizmo on the outlet switches between three operating modes:

- **One-way valve** (default) - feeds power whenever the intake network has
  surplus power to spare, up to the wattage cap, while keeping the battery
  reserve untouched on the intake side.
- **Overflow** - only feeds power once the intake network's batteries are
  charged above a set percentage threshold; below that it stays off.
- **Top-up** - only feeds power while the outlet network's batteries are
  below a set percentage threshold, and stops once they reach it.

Mod settings let you configure the minimum and maximum range for the
wattage cap and battery reserve sliders, and switch the one-way valve's
battery reserve to be set as a percentage of the intake network's total
battery capacity instead of an absolute amount of watt-days.

## Requirements

- [Harmony](https://steamcommunity.com/workshop/filedetails/?id=2009463077)
- [ilyvion's Laboratory](https://github.com/ilyvion/ilyvion-laboratory/releases/latest)

## Building from source

Power Diode is part of a family of mods that share build tooling. To build it, check out these sibling repositories alongside this one (i.e. `../ilyvion.Laboratory` and `../rimworld-utils` relative to this repo):

- [`ilyvion.Laboratory`](https://github.com/ilyvion/ilyvion-laboratory) — shared library dependency.
- [`rimworld-utils`](https://github.com/ilyvion/rimworld-utils) — shared MSBuild props/targets and build scripts.

The test projects are only built in the Debug configuration, and additionally need [`SmashPhil-DevTools`](https://github.com/ilyvion/SmashPhil-DevTools) checked out at `../Third-Party/DevTools`.

Then build with the .NET SDK (targets `net481` for RimWorld 1.6, `net10.0` for RimWorld 1.7):

```sh
dotnet build --configuration Release --property RimWorldVersion=1.7 PowerDiode.sln
```

Or use `.vscode/build.sh`, which builds and copies the mod's files into your RimWorld `Mods` folder (see `.vscode/build_config.sh` for the target path).

## License

Licensed under either of

- Apache License, Version 2.0, ([LICENSE.Apache-2.0](LICENSE.Apache-2.0) or http://www.apache.org/licenses/LICENSE-2.0)
- MIT license ([LICENSE.MIT](LICENSE.MIT) or http://opensource.org/licenses/MIT)

at your option.

`SPDX-License-Identifier: Apache-2.0 OR MIT`

### Contribution

Unless you explicitly state otherwise, any contribution intentionally submitted
for inclusion in the work by you, as defined in the Apache-2.0 license, shall be
dual licensed as above, without any additional terms or conditions.
