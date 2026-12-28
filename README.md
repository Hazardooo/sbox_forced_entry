# Forced Entry

[![Steam Workshop](https://img.shields.io/badge/Steam-Workshop-1b2838?logo=steam&logoColor=white)](https://steamcommunity.com/sharedfiles/filedetails/?id=3864966929)
[![CI](https://github.com/Hazardooo/sbox_forced_entry/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Hazardooo/sbox_forced_entry/actions/workflows/ci.yml)
[![Latest release](https://img.shields.io/github/v/release/Hazardooo/sbox_forced_entry?label=release)](https://github.com/Hazardooo/sbox_forced_entry/releases)
[![MIT License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

**English** · [Русский](README.ru.md)

Shoot the handle to force a locked door open, or use one well-placed blast to breach several doors at once. Forced Entry brings door breaching to Sandbox in s&box, with shared damage and independent recovery timers in multiplayer.

## How to play

Enable **Forced Entry** in the Sandbox add-on list and start a map with interactive doors. Use your usual weapons. No extra key bindings are required.

- **Aim for the handle.** Each door starts with 100 health. Bullets that hit the handle deal double damage by default. Melee attacks don't count.
- **Use explosives.** A grenade or dynamite can breach several nearby doors. Distance and solid cover reduce the damage from standard Sandbox explosives.
- **Choose your angle.** The final hit determines which way a hinged door swings. It opens in the direction of the shot or away from the blast. Sliding doors follow their tracks.

Once a door gives way, players can't operate it or breach it again for **30 seconds**. It then returns to full health and stays unlocked. The map controls whether it closes automatically.

## Breach modes

When a door runs out of health, the selected mode determines what happens next.

- **Classic** swings the door open on its hinges.
- **Physics** sends the door flying when an explosion depletes its health or you break the hinges.
- **Hybrid** is the default. An explosion must deplete the door’s health and deal at least 75 damage in one blast to tear it free. A weaker finishing blast breaks the lock. You can also shoot the hinges.

Shots to the panel or handle can break the lock. Even with a shotgun at point-blank range, the door stays on its hinges. Sliding doors stay on their tracks.

By default, the loose panel disappears after 15 seconds and the original door returns after 30 seconds.

## Hinges and double doors

Aim a shotgun at either hinge. When one breaks, the closed door sags around the remaining hinge. Break the second hinge on the same leaf to knock it free, even at full door health. Either order works. Each leaf of a double door has its own hinges and recovery timer.

During recovery you can use the intact leaf without closing the breached one. The link returns once both leaves have recovered. Breaking a lock or hinge produces a distinct impact sound and a shower of sparks.

By default, **60 seconds** after the last hinge hit, both hinges on that leaf return to full health. A sagging door eases back into place. Each leaf has its own timer. Panel and handle hits leave it running. A full breach uses the normal door recovery timer.

Forced Entry leaves normal door movement up to the map. If linked doors swing in opposite directions during normal use, the optional [Double Door Fix](https://github.com/Hazardooo/sbox_double_door_fix) add-on corrects their swing. Both add-ons work independently.

Pistols and rifles can break locks, but only shotguns damage hinges. When a pellet hits a vulnerable hinge, that volley damages the hinges only. Locked and unlocked doors follow the same breach rules.

**Third-party shotguns** are detected automatically. For bullet hits, Forced Entry recognizes `ammo/shotgun.ammo`, the `shotgun` tag on the weapon or its attack, or the combination of `HoldType = "shotgun"` and `Ballistics.Pellets > 1`. Authors using custom damage systems can pass `shotgun` in `DamageInfo.Tags`. A weapon name alone is insufficient.

Hinges work in **Hybrid** and **Physics** when detachment is allowed for shotguns. Each leaf needs its own door component, collider and pivot. The default targets sit 10% of the door height from the top and bottom on the pivot side. Map authors can place direct children named `hinge_top` and `hinge_bottom` on each leaf to override those positions.

## Host settings

Hold **Q** to open the spawn menu, then go to **Settings → Server → Forced Entry**. Only the host can change these settings. The menu follows the game's language and supports English and Russian.

| Section | What you can change |
| --- | --- |
| General | Enable breaching, set door health and recovery time, or let the map choose the opening direction. |
| Gunfire | Toggle bullet damage, adjust damage and opening speed, and set the handle bonus and hit radius. |
| Explosions | Toggle blast damage, adjust its multiplier and opening speed, and set the minimum damage a blast must deal to count. |
| Door physics | Choose a mode, allow shotgun damage to hinges, and adjust the blast threshold, launch force, impact damage, and panel lifetime. |
| Hinges | Set hinge health, hit radius, required hinges, sag and automatic repair. |
| Sound and effects | Toggle lock and hinge sounds and sparks independently. Adjust the add-on’s volume without changing weapon sounds. |

For an **explosives-only** game, turn off **Bullet damage** and leave **Explosion damage** on.

Choose **Apply** to update the game immediately and save your settings for future sessions. **Restore defaults** resets the form. Select **Apply** to confirm.

### Configuration file

On first launch, the add-on creates `sbox/data/facepunch/sandbox/forced_entry.json` on the host. The in-game menu saves to the same file. If you edit it manually, the add-on checks for changes every three seconds of game time. Missing keys use their defaults. If the JSON is invalid, the last working settings stay in effect.

| JSON key | Default | Description |
| --- | ---: | --- |
| `ActiveBreach` | `true` | Enable breaching. Turning it off ends active cooldowns. |
| `InitialHealth` | `100` | Health per door. Minimum 1. |
| `Recovery` | `30` | Seconds before the door can be used or breached again. |
| `DirectionalOpening` | `true` | Open hinged doors away from the shot or blast. Set to `false` to use the map’s opening direction. |
| `BulletEnabled` | `true` | Allow bullets to damage doors. |
| `BulletDamageMultiplier` | `1` | Scale bullet damage before applying the handle bonus. |
| `Speed` | `500` | Opening speed when a bullet breaches the door. |
| `Multiplier` | `2` | Additional damage multiplier for bullets that hit the handle. |
| `Radius` | `5` | Maximum distance from the handle for the bonus, in world units. |
| `ExplosionEnabled` | `true` | Allow explosions to damage doors. |
| `ExplosionDamageMultiplier` | `1.5` | Scale blast damage received by the door. |
| `ExplosionOpenSpeed` | `800` | Opening speed when a blast breaches the door. |
| `MinimumExplosionDamage` | `0` | Ignore blasts below this damage threshold before applying the multiplier. |
| `Mode` | `Hybrid` | Choose `Classic`, `Physics`, or `Hybrid`. |
| `DetachEnabled` | `true` | Allow hinged doors to break free. Turn off to keep every door on its hinges. |
| `ShotgunDetachEnabled` | `true` | Allow shotgun pellets to damage hinges. The shotgun can still break locks when disabled. |
| `DetachThreshold` | `75` | Minimum damage from the finishing explosion in Hybrid mode. |
| `LaunchMultiplier` | `1` | Scale launch speed and spin from 0 to 5. |
| `ImpactDamageEnabled` | `false` | Allow a fast-moving door to damage players and other damageable objects. |
| `DebrisLifetime` | `15` | Seconds before the loose panel disappears. Recovery always removes it first if it ends sooner. |
| `HingesEnabled` | `true` | Enable separate damage to the upper and lower hinges. |
| `HingeHealth` | `20` | Health of each hinge, independent of door health. |
| `HingeRadius` | `5` | Hit radius around each hinge in world units, measured across the door face. |
| `RequireBothHinges` | `true` | Turn off to detach a leaf as soon as either hinge breaks. |
| `SagAngle` | `4` | Tilt in degrees after the first hinge breaks. Set to 0 to disable sag. |
| `HingeAutoRepair` | `true` | Automatically repair both hinges on each leaf. |
| `HingeRepairDelay` | `60` | Seconds before repair (1–600). The timer starts on the first hinge hit. |
| `RestartHingeRepair` | `true` | Restart the timer on subsequent hinge hits on the same leaf. |
| `SmoothHingeRepair` | `true` | Ease the leaf back into place after repair. Disable for instant alignment. |
| `SoundEnabled` | `true` | Play a sound when a lock or hinge breaks. |
| `SoundVolume` | `100` | Volume of these sounds for all players, from 0 to 100%. |
| `EffectsEnabled` | `true` | Show sparks when a lock or hinge breaks. |

Opening speed is measured in degrees per second for hinged doors and world units per second for sliding doors. The minimum speed is 1. Changing `InitialHealth` preserves each door’s remaining health percentage. Speed and recovery time are set when the door is breached.

For example, with 100 health and a 1.5× blast multiplier, 67 damage is enough to breach a door in one blast. Set `"MinimumExplosionDamage": 67` to prevent weaker blasts from adding up.

## Map compatibility

Forced Entry works with standard Sandbox doors (`Sandbox.Mapping.Door`) that have a collider on the door itself. Decorative doors and custom door controllers aren't supported. The handle bonus requires a bone, attachment, or direct child named `handle`. Doors without one still take normal damage.
