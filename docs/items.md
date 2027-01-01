# Icarus Complete Item Reference

> Extracted directly from **Icarus Dedicated Server** (`D_ItemsStatic` / `D_Itemable`, Steam App ID `2089300`, Build ID `27490109`).
> **Total items:** `3,232` (`3,178` inventory items + `54` internal/non-inventory entities).

## How to Use

### In-Game / Console (`/give`)

```text
/give <RowID> [count] [player]
```

- **Row IDs** are the exact backticked identifiers in the first column below (for example: `/give Iron_Ingot 50` or `/give Longbow 1`).
- `count` is clamped to **1–100** per command invocation.

### Starter Kits (`helios\configs\helios.starter-kits\kits.json`)

```json
[
  {
    "name": "starter",
    "cooldownSeconds": 3600,
    "items": [
      { "itemRowName": "Stone_Axe", "count": 1 },
      { "itemRowName": "Stone_Pickaxe", "count": 1 },
      { "itemRowName": "Bandage", "count": 5 }
    ]
  }
]
```

## Table of Contents

- [Weapons](#weapons) (72)
- [Ammunition & Projectiles](#ammunition--projectiles) (94)
- [Armor & Suits](#armor--suits) (137)
- [Tools & Utility Gear](#tools--utility-gear) (409)
- [Attachments & Modules](#attachments--modules) (145)
- [Consumables, Food & Medicine](#consumables-food--medicine) (285)
- [Resources & Materials](#resources--materials) (339)
- [Building Pieces & Trim](#building-pieces--trim) (264)
- [Crafting Benches & Stations](#crafting-benches--stations) (51)
- [Deployables & Defenses](#deployables--defenses) (160)
- [Decorations, Trophies & Vestiges](#decorations-trophies--vestiges) (621)
- [Mounts, Creatures & Fish](#mounts-creatures--fish) (80)
- [Quest & Mission Items](#quest--mission-items) (59)
- [Workshop / Orbital Meta Items](#workshop--orbital-meta-items) (406)
- [Other Inventory Items](#other-inventory-items) (56)
- [Internal / Non-Inventory Entities](#internal--non-inventory-entities) (54)

## Weapons

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Pistol_T4` | Advanced Pistol | 1 | 1.8 kg | A pistol that utilizes the best planetside tech available. |
| `Rifle_Assault_T4` | Assault Rifle | 1 | 5.5 kg | An automatic firearm that fires mid caliber rounds. Works with Rifle Attachments and Talents. |
| `Rifle_BoltAction` | Bolt Action Rifle | 1 | 4 kg | A single-shot bolt action, packs a punch. |
| `Bone_Throwing_Spear` | Bone Javelin | 20 | 0.4 kg | A bone blade improves ranged damage. |
| `Bone_Spear` | Bone Spear | 1 | 1 kg | A bone blade improves melee damage. |
| `Carbon_Throwing_Spear` | Carbon Javelin | 20 | 0.4 kg | A light, resilient spear made of layered carbon fiber. |
| `Carbon_Spear` | Carbon Spear | 1 | 1 kg | A light, resilient spear made of layered carbon fiber. |
| `Caveworm_Bow` | Caveworm Bow | 1 | 1 kg | A hard-won trophy turned into a weapon |
| `Caveworm_Throwing_Spear` | Caveworm Javelin | 20 | 0.4 kg | A spear crafted from an ancient organism's armor. |
| `Caveworm_Spear` | Caveworm Spear | 1 | 1 kg | A spear crafted from an ancient organism's armor. |
| `Cold_Steel_Throwing_Spear` | Cold Steel Javelin | 20 | 0.5 kg | An aerodynamic spear crafted using Cold Steel, unique to Icarus. |
| `Cold_Steel_Spear` | Cold Steel Spear | 1 | 0.5 kg | A sturdy Spear crafted using Cold Steel, unique to Icarus. |
| `Dropship_Grenade_T4` | Composite Dropship Recall Beacon | 1 | 0.5 kg | Once thrown if the landing area is determined to be valid, will call your dropship to your current location. |
| `Composite_Throwing_Spear` | Composite Javelin | 20 | 1 kg | Low weight, high strength, extreme damage. |
| `Composite_Spear` | Composite Spear | 1 | 1 kg | Low weight, high strength, extreme damage. |
| `Compound_Bow` | Compound Bow | 1 | 1 kg | Lightweight, long-range lethality. |
| `Crossbow` | Crossbow | 1 | 1 kg | Heavy hitting with a slow reload, so make it count. |
| `Launcher_Ammo_Rudimentary_Grenade` | Crude Grenade | 10 | 0.3 kg | A makeshift grenade that can be thrown or used in a launcher. |
| `Flame_Thrower` | Flamethrower | 1 | 2.5 kg | A biofuel powered device which ejects fuel and ignites it when thrown. This can be filled in a composter. |
| `Flare_Gun` | Flare Gun | 1 | 0.8 kg | An Instrument which can be used to project your position into the sky. |
| `Frag_Grenade` | Frag Grenade | 10 | 0.5 kg | A basic fragmentation grenade design. |
| `Ape_Grenade` | Garganutan Grenade | 10 | 0.05 kg | A high-tech sonic grenade which causes creatures to become frenzied and attack each other. |
| `Slug_Grenade` | Hammerhead Grenade | 10 | 0.5 kg | A sticky grenade that will attach to whatever it lands on and then explode shortly after, leaving behind a pool of slime obtained from a Hammerhead slug. |
| `Rifle_Hunting` | Hunting Rifle | 1 | 4 kg | A powerful rifle, ideal for big game hunting. |
| `Frag_Grenade_Impact` | Impact Grenade | 10 | 0.5 kg | A fragmentation grenade that will explode on impact. |
| `Metal_Throwing_Spear` | Iron Javelin | 20 | 0.4 kg | An iron spearhead, improving defensive power and range. |
| `Metal_Spear` | Iron Spear | 1 | 1 kg | An iron spearhead, improving defensive power and range. |
| `Laser_Pistol` | Laser Sidearm | 1 | 2.5 kg | A compact device that creates hard light bullets through a complicated process of focusing energy through a ruby lens. |
| `Lithium_Bow` | Lithium Bow | 1 | 2.5 kg | A bow expertly crafted with Lithium. |
| `Lithium_Crossbow` | Lithium Crossbow | 1 | 2.5 kg | A crossbow expertly crafted with Lithium. |
| `Lithium_Throwing_Spear` | Lithium Javelin | 20 | 1 kg | A javelin expertly crafted with Lithium. |
| `Lithium_Spear` | Lithium Spear | 1 | 1 kg | A spear expertly crafted with Lithium. |
| `Longbow` | Longbow | 1 | 1 kg | A powerful, but heavy long-range weapon. |
| `Iron_Wood_Throwing_Spear` | Miasmic Javelin | 20 | 0.5 kg | A toxin-coated Throwing Spear, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Iron_Wood_Spear` | Miasmic Spear | 1 | 0.5 kg | A toxin-coated Spear, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Molotov` | Molotov | 5 | 0.3 kg | A glass bottle that will explode on impact, leaving behind a small fire. |
| `Obsidian_Throwing_Spear` | Obsidian Javelin | 20 | 0.5 kg | An aerodynamic spear created with a sharpened point of Obsidian. |
| `Obsidian_Spear` | Obsidian Spear | 1 | 0.5 kg | A lightweight spear created with a sharpened point of Obsidian. |
| `Pistol_Handgun` | One-Shot Pistol | 1 | 0.8 kg | A serviceable handgun. |
| `Platinum_Crossbow` | Platinum Crossbow | 1 | 1 kg | A crossbow that automatically reloads for rapid fire. |
| `Platinum_Throwing_Spear` | Platinum Javelin | 20 | 0.4 kg | Priceless on Earth. A projectile on Icarus. |
| `Platinum_Spear` | Platinum Spear | 1 | 1 kg | Priceless on Earth. An advanced survival tool on Icarus. |
| `Rock_Golem_Grenade` | Quarrite Grenade | 10 | 0.5 kg | Explodes into many sharp objects that damage and slow. |
| `Rock_Golem_Gun` | Quarrite Gun | 1 | 1 kg | A Pneumatic Gun crafted from Quarrite materials. Launches stones which shatter on impact. |
| `Recurve_Bow` | Recurve Bow | 1 | 1 kg | With higher energy, recurve bows increase range and power. |
| `IceMammoth_Throwing_Spear` | Rimetusk Javelin | 20 | 0.75 kg | An impressive Javelin crafted from the spoils of defeating a Rimetusk. |
| `IceMammoth_Spear` | Rimetusk Spear | 1 | 2 kg | An impressive spear crafted from the spoils of defeating a Rimetusk. |
| `Farmers_Shotgun` | Rusty Shotgun | 1 | 3 kg | A crude shotgun hastily pulled together |
| `Sandworm_Bow` | Sandworm Bow | 1 | 1 kg | A bow fashioned from the stronger scales of a Sandworm. |
| `Sandworm_Throwing_Spear` | Sandworm Javelin | 20 | 0.4 kg | A spear crafted from an ancient organism's armor. |
| `Sandworm_Spear` | Sandworm Spear | 1 | 1 kg | A spear crafted from an ancient organism's armor. |
| `Sandwyrm_Bow` | Sandwyrm Queen Bow | 1 | 2.5 kg | A high-tension recurve bow made from organic composites. |
| `Submachine_Gun_Sandwyrm` | Sandwyrm Submachine Gun | 1 | 3 kg | An automatic firearm that fires low caliber pistol rounds. Works with Pistol Attachments and Talents. |
| `Scorpion_Crossbow` | Scorpion Crossbow | 1 | 1.5 kg | An impressive crossbow crafted from the spoils of defeating a Giant Scorpion. |
| `Submachine_Gun_Scout` | Scouts Submachine Gun | 1 | 3 kg | An automatic firearm that fires low caliber pistol rounds. Works with Pistol Attachments and Talents. Specially designed for the Eden Scouts. |
| `Pistol_T3` | Semi-Automatic Pistol | 1 | 1.5 kg | A weapon with decent bang for your buck. |
| `Shotgun` | Shotgun | 1 | 4 kg | The reliable and timeless pump-action, savage at short range. |
| `T2_Launcher` | Single Barrel Launcher | 1 | 2.5 kg | A rudimentry launcher that can fire flares, grenades and other items typically thrown. |
| `Launcher_Ammo_Rudimentary_Smoke` | Smoke Bomb | 10 | 0.3 kg | A makeshift smoke grenade that can be thrown or used in a launcher. |
| `Smoke_Grenade` | Smoke Grenade | 10 | 0.5 kg | A canister grenade, used for drawing attention or concealing. |
| `Steel_Throwing_Spear` | Steel Javelin | 20 | 0.4 kg | A light, strong traditional spear design that holds its edge. |
| `Steel_Spear` | Steel Spear | 1 | 1 kg | A light, strong traditional spear design that holds its edge. |
| `Rifle_Assault` | Submachine Gun | 1 | 3 kg | An automatic firearm that fires low caliber pistol rounds. Works with Pistol Attachments and Talents. |
| `Submachine_Gun` | Submachine Gun | 1 | 3 kg | An automatic firearm that fires low caliber pistol rounds. Works with Pistol Attachments and Talents. |
| `Titanium_Crossbow` | Titanium Crossbow | 1 | 1 kg | A powerful weapon to help you tackle whatever Icarus throws at you. |
| `Titanium_Throwing_Spear` | Titanium Javelin | 20 | 0.4 kg | A powerful, precise projectile weapon. |
| `Titanium_Spear` | Titanium Spear | 1 | 1 kg | A powerful, precise combat weapon. |
| `Shotgun_T4` | Trench Shotgun | 1 | 4.5 kg | An advanced weapon that packs a real punch. |
| `WaterBomb` | Water Bomb | 25 | 0.05 kg | A thrown device for fire fighting. |
| `Wood_Bow` | Wood Bow | 1 | 1 kg | A primitive bow with limited range and durability. |
| `Wood_Throwing_Spear` | Wood Javelin | 20 | 0.4 kg | Simple to make, easy to break. |
| `Wood_Spear` | Wood Spear | 1 | 1 kg | Simple to make, easy to break. |

## Ammunition & Projectiles

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Ammo_Shell_Buckshot` | 12-Gauge Buckshot Shell | 100 | 0.01 kg | Standard 12 gauge "00" buckshot. |
| `Ammo_Shell_ColdSteel` | 12-Gauge Cold Steel Shell | 100 | 0.01 kg | This deadly shotgun ammunition is cast in Cold Steel, giving you an edge in the wilderness of Icarus. |
| `Ammo_Shell_Explosive` | 12-Gauge Explosive Shell | 100 | 0.01 kg | Explosive 12 gauge shotgun round. |
| `Ammo_Shell_Lithium` | 12-Gauge Lithium Shell | 100 | 0.01 kg | This deadly shotgun ammunition is cast in Lithium, giving you an edge in the wilderness of Icarus. |
| `Ammo_Shell_Ironwood` | 12-Gauge Miasmic Shell | 100 | 0.01 kg | This deadly shotgun ammunition is coated in a Miasmic film, giving you an edge in the wilderness of Icarus. |
| `Ammo_Shell_Obsidian` | 12-Gauge Obsidian Shell | 100 | 0.01 kg | This deadly shotgun ammunition is crafted from Obsidian, giving you an edge in the wilderness of Icarus. |
| `Ammo_Shell_Slug` | 12-Gauge Slug | 100 | 0.01 kg | Standard 12 gauge slug round. |
| `Ammo_Shell_Uranium` | 12-Gauge Uranium Shell | 100 | 0.01 kg | This deadly shotgun ammunition is cast in Uranium, giving you an edge in the wilderness of Icarus. |
| `Ammo_AssaultRifle_Round_Armor_Piercing` | 5.56mm Armor Piercing Round | 100 | 0.01 kg | 5.56mm ammunition which can pierce the toughest surfaces |
| `Ammo_AssaultRifle_Round_Cold_Steel` | 5.56mm Cold Steel Round | 100 | 0.01 kg | A sturdy round crafted using Cold Steel, unique to Icarus. |
| `Ammo_AssaultRifle_Round_Explosive` | 5.56mm Explosive Round | 100 | 0.01 kg | Explosive 5.56mm ammunition. |
| `Ammo_AssaultRifle_Round_Incendiary` | 5.56mm Incendiary Round | 100 | 0.01 kg | 5.56mm ammunition which can ignite flammable targets. |
| `Ammo_AssaultRifle_Round_Lithium` | 5.56mm Lithium Round | 100 | 0.01 kg | A sturdy round crafted using Lithium, unique to Icarus. |
| `Ammo_AssaultRifle_Round_Iron_Wood` | 5.56mm Miasmic Round | 100 | 0.01 kg | A toxin-coated round, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Ammo_AssaultRifle_Round_Obsidian` | 5.56mm Obsidian Round | 100 | 0.01 kg | A lightweight round created with a sharpened point of Obsidian. |
| `Ammo_AssaultRifle_Round` | 5.56mm Round | 100 | 0.01 kg | Standard NATO 5.56mm ammunition. |
| `Ammo_AssaultRifle_Round_Uranium` | 5.56mm Uranium Round | 100 | 0.01 kg | A sturdy round crafted using Uranium, unique to Icarus. |
| `Ammo_Rifle_Round_Armor_Piercing` | 7.62mm Armor Piercing Round | 100 | 0.01 kg | 7.62mm ammunition which can pierce the toughest surfaces |
| `Ammo_Rifle_Round_Cold_Steel` | 7.62mm Cold Steel Round | 100 | 0.01 kg | A sturdy round crafted using Cold Steel, unique to Icarus. |
| `Ammo_Rifle_Round_Explosive` | 7.62mm Explosive Round | 100 | 0.01 kg | Explosive 7.62mm ammunition. |
| `Ammo_Rifle_Round_Incendiary` | 7.62mm Incendiary Round | 100 | 0.01 kg | 7.62mm ammunition which can ignite flammable targets. |
| `Ammo_Rifle_Round_Lithium` | 7.62mm Lithium Round | 100 | 0.01 kg | A sturdy round crafted using Lithium, unique to Icarus. |
| `Ammo_Rifle_Round_Iron_Wood` | 7.62mm Miasmic Round | 100 | 0.01 kg | A toxin-coated round, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Ammo_Rifle_Round_Obsidian` | 7.62mm Obsidian Round | 100 | 0.01 kg | A lightweight round created with a sharpened point of Obsidian. |
| `Ammo_Rifle_Round` | 7.62mm Round | 100 | 0.01 kg | Standard NATO 7.62mm ammunition. |
| `Ammo_Rifle_Round_Uranium` | 7.62mm Uranium Round | 100 | 0.01 kg | A sturdy round crafted using Uranium, unique to Icarus. |
| `Ammo_Pistol_Round_Armor_Piercing` | 9mm Armor Piercing Round | 100 | 0.01 kg | 9mm ammunition which can pierce the toughest surfaces. |
| `Ammo_Pistol_Round_Cold_Steel` | 9mm Cold Steel Round | 100 | 0.01 kg | A sturdy round crafted using Cold Steel, unique to Icarus. |
| `Ammo_Pistol_Round_Explosive` | 9mm Explosive Round | 100 | 0.01 kg | Explosive 9mm ammunition. |
| `Ammo_Pistol_Round_Incendiary` | 9mm Incendiary Round | 100 | 0.01 kg | 9mm ammunition which can ignite flammable targets. |
| `Ammo_Pistol_Round_Lithium` | 9mm Lithium Round | 100 | 0.01 kg | 9mm ammunition made with Lithium which can cause Electroshock. |
| `Ammo_Pistol_Round_Iron_Wood` | 9mm Miasmic Round | 100 | 0.01 kg | A toxin-coated round, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Ammo_Pistol_Round_Obsidian` | 9mm Obsidian Round | 100 | 0.01 kg | A lightweight round created with a sharpened point of Obsidian. |
| `Ammo_Pistol_Round` | 9mm Round | 100 | 0.01 kg | Reliable 9mm ammunition. |
| `Ammo_Pistol_Round_Uranium` | 9mm Uranium Round | 100 | 0.01 kg | 9mm ammunition made with Uranium which can inflict Radiation Sickness. |
| `Aluminium_Arrow` | Aluminium Arrow | 100 | 0.01 kg | A mid-grade, lightweight arrow giving decent range and damage. |
| `Black_Wolf_Arrow` | Black Wolf Arrow | 100 | 0.01 kg | An arrow made from the teeth of an intimidating predator. |
| `Black_Wolf_Throwing_Knife` | Black Wolf Throwing Knife | 50 | 0.2 kg | A knife made from the teeth of an intimidating predator. |
| `Bone_Arrow` | Bone Arrow | 100 | 0.01 kg | A primitive arrow, dealing greater damage than stone. |
| `Bone_Throwing_Knife` | Bone Throwing Knife | 50 | 0.2 kg | Stronger, lighter and sharper than its stone cousin. |
| `Carbon_Arrow` | Carbon Arrow | 100 | 0.01 kg | Strength and lightness combined in one hard-hitting package. |
| `Caveworm_Arrow` | Caveworm Arrow | 100 | 0.01 kg | A rare and resilient projectile. |
| `Caveworm_Throwing_Knife` | Caveworm Throwing Knife | 50 | 0.2 kg | A rare, highly durable blade. |
| `Cold_Steel_Arrow` | Cold Steel Arrow | 100 | 0.03 kg | A sturdy Arrow crafted using Cold Steel, unique to Icarus. |
| `Cold_Steel_Bolt` | Cold Steel Bolt | 100 | 0.02 kg | A sturdy Bolt crafted using Cold Steel, unique to Icarus. |
| `Cold_Steel_Throwing_Knife` | Cold Steel Throwing Knife | 50 | 0.25 kg | A sturdy Throwing Knife crafted using Cold Steel, unique to Icarus. |
| `Composite_Arrow` | Composite Arrow | 100 | 0.01 kg | For power and weight, nothing compares. |
| `Copper_Bolt` | Copper Bolt | 100 | 0.01 kg | Lightweight and strong, the copper bolt hits hard over distance. |
| `Copper_Nail` | Copper Nail | 100 | 0.01 kg | Lightweight copper fastener. |
| `Ammo_Crude` | Crude Ammo | 100 | 0.01 kg | A very basic ammo type that can only be used by low tier firearms. |
| `Soldier_Rifle_Round` | Crude Ammo | 100 | 0.01 kg | A very basic ammo type that can only be used by low tier firearms. |
| `Ammo_EDS` | Enzymatic Mutation Ammo | 100 | 0.01 kg | An Enzyme Delivery System - a hard outer case with Enzymes inside. Use with your favorite projectile-firing weapon - pistol, shotgun or rifle. |
| `Fire_Arrow` | Fire Arrow | 100 | 0.01 kg | Share the warmth. |
| `FireWhacker` | Fire Whacker | 1 | 0.5 kg | Quickly beats out fires. |
| `DEV_Fireball` | Fireball | 1 | 0.01 kg | Great ball 'o fire! |
| `Flare_Blue` | Flare (Blue) | 10 | 0.01 kg | Lights up the surrounding area in a blue light. |
| `Flare_Green` | Flare (Green) | 10 | 0.01 kg | Lights up the surrounding area in a green light. |
| `Flare_Red` | Flare (Red) | 10 | 0.01 kg | Lights up the surrounding area in a red light. |
| `Flare_Yellow` | Flare (Yellow) | 10 | 0.01 kg | Lights up the surrounding area in a yellow light. |
| `Flare_Arrow` | Flare Arrow | 100 | 0.01 kg | Projects your position into the sky. |
| `Flint_Arrow` | Flint Arrow | 100 | 0.01 kg | Flies further, hits harder than stone or bone. |
| `Metal_Bolt` | Iron Bolt | 100 | 0.02 kg | A hard-hitting iron bolt, trading distance for damage. |
| `Iron_Nail` | Iron Nail | 100 | 0.01 kg | An inter-fibrous friction fastener. |
| `Metal_Throwing_Knife` | Iron Throwing Knife | 50 | 0.2 kg | A short, clip-point blade for better defense and swifter skinning. |
| `Lithium_Arrow` | Lithium Arrow | 100 | 0.03 kg | An electrically charged arrow, carefully crafted using lithium harvested from Icarus. |
| `Lithium_Bolt` | Lithium Bolt | 100 | 0.02 kg | An electrically charged bolt, carefully crafted using lithium harvested from Icarus. |
| `Lithium_Throwing_Knife` | Lithium Throwing Knife | 50 | 1 kg | A throwing knife expertly crafted with Lithium. |
| `Iron_Wood_Arrow` | Miasmic Arrow | 100 | 0.03 kg | A toxin-coated Arrow, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Iron_Wood_Bolt` | Miasmic Bolt | 100 | 0.01 kg | A toxin-coated Bolt, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Iron_Wood_Throwing_Knife` | Miasmic Throwing Knife | 50 | 0.25 kg | A toxin-coated Throwing Knife, carefully crafted using Miasma harvested from Icarus wildlife. |
| `Obsidian_Arrow` | Obsidian Arrow | 100 | 0.03 kg | A lightweight arrow created with a sharpened point of Obsidian. |
| `Obsidian_Bolt` | Obsidian Bolt | 100 | 0.02 kg | A lightweight bolt created with a sharpened point of Obsidian. |
| `Obsidian_Throwing_Knife` | Obsidian Throwing Knife | 50 | 0.25 kg | A lightweight throwing knife created with a sharpened blade of Obsidian. |
| `Platinum_Bolt` | Platinum Bolt | 100 | 0.02 kg | Hard-hitting, if not priceless. |
| `Platinum_Throwing_Knife` | Platinum Throwing Knife | 50 | 0.2 kg | A precision blade, stronger than steel. |
| `Poison_Arrow` | Poison Arrow | 100 | 0.01 kg | Slow death, with a point. |
| `Drill_Arrow` | Prototype Drill Arrow | 100 | 0.05 kg | An experimental arrow which deals extra damage against Quarrites and can mine ores. |
| `Rock_Golem_Grenade_Caltrops` | Quarrite Caltrops | 1 | 0.05 kg | The sharp remains of a Quarrite Grenade. Will slow and cause damage when stepped on. |
| `Sandworm_Arrow` | Sandworm Arrow | 100 | 0.01 kg | A rare and resilient projectile. |
| `Sandworm_Throwing_Knife` | Sandworm Throwing Knife | 50 | 0.2 kg | A rare, highly durable blade. |
| `Chainsaw_Sawblade` | Sawblade | 20 | 0.5 kg | Sawblades for the Timber Extraction Unit. |
| `Steel_Arrow` | Steel Arrow | 100 | 0.01 kg | A stronger arrow head, more durable than flint. |
| `Steel_Bolt` | Steel Bolt | 100 | 0.02 kg | A hard-hitting steel bolt, trading distance for damage. |
| `Steel_Throwing_Knife` | Steel Throwing Knife | 50 | 0.2 kg | A tempered needlepoint hunting blade. |
| `MonkeyStick` | Stick | 100 | 0.01 kg | Small branches, easily fashioned into basic tools. |
| `Stick` | Stick | 100 | 0.01 kg | Small branches, easily fashioned into basic tools. |
| `Stone` | Stone | 100 | 0.3 kg | Chunks of sedimentary rock, easily worked. |
| `Stone_Arrow` | Stone Arrow | 100 | 0.01 kg | The most basic version of an ancient weapon. |
| `Stone_Throwing_Knife` | Stone Throwing Knife | 50 | 0.2 kg | A basic, balanced blade for taking down foes at medium distances. |
| `Titanium_Arrow` | Titanium Arrow | 100 | 0.01 kg | An extremely light, strong projectile. |
| `Titanium_Bolt` | Titanium Bolt | 100 | 0.02 kg | A high-damage projectile. |
| `Titanium_Throwing_Knife` | Titanium Throwing Knife | 50 | 0.2 kg | A blade as hard and lightweight as life itself. |
| `Uranium_Arrow` | Uranium Arrow | 100 | 0.03 kg | An arrow crafted from inert uranium metal. |
| `Uranium_Bolt` | Uranium Bolt | 100 | 0.02 kg | A bolt crafted from inert uranium metal. |

## Armor & Suits

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Polarbear_Arms` | Arctic Arm Armor | 1 | 1 kg | Tough and lightweight fur gloves offering extreme protection against low temperatures. |
| `Polarbear_Chest` | Arctic Chest Armor | 1 | 4 kg | Strong, lightweight body armor with extreme protection against cold. |
| `Polarbear_Feet` | Arctic Feet Armor | 1 | 1 kg | Highly insulated, lightweight protective fur boots. |
| `PolarBear_Armor_Head` | Arctic Head Armor | 1 | 2 kg | Lightweight, highly insulated head protection. |
| `Polarbear_Head_Armor_Yeti` | Arctic Head Armor (Frostfoot) | 1 | 2 kg | Lightweight, highly insulated head protection. |
| `Polarbear_Legs` | Arctic Leg Armor | 1 | 4 kg | Lightweight fur armor for the lower body, offering exceptional insulation. |
| `ArcticArmor_Arms` | Arctic Survival Arms Armor | 1 | 1 kg | Robust Armor Designed to Withstand the Depths of Arctic Zones. |
| `ArcticArmor_Chest` | Arctic Survival Chest Armor | 1 | 2 kg | Robust Armor Designed to Withstand the Depths of Arctic Zones. |
| `ArcticArmor_Feet` | Arctic Survival Feet Armor | 1 | 2 kg | Robust Armor Designed to Withstand the Depths of Arctic Zones. |
| `ArcticArmor_Head` | Arctic Survival Head Armor | 1 | 1 kg | Robust Armor Designed to Withstand the Depths of Arctic Zones. |
| `ArcticArmor_Legs` | Arctic Survival Legs Armor | 1 | 2 kg | Robust Armor Designed to Withstand the Depths of Arctic Zones. |
| `Alloy_Armor_Arms` | Bastion Armor Arms | 1 | 2 kg | Crafting through a process of combining metals to create a strong protective armor. |
| `Alloy_Armor_Chest` | Bastion Armor Chest | 1 | 2 kg | Crafting through a process of combining metals to create a strong protective armor. |
| `Alloy_Armor_Feet` | Bastion Armor Feet | 1 | 2 kg | Crafting through a process of combining metals to create a strong protective armor. |
| `Alloy_Armor_Legs` | Bastion Armor Legs | 1 | 2 kg | Crafting through a process of combining metals to create a strong protective armor. |
| `Alloy_Armor_Head` | Bastion Head Armor | 1 | 2 kg | Crafting through a process of combining metals to create a strong protective armor. |
| `Black_Wolf_Arms` | Black Wolf Arm Armor | 1 | 1 kg | A piece of specialty armor perfect for hunting in the forests of Icarus. |
| `Black_Wolf_Chest` | Black Wolf Chest Armor | 1 | 1.5 kg | A piece of specialty armor perfect for hunting in the forests of Icarus. |
| `Black_Wolf_Feet` | Black Wolf Feet Armor | 1 | 0.5 kg | A piece of specialty armor perfect for hunting in the forests of Icarus. |
| `Black_Wolf_Head` | Black Wolf Head Armor | 1 | 0.5 kg | A piece of specialty armor perfect for hunting in the forests of Icarus. |
| `Black_Wolf_Legs` | Black Wolf Legs Armor | 1 | 1.5 kg | A piece of specialty armor perfect for hunting in the forests of Icarus. |
| `Bone_Arms` | Bone Arm Armor | 1 | 1 kg | A fearsome piece of armor that is created from your previous foes. |
| `Bone_Chest` | Bone Chest Armor | 1 | 2 kg | A fearsome piece of armor that is created from your previous foes. |
| `Bone_Feet` | Bone Feet Armor | 1 | 1 kg | A fearsome piece of armor that is created from your previous foes. |
| `Bone_Head` | Bone Head Armor | 1 | 1 kg | A fearsome piece of armor that is created from your previous foes. |
| `Bone_Legs` | Bone Leg Armor | 1 | 2 kg | A fearsome piece of armor that is created from your previous foes. |
| `Brownbear_Arms` | Brown Bear Arm Armor | 1 | 1 kg | This homemade armor provides an increase to melee fighting skills. |
| `Brownbear_Chest` | Brown Bear Chest Armor | 1 | 4 kg | This homemade armor provides an increase to melee fighting skills. |
| `Brownbear_Feet` | Brown Bear Feet Armor | 1 | 1 kg | This homemade armor provides an increase to melee fighting skills. |
| `BrownBear_Armor_Head` | Brown Bear Head Armor | 1 | 2 kg | This homemade armor provides an increase to melee fighting skills. |
| `Brownbear_Legs` | Brown Bear Leg Armor | 1 | 4 kg | This homemade armor provides an increase to melee fighting skills. |
| `SandArmor_Arms` | Carbonweave Arms Armor | 1 | 1 kg | Resilient Armor Designed Withstand the Extremely Hot Temperatures and Focus on Survival. |
| `SandArmor_Backpack` | Carbonweave Backpack | 1 | 1 kg | A powered backpack that emits an aura of fall damage reduction and is made to help protect against exposure. Can be recharged at the Charging Station. |
| `SandArmor_Chest` | Carbonweave Chest Armor | 1 | 1 kg | Resilient Armor Designed Withstand the Extremely Hot Temperatures and Focus on Survival. |
| `SandArmor_Feet` | Carbonweave Feet Armor | 1 | 1 kg | Resilient Armor Designed Withstand the Extremely Hot Temperatures and Focus on Survival. |
| `SandArmor_Head` | Carbonweave Head Armor | 1 | 1 kg | Resilient Armor Designed Withstand the Extremely Hot Temperatures and Focus on Survival. |
| `SandArmor_Legs` | Carbonweave Legs Armor | 1 | 1 kg | Resilient Armor Designed Withstand the Extremely Hot Temperatures and Focus on Survival. |
| `CavewormScale_Arms` | Caveworm Arms Armor | 1 | 0.38 kg | Armor made from the Remains of a Caveworm. |
| `CavewormScale_Chest` | Caveworm Chest Armor | 1 | 1 kg | Armor made from the Remains of a Caveworm. |
| `CavewormScale_Feet` | Caveworm Feet Armor | 1 | 0.38 kg | Armor made from the Remains of a Caveworm. |
| `CavewormScale_Head` | Caveworm Head Armor | 1 | 0.75 kg | Armor made from the Remains of a Caveworm. |
| `CavewormScale_Legs` | Caveworm Leg Armor | 1 | 1 kg | Armor made from the Remains of a Caveworm. |
| `Cloth_Arms` | Cloth Arm Armor | 1 | 0.5 kg | Light and easily craftable, offering low protection and decent insulation. |
| `Cloth_Chest` | Cloth Chest Armor | 1 | 0.75 kg | Light and easily craftable, offering low protection and decent insulation. |
| `Cloth_Feet` | Cloth Feet Armor | 1 | 0.5 kg | Light and easily craftable, offering low protection and decent insulation. |
| `Cloth_Head` | Cloth Head Armor | 1 | 0.5 kg | Light and easily craftable, offering low protection and decent insulation. |
| `Cloth_Legs` | Cloth Leg Armor | 1 | 0.75 kg | Light and easily craftable, offering low protection and decent insulation. |
| `Composite_Arms` | Composite Arms Armor | 1 | 0.75 kg | Heavy HDP armor with unmatched impact protection and insulation. |
| `Composite_Chest` | Composite Chest Armor | 1 | 2.5 kg | Heavy HDP armor with unmatched impact protection and insulation. |
| `Composite_Feet` | Composite Feet Armor | 1 | 0.75 kg | Heavy HDP armor with unmatched impact protection and insulation. |
| `Composite_Head` | Composite Head Armor | 1 | 1.5 kg | Heavy HDP armor with unmatched impact protection and insulation. |
| `Composite_Legs` | Composite Legs Armor | 1 | 2.5 kg | Heavy HDP armor with unmatched impact protection and insulation. |
| `Radiation_Protection_Armor_Arms` | Containment Arm Armor | 1 | 2 kg | Adapted from HazMat exosuits, this configuration keeps you mobile while minimizing exposure. |
| `Radiation_Protection_Armor_Chest` | Containment Chest Armor | 1 | 2 kg | Adapted from HazMat exosuits, this configuration keeps you mobile while minimizing exposure. |
| `Radiation_Protection_Armor_Feet` | Containment Feet Armor | 1 | 2 kg | Adapted from HazMat exosuits, this configuration keeps you mobile while minimizing exposure. |
| `Radiation_Protection_Armor_Head` | Containment Head Armor | 1 | 2 kg | Adapted from HazMat exosuits, this configuration keeps you mobile while minimizing exposure. |
| `Radiation_Protection_Armor_Legs` | Containment Leg Armor | 1 | 2 kg | Adapted from HazMat exosuits, this configuration keeps you mobile while minimizing exposure. |
| `Hard_Leather_Arms` | Cured Leather Arms Armor | 1 | 1 kg | Gauntlets, providing basic protection and insulation. |
| `T3_Backpack` | Cured Leather Backpack | 1 | 0.65 kg | A durable cured leather backpack that increases inventory space, carry weight capacity and reduces the weight of ore and wood. |
| `Hard_Leather_Chest` | Cured Leather Chest Armor | 1 | 2 kg | A basic cuirass, gives limited insulation and damage protection |
| `Hard_Leather_Feet` | Cured Leather Feet Armor | 1 | 1 kg | Roughly made boots, increase temperature and damage resistance. |
| `Hard_Leather_Head` | Cured Leather Head Armor | 1 | 1 kg | Headgear, providing some insulation and damage protection. |
| `Hard_Leather_Legs` | Cured Leather Leg Armor | 1 | 2 kg | Simple chausses, improving insulation and damage resistance. |
| `MinerArmor_Arms` | Dusty Miner Arms Armor | 1 | 1 kg | Specialised Armor Designed Specifically for Survival and Resource Retrieval in the Caves of Icarus. |
| `MinerArmor_Chest` | Dusty Miner Chest Armor | 1 | 2 kg | Specialised Armor Designed Specifically for Survival and Resource Retrieval in the Caves of Icarus. |
| `MinerArmor_Feet` | Dusty Miner Feet Armor | 1 | 1 kg | Specialised Armor Designed Specifically for Survival and Resource Retrieval in the Caves of Icarus. |
| `MinerArmor_Head` | Dusty Miner Head Armor | 1 | 1.5 kg | Specialised Armor Designed Specifically for Survival and Resource Retrieval in the Caves of Icarus. |
| `MinerArmor_Legs` | Dusty Miner Legs Armor | 1 | 2 kg | Specialised Armor Designed Specifically for Survival and Resource Retrieval in the Caves of Icarus. |
| `Fur_Arms` | Fur Arm Armor | 1 | 1 kg | Heavy fur gloves, extremely warm with moderate physical protection. |
| `Fur_Chest` | Fur Chest Armor | 1 | 4 kg | An armored fur jacket, giving warmth and reasonable damage protection. |
| `Fur_Feet` | Fur Feet Armor | 1 | 1 kg | Heavily insulated fur boots, offering moderate physical protection. |
| `Fur_Head` | Fur Head Armor | 1 | 2 kg | Heavy, warm and moderately protective headgear. |
| `Fur_Legs` | Fur Leg Armor | 1 | 4 kg | Heavy, strengthened fur leg armor, warm and moderately protective. |
| `Ape_Armor_Arms` | Garganutan Arms Armor | 1 | 0.5 kg | Armor crafted from the spoils of victory against a Garganutan. |
| `Ape_Armor_Chest` | Garganutan Chest Armor | 1 | 0.5 kg | Armor crafted from the spoils of victory against a Garganutan. |
| `Ape_Armor_Feet` | Garganutan Feet Armor | 1 | 0.5 kg | Armor crafted from the spoils of victory against a Garganutan. |
| `Ape_Armor_Head` | Garganutan Head Armor | 1 | 0.5 kg | Armor crafted from the spoils of victory against a Garganutan. |
| `Ape_Armor_Legs` | Garganutan Legs Armor | 1 | 0.5 kg | Armor crafted from the spoils of victory against a Garganutan. |
| `Ghillie_Arms` | Ghillie Arms Armor | 1 | 0.25 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Ghillie_Chest` | Ghillie Chest Armor | 1 | 0.75 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Ghillie_Feet` | Ghillie Feet Armor | 1 | 0.25 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Ghillie_Head` | Ghillie Head Armor | 1 | 0.5 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Ghillie_Legs` | Ghillie Leg Armor | 1 | 0.75 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Hazmat_Arms` | Hazmat Arm Armor | 1 | 0.75 kg | Offers Complete Protection Against Radiation at the Cost of Physical Protection. |
| `Hazmat_Chest` | Hazmat Chest Armor | 1 | 0.75 kg | Offers Complete Protection Against Radiation at the Cost of Physical Protection. |
| `Hazmat_Feet` | Hazmat Feet Armor | 1 | 0.75 kg | Offers Complete Protection Against Radiation at the Cost of Physical Protection. |
| `Hazmat_Head` | Hazmat Head Armor | 1 | 0.75 kg | Offers Complete Protection Against Radiation at the Cost of Physical Protection. |
| `Hazmat_Legs` | Hazmat Leg Armor | 1 | 0.75 kg | Offers Complete Protection Against Radiation at the Cost of Physical Protection. |
| `Heavy_Obsidian_Arms` | Heavy Obsidian Arm Armor | 1 | 2 kg | An incredibly tough piece of armor that provides a high level of protection against fire and lava. |
| `Heavy_Obsidian_Chest` | Heavy Obsidian Chest Armor | 1 | 2 kg | An incredibly tough piece of armor that provides a high level of protection against fire and lava. |
| `Heavy_Obsidian_Feet` | Heavy Obsidian Feet Armor | 1 | 2 kg | An incredibly tough piece of armor that provides a high level of protection against fire and lava. |
| `Heavy_Obsidian_Head` | Heavy Obsidian Head Armor | 1 | 2 kg | An incredibly tough piece of armor that provides a high level of protection against fire and lava. |
| `Heavy_Obsidian_Legs` | Heavy Obsidian Leg Armor | 1 | 2 kg | An incredibly tough piece of armor that provides a high level of protection against fire and lava. |
| `Hunter_Arms` | Hunter Arms Armor | 1 | 0.38 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Hunter_Chest` | Hunter Chest Armor | 1 | 1 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Hunter_Feet` | Hunter Feet Armor | 1 | 0.38 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Hunter_Head` | Hunter Head Armor | 1 | 0.75 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Hunter_Legs` | Hunter Leg Armor | 1 | 1 kg | Lightweight camouflage, reduces visibility to wildlife, but gives little protection or warmth. |
| `Lava_Hunter_Backpack` | Lava Hunter Heated Backpack | 1 | 0.5 kg | A powered backpack that emits an aura of warmth. Can be recharged at the Charging Station or with a Powerbank. |
| `Leather_Arms` | Leather Arms Armor | 1 | 1 kg | Gauntlets, providing basic protection and insulation. |
| `Basic_Backpack` | Leather Backpack | 1 | 0.5 kg | A tough leather backpack that increases inventory space, carry weight capacity and reduces the weight of ore. |
| `Leather_Chest` | Leather Chest Armor | 1 | 2 kg | A basic cuirass, gives limited insulation and damage protection |
| `Leather_Feet` | Leather Feet Armor | 1 | 1 kg | Roughly made boots, increase temperature and damage resistance. |
| `Leather_Head` | Leather Head Armor | 1 | 1 kg | Headgear, providing some insulation and damage protection. |
| `Leather_Legs` | Leather Leg Armor | 1 | 2 kg | Simple chausses, improving insulation and damage resistance. |
| `Obsidian_Arms` | Obsidian Arm Armor | 1 | 1 kg | A durable piece of armor that provides a fair level of resistance against fire and heat. |
| `Obsidian_Chest` | Obsidian Chest Armor | 1 | 1 kg | A durable piece of armor that provides a fair level of resistance against fire and heat. |
| `Obsidian_Feet` | Obsidian Feet Armor | 1 | 1 kg | A durable piece of armor that provides a fair level of resistance against fire and heat. |
| `Obsidian_Head` | Obsidian Head Armor | 1 | 1 kg | A durable piece of armor that provides a fair level of resistance against fire and heat. |
| `Obsidian_Legs` | Obsidian Leg Armor | 1 | 1 kg | A durable piece of armor that provides a fair level of resistance against fire and heat. |
| `Icebox_Backpack` | Portable Icebox Backpack | 1 | 0.5 kg | A handy backpack to prevent your food from spoiling on long journeys. Will run for 1 hour on a full charge. Can be recharged at a Charging Station or with a Powerbank. |
| `Synthetic_Armor_Arms` | Resurgent Arm Armor | 1 | 2 kg | A synthetic bio-loop system tuned for regenerative performance in hostile environments. |
| `Synthetic_Armor_Chest` | Resurgent Chest Armor | 1 | 2 kg | A synthetic bio-loop system tuned for regenerative performance in hostile environments. |
| `Synthetic_Armor_Feet` | Resurgent Feet Armor | 1 | 2 kg | A synthetic bio-loop system tuned for regenerative performance in hostile environments. |
| `Synthetic_Armor_Head` | Resurgent Head Armor | 1 | 2 kg | A synthetic bio-loop system tuned for regenerative performance in hostile environments. |
| `Synthetic_Armor_Legs` | Resurgent Leg Armor | 1 | 2 kg | A synthetic bio-loop system tuned for regenerative performance in hostile environments. |
| `IceMammoth_Armor_Arms` | Rimetusk Arms Armor | 1 | 0.5 kg | An impressive piece of armor crafted from the spoils of defeating a Rimetusk. |
| `IceMammoth_Armor_Chest` | Rimetusk Chest Armor | 1 | 0.5 kg | An impressive piece of armor crafted from the spoils of defeating a Rimetusk. |
| `IceMammoth_Armor_Feet` | Rimetusk Feet Armor | 1 | 0.5 kg | An impressive piece of armor crafted from the spoils of defeating a Rimetusk. |
| `IceMammoth_Armor_Head` | Rimetusk Head Armor | 1 | 0.5 kg | An impressive piece of armor crafted from the spoils of defeating a Rimetusk. |
| `IceMammoth_Armor_Legs` | Rimetusk Legs Armor | 1 | 0.5 kg | An impressive piece of armor crafted from the spoils of defeating a Rimetusk. |
| `Scale_Arms` | Sandworm Arms Armor | 1 | 0.38 kg | Provides decent all-round protection at the cost of aggravating nearby wildlife |
| `Scale_Chest` | Sandworm Chest Armor | 1 | 1 kg | Provides decent all-round protection at the cost of aggravating nearby wildlife |
| `Scale_Feet` | Sandworm Feet Armor | 1 | 0.38 kg | Provides decent all-round protection at the cost of aggravating nearby wildlife |
| `Scale_Head` | Sandworm Head Armor | 1 | 0.75 kg | Provides decent all-round protection at the cost of aggravating nearby wildlife |
| `Scale_Legs` | Sandworm Leg Armor | 1 | 1 kg | Provides decent all-round protection at the cost of aggravating nearby wildlife |
| `Sandwyrm_Backpack` | Sandwyrm Queen Backpack | 1 | 0.5 kg | Heavy-duty pack crafted from cured hide. Highly resistant to heat, abrasion, and the general wear of desert survival. |
| `Scorpion_Arms_Armor` | Scorpion Arms Armor | 1 | 0.85 kg | Provides excellent protection at the cost of significantly aggravating nearby wildlife. |
| `Scorpion_Chest_Armor` | Scorpion Chest Armor | 1 | 1.25 kg | Provides excellent protection at the cost of significantly aggravating nearby wildlife. |
| `Scorpion_Feet_Armor` | Scorpion Feet Armor | 1 | 0.85 kg | Provides excellent protection at the cost of significantly aggravating nearby wildlife. |
| `Scorpion_Head_Armor` | Scorpion Head Armor | 1 | 1 kg | Provides excellent protection at the cost of significantly aggravating nearby wildlife. |
| `Scorpion_Legs_Armor` | Scorpion Legs Armor | 1 | 1.25 kg | Provides excellent protection at the cost of significantly aggravating nearby wildlife. |
| `Advanced_Cloth_Arms` | Wayfarer Arms Armor | 1 | 1 kg | Light and breathable, designed for long journeys through the harsh sands of Icarus. |
| `Advanced_Cloth_Chest` | Wayfarer Chest Armor | 1 | 2 kg | Light and breathable, designed for long journeys through the harsh sands of Icarus. |
| `Advanced_Cloth_Feet` | Wayfarer Feet Armor | 1 | 1 kg | Light and breathable, designed for long journeys through the harsh sands of Icarus. |
| `Advanced_Cloth_Head` | Wayfarer Head Armor | 1 | 1 kg | Light and breathable, designed for long journeys through the harsh sands of Icarus. |
| `Advanced_Cloth_Legs` | Wayfarer Leg Armor | 1 | 2 kg | Light and breathable, designed for long journeys through the harsh sands of Icarus. |

## Tools & Utility Gear

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `AnimalCarcass_Blueback_Mount_Daisy` | "Daisy" Carcass | 1 | 10 kg | The decaying remains of the Blueback known as Daisy |
| `AnimalCarcass_Cougar_Alpha` | Alpha Cougar Carcass | 1 | 8 kg | The second most dangerous thing in the desert. |
| `AnimalCarcass_Alpha_Desert_Wolf` | Alpha Hyena Carcass | 1 | 12 kg | A savage hunter. |
| `AnimalCarcass_SnowLeopard_Alpha` | Alpha Snow Leopard Carcass | 1 | 12 kg | An exotic, evasive predator of the ice. |
| `Mission_Alternator` | Alternator | 1 | 50 kg | A makeshift alternator made on planet for repairing a mining truck. |
| `AnimalCarcass_DeerDesert` | Antelope Carcass | 1 | 10 kg | Imported from Earth, adjusted and released to the reformed deserts of Icarus. |
| `Antipoison_Item` | Anti-poison | 10 | 0.2 kg | A basic toxicology and anti-venom kit to combat poisoning. |
| `Antiseptic_Paste` | Antibiotics | 10 | 0.2 kg | Heals food poisoning, infected wounds and bacterial infections like cave sickness. |
| `Saddle_Explorer` | Arctic Explorer Saddle | 1 | 1.5 kg | A fashionable saddle for your mount that is designed for Arctic environments. |
| `AnimalCarcass_Arctic_Moa` | Arctic Moa Carcass | 1 | 5 kg | A once-extinct large predatory bird, native to New Zealand, brought back to life on Icarus through the terraforming process. And then killed again, by you. |
| `AnimalCarcass_Arctic_Moa_Mount` | Arctic Moa Carcass | 1 | 5 kg | A once-extinct large predatory bird, native to New Zealand, brought back to life on Icarus through the terraforming process. And then killed again, by you. |
| `AnimalCarcass_RockGolem_Juvie_Arctic` | Arctic Quarrite Carcass | 1 | 10 kg | This thing could have grown into a monster if it was left alive. |
| `Saddle_Basic_Arctic` | Arctic Riding Saddle | 1 | 1.5 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `AnimalCarcass_Scorpion_Arctic` | Arctic Scorpion Carcass | 1 | 8 kg | One of the most dangerous creatures in the arctic |
| `Saddle_Advanced_Arctic` | Arctic Survival Saddle | 1 | 2 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `AnimalCarcass_Desert_Striker` | Arid Striker Carcass | 1 | 8 kg | Fringe Zone apex predator, native to Icarus. |
| `Saddle_Armored` | Armored Saddle | 1 | 1.5 kg | A fashionable saddle for your mount that is remnant of medieval knights. |
| `AnimalCarcass_Scorpion_Armored` | Armored Scorpion Carcass | 1 | 8 kg | One of the most dangerous creatures in the clad in thick projectile resistance carapace. |
| `AnimalCarcass_Lava_Komodo` | Ashen Drake Carcass | 1 | 3.5 kg | A dead Ashen Drake. |
| `Bandage_Basic` | Basic Bandage | 10 | 0.1 kg | Cloth bandages to stem bleeding and heal minor wounds. |
| `Pet_Collar_Basic_Black` | Basic Black Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Basic_Blue` | Basic Blue Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Blue` | Basic Blue Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Brown` | Basic Brown Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Cyan` | Basic Cyan Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Basic_Fishing_Rod` | Basic Fishing Rod | 1 | 1 kg | A basic fishing rod. |
| `Pet_Bandana_Basic_Green` | Basic Green Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Green` | Basic Green Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Pink` | Basic Pink Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Basic_Red` | Basic Red Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_Red` | Basic Red Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Saddle_Standard` | Basic Riding Saddle | 1 | 1.5 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `Pet_Bandana_Basic_White` | Basic White Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Basic_White` | Basic White Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Battery_Lantern` | Battery Powered Lantern | 1 | 0.25 kg | A robust, portable battery-powered lamp. Can be recharged in a Charging Station or with a Powerbank. |
| `AnimalCarcass_Bear` | Bear Carcass | 1 | 10 kg | Highly aggressive and territorial. |
| `AnimalCarcass_Bear_Mount` | Bear Carcass | 1 | 10 kg | Highly aggressive and territorial. |
| `AnimalCarcass_BearCub` | Bear Cub Carcass | 1 | 2.5 kg | A deceased bear cub. |
| `Saddle_BearHide` | Bearhide Saddle | 1 | 1.5 kg | A fashionable saddle for your mount made from the hide of those pesky Bears. |
| `Binoculars` | Binoculars | 1 | 0.25 kg | Simple to fabricate, 8x42 field glasses. |
| `Extractor_Biofuel` | Biofuel Extractor | 1 | 2 kg | A portable mining unit powered by Biofuel, used to extract resources from Exotics deposits. |
| `Biofuel_Lamp` | Biofuel Lamp | 1 | 0.25 kg | A robust, portable biofuel-powered lamp. |
| `SplineTool_Fuel` | Biofuel Pipe Tool | 1 | 0.1 kg | A tool to help create and connect Biofuel networks. |
| `Radar_Biofuel` | Biofuel Radar | 1 | 2 kg | A portable Exotics detection unit powered by Biofuel. Approximate directional arc shown on your map. Attracts animals while active. |
| `AnimalCarcass_Jaguar_Black` | Black Jaguar Carcass | 1 | 15 kg | A sleekly effective killer. |
| `AnimalCarcass_Alpha_Snow_Wolf` | Black Wolf Carcass | 1 | 12 kg | A savage hunter. |
| `AnimalCarcass_Alpha_Wolf` | Black Wolf Carcass | 1 | 12 kg | A savage hunter. |
| `Black_Wolf_Module` | Black Wolf Forest Module | 1 | 0.1 kg | Provides advantages in Forest Environments. |
| `Black_Wolf_Knife` | Black Wolf Knife | 1 | 0.5 kg | A knife made from the teeth of an intimidating predator. |
| `Black_Wolf_Shield` | Black Wolf Shield | 1 | 1 kg | An impressive shield crafted from the spoils of defeating a Black Wolf |
| `Blood_Thinner` | Blood Thinner | 10 | 0.2 kg | A folk remedy for concussions and contusions. |
| `AnimalCarcass_BlueBack` | Blueback Carcass | 1 | 10 kg | What the Blueback lacks in speed, it makes up for in bulk. |
| `AnimalCarcass_Blueback_Mount` | Blueback Carcass | 1 | 10 kg | What the Blueback lacks in speed, it makes up for in bulk. |
| `Bone_Knife` | Bone Knife | 1 | 0.5 kg | Stronger, lighter and sharper than its stone cousin. |
| `Shield_Bone` | Bone Shield | 1 | 1.5 kg | This gruesome shield is a formidable barrier that will strike fear into the hearts of your enemies. |
| `Bone_Sickle` | Bone Sickle | 1 | 0.5 kg | Repurposed remains for easy reaping. |
| `Saddle_Standard_Bag` | Bovine Pack Harness | 1 | 1.5 kg | Place this harness inside a tamed Buffalo or Tusker's inventory to increase it's carrying capacity. This harness cannot be used as a seat by players. |
| `AnimalCarcass_Buffalo` | Buffalo Carcass | 1 | 10 kg | No longer roaming. |
| `AnimalCarcass_Buffalo_Mount` | Buffalo Carcass | 1 | 10 kg | No longer roaming. |
| `AnimalCarcass_Bull` | Bull Carcass | 1 | 10 kg | No longer roaming. |
| `Butcher_Knife` | Butcher's Cleaver | 1 | 0.5 kg | A knife designed to kill animal companions and mounts quickly. |
| `AnimalCarcass_Calf` | Calf Carcass | 1 | 7.5 kg | Killed for Beef? or Accidental? |
| `Canteen` | Canteen | 1 | 0.5 kg | A small, lightly-insulated water bottle. |
| `Shield_Carbon` | Carbon Fiber Round Shield | 1 | 1.5 kg | A lightweight yet durable shield made from advanced carbon, providing excellent protection without weighing you down. |
| `Carbon_Fishing_Rod` | Carbon Fishing Rod | 1 | 1.25 kg | High-tensile angling rod reinforced with a lightweight carbon-composite weave. |
| `AnimalCarcass_Tame_Cat_A` | Cat Carcass | 1 | 5 kg | A furry friend lies at your feet now dead. |
| `AnimalCarcass_Tame_Cat_B` | Cat Carcass | 1 | 5 kg | A furry friend lies at your feet now dead. |
| `AnimalCarcass_Tame_Cat_C` | Cat Carcass | 1 | 5 kg | A furry friend lies at your feet now dead. |
| `Caveworm_Knife` | Caveworm Knife | 1 | 0.5 kg | A rare, highly durable blade. |
| `Chainsaw` | Chainsaw | 1 | 5 kg | A rugged chainsaw designed for sustained use in extreme temperatures and rough terrain. |
| `AnimalCarcass_Chamois_Var` | Chala Carcass | 1 | 8 kg | Similar to a Chamois. This animal shows signs of subtle mutation. |
| `AnimalCarcass_Chamois_M` | Chamois Carcass | 1 | 8 kg | A tough, fleet-footed variant of Earth's goat-antelope. |
| `AnimalCarcass_Chick` | Chick Carcass | 1 | 5 kg | A feathered friend lies at your feet, now dead. |
| `AnimalCarcass_Chicken` | Chicken Carcass | 1 | 5 kg | A feathered friend lies at your feet, now dead. |
| `AnimalCarcass_Giant_Roach` | Clicker Carcass | 1 | 8 kg | The clicker's rigid limbs and fractured shell lie scattered where it fell. |
| `Cold_Steel_Axe` | Cold Steel Axe | 1 | 0.5 kg | A sturdy Axe crafted using Cold Steel, unique to Icarus. Wood collected with this Axe will burn for longer. |
| `Cold_Steel_Knife` | Cold Steel Knife | 1 | 0.5 kg | A sturdy Knife crafted using Cold Steel, unique to Icarus. Meat harvested with this knife will take more time to spoil. |
| `Cold_Steel_Pickaxe` | Cold Steel Pickaxe | 1 | 0.5 kg | A sturdy Pickaxe crafted using Cold Steel, unique to Icarus. Gives a chance to collect Frozen Ore on impact. |
| `Cold_Steel_Sickle` | Cold Steel Sickle | 1 | 0.5 kg | A sturdy Sickle crafted using Cold Steel, unique to Icarus. Plants harvested with this sickle will take more time to spoil. |
| `Cold_Steel_Sledgehammer` | Cold Steel Sledgehammer | 1 | 0.5 kg | A sturdy Hammer crafted using Cold Steel, unique to Icarus. Gives a chance to collect Frozen Ore on impact. |
| `AnimalCarcass_MammothDesert` | Columbian Mammoth Carcass | 1 | 10 kg | A behemoth from prehistory. |
| `Combat_Knife` | Combat Knife | 1 | 0.5 kg | A hardened sheepsfoot blade for the swiftest killing and skinning. |
| `Shield_Composites` | Composite Tactical Shield | 1 | 1.5 kg | A versatile shield made from a blend of high-tech materials, providing adaptable protection against a variety of threats. |
| `AnimalCarcass_Bear_Contaminated` | Contaminated Bear Carcass | 1 | 10 kg | Poor creature seems to be contaminated by some toxin. |
| `Bandage_Cooling` | Cooling Bandage | 10 | 0.1 kg | A bandage with a soothing balm to quickly lower temperatures. Treats heatstroke and heat exhaustion. |
| `AnimalCarcass_Lion_F` | Cougar Carcass | 1 | 8 kg | The second most dangerous thing in the desert. |
| `AnimalCarcass_Cow` | Cow Carcass | 1 | 10 kg | Killed for Beef? or Accidental? |
| `AnimalCarcass_Crocodile` | Crocodile Carcass | 1 | 5 kg | Mighty jaws, little legs. |
| `Saddle_CrocSkin` | Crocodile Skin Saddle | 1 | 1.5 kg | A fashionable saddle for your mount made from fine Crocodile skin. |
| `SplineTool_Crude_Oil` | Crude Oil Piping Tool | 1 | 0.1 kg | A tool to help create and connect Crude Oil networks. |
| `Thumper_Deep` | Deep Cycler | 1 | 80 kg | Reconfigures deep ore deposits in the surrounding area into different mineable resources. Deploy and Activate to Trigger. |
| `AnimalCarcass_Deer` | Deer Carcass | 1 | 10 kg | A genetically modified member of the cervid family. |
| `Saddle_DeluxeLeather` | Deluxe Leather Saddle | 1 | 1.5 kg | A fashionable saddle for your mount made from supple leather. |
| `Saddle_Basic_Desert` | Desert Riding Saddle | 1 | 1.5 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `Saddle_Desert` | Desert Tracker Saddle | 1 | 1.5 kg | A fashionable saddle for your mount for the harsh Desert conditions. |
| `Mission_DNA_Pellet` | DNA Pellet Solution | 1 | 0.01 kg | The Result of Separating Precipitated DNA in a Centrifuge. |
| `Mission_DNA_Supernatant` | DNA Supernatant Solution | 1 | 0.01 kg | Result of Separating components of a Lysate solution. |
| `AnimalCarcass_BatDog` | Drac Carcass | 1 | 8 kg | A hideous mutant now at peace. |
| `AnimalCarcass_Chew` | Draven Carcass | 1 | 10 kg | The draven's form is broken on the ground, legs folded in unnatural stillness |
| `AnimalCarcass_Chew_Mount` | Draven Carcass | 1 | 10 kg | The draven's form is broken on the ground, legs folded in unnatural stillness |
| `AnimalCarcass_PredatorBird` | Dreadwing Carcass | 1 | 1.25 kg | An endemic ambush predator torn from the skies. |
| `AnimalCarcass_MiniHippo` | Dribbo Carcass | 1 | 6 kg | A gentle territorial omnivore that you have slain. |
| `AnimalCarcass_Tundra_Deer` | Drosik Carcass | 1 | 10 kg | In death, this Drosik lays motionless. |
| `AnimalCarcass_Raptor_Desert` | Dune Raptor Carcass | 1 | 8 kg | Sand-stained scales and lean muscle show a predator adapted to arid terrain. |
| `AnimalCarcass_Raptor_Desert_Mount` | Dune Raptor Carcass | 1 | 5 kg | A tamed fierce creature now lies dead. |
| `Extractor_Electric` | Electric Extractor | 1 | 2 kg | A portable mining unit powered by Electricity, used to extract resources from Exotics deposits. |
| `Radar_Electric` | Electric Radar | 1 | 2 kg | A portable Exotics detection unit powered by Electricity. Approximate directional arc shown on your map. Attracts animals while active. |
| `SplineTool_Electricity` | Electricity Tool | 1 | 0.1 kg | A tool to help create and connect Electricity networks. |
| `AnimalCarcass_Elephant` | Elephant Carcass | 1 | 10 kg | Near extinct on Earth, enduring on Icarus. |
| `Elephant_Tusk` | Elephant Tusk | 1 | 7.5 kg | While not the biggest tusk one could find on Icarus, it's still a valuable source of bone. |
| `Metal_Exotic_Infused_Pickaxe` | Exotic Infused Pickaxe | 1 | 1 kg | Unstable with high yield |
| `Condensed_Exotic` | Exotic Shard | 1 | 40 kg | Exotic matter, an impossibility in your hands. Requires Lasers to be Cut into smaller useable pieces. |
| `FireExtinguisher` | Fire Extinguisher | 1 | 1 kg | A canister of compressed flame-extinguishing liquid. Refill using water devices. |
| `AnimalCarcass_Needler_Fire` | Fire Needler Carcass | 1 | 5 kg | Genetically divergent reptile. |
| `Flashlight` | Flashlight | 1 | 0.25 kg | An LED flashlight for illuminating dark corners. Can be recharged in a Charging Station or with a Powerbank. |
| `AnimalCarcass_Yeti` | Frostfoot Carcass | 1 | 4 kg | Pale hide and insulated limbs show how it survived the cold - until now. |
| `AnimalCarcass_Ape_Juvenile` | Garganutan Carcass | 1 | 5 kg | The Carcass of what looks like a Giant Ape. |
| `Ape_Module` | Garganutan Damage Module | 1 | 0.5 kg | Provides Bonuses to Melee Combat. |
| `AnimalCarcass_Ape` | Garganutan Prime Carcass | 1 | 5 kg | The Apex of the Garganutan Line |
| `Mission_DNA_TissueSample` | Garganutan Tissue Sample | 1 | 0.01 kg | A Tissue Sample Expertly removed with a Scalpel. |
| `AnimalCarcass_GeothermalSpider` | Geothermal Spider Carcass | 1 | 8 kg | The remains of a furry legged menace. |
| `AnimalCarcass_Tame_Dog_B` | German Shepherd Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `Scorpion_Module` | Giant Scorpion Thorn Module | 1 | 0.1 kg | A proportion of melee damage will be returned when hit. |
| `Milk_Bottle_Glass` | Glass Milk Bottle | 1 | 0.5 kg | A glass bottle made for storing milk. Milk will not spoil. |
| `Thermos_WildTea` | Gorse Tea | 1 | 1 kg | A slightly bitter, warming beverage that reduces thirst. |
| `AnimalCarcass_Tundra_Monkey` | Gribbler Carcass | 1 | 15 kg | An annoying little creature now lies dead. |
| `Slug_Axe` | Hammerhead Axe | 1 | 0.5 kg | An Axe crafted from the spoils of victory against a Hammerhead. |
| `AnimalCarcass_Hammerhead_Slug_Small` | Hammerhead Carcass | 1 | 20 kg | The slimy remains of a giant Hammerhead Slug |
| `Slug_Module` | Hammerhead Swamp Module | 1 | 0.5 kg | Provides advantages in Swamp Environments. |
| `Saddle_Cart_Harvest` | Harvesting Cart | 1 | 80 kg | A cart when pulled by a Buffalo, Tusker, or Bull, will attempt to harvest fully grown nearby plants. |
| `Bandage_Heat` | Heat Bandage | 10 | 0.1 kg | Cloth bandages impregnated with a warming salve, for treating frosty and frostbite. |
| `Mission_DNA_Heated_Lysate` | Heated Lysate Solution | 1 | 0.01 kg | Heated to facilitate the process of protein denaturation. |
| `Homestead_Pitchfork` | Homestead Pitchfork | 1 | 2.5 kg | A farming tool which combines the functionality of a sickle with the stabbing of a spear. |
| `Mission_DNA_HomogenizedSample` | Homogenized Sample | 1 | 0.01 kg | Ground up sample of Garganutan tissue. |
| `Honey_Tea` | Honey Tea | 1 | 1 kg | A mild honey tea with small health benefits. |
| `AnimalCarcass_HoppingCreature` | Hopper Carcass | 1 | 10 kg | This hopper's powerful legs are slack now, robbed of their explosive strength. |
| `AnimalCarcass_Mount_Horse_Standard` | Horse Carcass | 1 | 5 kg | A good horse lies at your feet now dead. |
| `Thermos_Cocoa` | Hot Cocoa | 1 | 1 kg | A savory chocolate drink that slows hunger, and warms. |
| `Thermos_Coffee` | Hot Coffee | 1 | 1 kg | Do more. |
| `Thermos_GreenTea` | Hot Tea | 1 | 1 kg | A nourishing, warming drink that soothes the spirit. |
| `AnimalCarcass_Desert_Wolf` | Hyena Carcass | 1 | 8 kg | A savage pack hunter. |
| `Thermos_IceWater` | Ice Water | 1 | 1 kg | Like a Canteen, but with better thermal protection |
| `AnimalCarcass_Lava_Slug` | Ignari Carcass | 1 | 20 kg | A once-great creature, now lays dead at your feet. |
| `DEV_Inspection_Tool` | Inspection Tool | 1 | 0.01 kg | Left click to get information about the looked-at object. Right click to keep info about object on-screen. |
| `Metal_Axe` | Iron Axe | 1 | 0.5 kg | An iron axe, for swifter felling and hewing. |
| `Iron_Bucket` | Iron Bucket | 1 | 1.5 kg | A bucket that can be filled with water. |
| `Iron_Hammer` | Iron Hammer | 1 | 1.5 kg | Maintain structures against the wrath of Icarus. |
| `Metal_Knife` | Iron Knife | 1 | 0.5 kg | A short, clip-point blade for better defense and swifter skinning. |
| `Metal_Pickaxe` | Iron Pickaxe | 1 | 0.5 kg | A strong iron pickaxe, for more rapid, reliable mining of basic stone. |
| `Iron_Shears` | Iron Shears | 1 | 1 kg | Used to Shear Sheep and Collect its Wool |
| `Shovel` | Iron Shovel | 1 | 0.5 kg | Can be used to collect dirt and sand when digging, or shovel snow off your roof. |
| `Sickle` | Iron Sickle | 1 | 0.5 kg | An ancient, but efficient tool for harvesting from nature. |
| `Metal_Sledgehammer` | Iron Sledgehammer | 1 | 5 kg | Very heavy weapon that can be used to break rocks like Scoria and Obsidian. |
| `Jackhammer` | Jackhammer | 1 | 5 kg | A high-impact mining device built to transfer raw force directly into the earth. |
| `AnimalCarcass_Jaguar` | Jaguar Carcass | 1 | 12 kg | The second most dangerous thing in the forest |
| `AnimalCarcass_Arctic_Moa_Juvenile` | Juvenile Arctic Moa Carcass | 1 | 3.5 kg | A juvenile Arctic Moa which never quite made it to full adulthood. |
| `AnimalCarcass_Boar_Juvenile` | Juvenile Boar Carcass | 1 | 3.5 kg | A juvenile Boar which never quite made it to adulthood. |
| `AnimalCarcass_Buffalo_Juvenile` | Juvenile Buffalo Carcass | 1 | 4.5 kg | A juvenile Buffalo which never quite made it to full adulthood. |
| `AnimalCarcass_Chew_Juvenile` | Juvenile Draven Carcass | 1 | 10 kg | Underdeveloped features and fragile bone reveal how young this draven was. |
| `AnimalCarcass_Tundra_Monkey_Juvenile` | Juvenile Gribbler Carcass | 1 | 3.5 kg | A juvenile Gribbler which never quite made it to adulthood. |
| `AnimalCarcass_Moa_Juvenile` | Juvenile Moa Carcass | 1 | 3.5 kg | A juvenile Moa which never quite made it to full adulthood. |
| `AnimalCarcass_Stomper_Juvenile` | Juvenile Moa Carcass | 1 | 3.5 kg | A juvenile Moa which never quite made it to full adulthood. |
| `AnimalCarcass_Raptor_Desert_Juvenile` | Juvenile Raptor Carcass | 1 | 3.5 kg | Smaller and less developed, but still deadly enough to leave scars. |
| `AnimalCarcass_Raptor_Juvenile` | Juvenile Raptor Carcass | 1 | 3.5 kg | Smaller and less developed, but still deadly enough to leave scars. |
| `AnimalCarcass_Wooly_Zebra_Juvenile` | Juvenile Shaggy Zebra Carcass | 1 | 10 kg | A gregarious, migratory grazer and icon of the savannah. |
| `AnimalCarcass_Orka_Juvenile` | Juvenile Skulk Carcass | 1 | 4.5 kg | A juvenile Skulk which never quite made it to full adulthood. |
| `AnimalCarcass_Slinker_Juvenile` | Juvenile Slinker Carcass | 1 | 3.5 kg | Smaller and less distorted, though no less unsettling to look at. |
| `AnimalCarcass_Snow_Wolf_Juvenile` | Juvenile Snow Wolf Carcass | 1 | 3.5 kg | A juvenile Snow Wolf which never quite made it to adulthood. |
| `AnimalCarcass_JuvieHorse` | Juvenile Terrenus Carcass | 1 | 5 kg | A juvenile Terrenus which never quite made it to full adulthood. |
| `AnimalCarcass_Tusker_Juvenile` | Juvenile Tusker Carcass | 1 | 4.5 kg | A juvenile Tusker which never quite made it to full adulthood. |
| `AnimalCarcass_SwampBird_Juvenile` | Juvenile Ubis Carcass | 1 | 3.5 kg | The lifeless body of a flightless bird, yours to harvest. |
| `AnimalCarcass_Conifer_Wolf_Juvenile` | Juvenile Wolf Carcass | 1 | 3.5 kg | A juvenile Wolf which never quite made it to adulthood. |
| `AnimalCarcass_WoollyMammoth_Juvenile` | Juvenile Woolly Mammoth | 1 | 7 kg | A juvenile Woolly Mammoth which never quite made it to full adulthood. |
| `AnimalCarcass_Kea` | Kea Carcass | 1 | 1.25 kg | A now flightless bird. |
| `AnimalCarcass_Kiwi` | Kiwi Carcass | 1 | 0.2 kg | A Fallen Feathered Friend. |
| `AnimalCarcass_Komodo` | Komodo Carcass | 1 | 3.5 kg | A dead Komodo dragon. |
| `AnimalCarcass_Bounder_Desert` | Korrin Carcass | 1 | 10 kg | A Korrin once bounding along, now lies still. |
| `AnimalCarcass_Tame_Dog_A` | Labrador Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `AnimalCarcass_Tame_Dog_D` | Laika Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `Dog_Accessory_D` | Laika's Jumpsuit | 1 | 0.5 kg | An old harness fashioned into a jumpsuit for a very special dog. (A Laika dog accessory only) |
| `AnimalCarcass_Lamb` | Lamb Carcass | 1 | 5 kg | A woolly friend lies at your feet, now dead. |
| `Lantern` | Lantern | 1 | 0.5 kg | A portable, animal-fat-powered light, can be refilled on crafting bench. |
| `AnimalCarcass_DeerDesertLarge` | Large Antelope Carcass | 1 | 13 kg | A large, genetically modified ruminant. |
| `AnimalCarcass_DeerLarge` | Large Deer Carcass | 1 | 13 kg | A genetically modified member of the cervid family. |
| `FactionMission_TechRecombined` | Larkwell Martinez Device | 1 | 1 kg | Gravitation Shield Prototype |
| `AnimalCarcass_LavaBomber` | Lava Bomber Carcass | 1 | 5 kg | — |
| `AnimalCarcass_Broodling` | Lava Broodling Carcass | 1 | 10 kg | The spawn of a much larger creature. |
| `AnimalCarcass_Broodling_WorldSpawn` | Lava Broodling Carcass | 1 | 10 kg | The spawn of a much larger creature. |
| `Lava_Hunter_Sickle` | Lava Hunter Sickle | 1 | 0.5 kg | A Sickle crafted from the spoils of victory against a Lava Hunter. |
| `Lava_Hunter_Module` | Lava Hunter Volcanic Module | 1 | 0.5 kg | Provides advantages in Volcanic Environments. |
| `AnimalCarcass_Roat_Lava` | Lava Roat Carcass | 1 | 1 kg | A dead specimen of local wildlife. |
| `Lithium_Axe` | Lithium Axe | 1 | 1 kg | An axe expertly crafted with Lithium. |
| `Lithium_Knife` | Lithium Knife | 1 | 1 kg | A knife expertly crafted with Lithium. |
| `Lithium_Pickaxe` | Lithium Pickaxe | 1 | 1 kg | A pickaxe expertly crafted with Lithium. |
| `Lithium_Shield` | Lithium Shield | 1 | 2 kg | A shield expertly crafted with Lithium. |
| `Lithium_Sickle` | Lithium Sickle | 1 | 1 kg | A sickle expertly crafted with Lithium. |
| `Lithium_Sledgehammer` | Lithium Sledgehammer | 1 | 1 kg | A sledgehammer expertly crafted with Lithium. |
| `AnimalCarcass_Tame_Lizard_A` | Lizard Carcass | 1 | 5 kg | A scaled friend lies dead at your feet. |
| `AnimalCarcass_Tame_Bunny_A` | Long-Haired Bunny Carcass | 1 | 5 kg | A furry friend lies dead at your feet. |
| `Mission_DNA_Lysate` | Lysate Solution | 1 | 0.01 kg | The Result of Combining the Mixed Buffer Solution Correctly. |
| `Machete` | Machete | 1 | 0.5 kg | A heavy duty blade, highly durable but less suitable for skinning. |
| `Mammoth_Tusk` | Mammoth Tusk | 1 | 15 kg | A fortune in ivory from a titan reborn; a small step towards revealing Icarus's secrets. |
| `Iron_Wood_Axe` | Miasmic Axe | 1 | 0.5 kg | A toxin-coated Axe that allows you to delicately extract Infected Wood when chopping trees. |
| `Iron_Wood_Knife` | Miasmic Knife | 1 | 0.5 kg | A toxin-coated Knife that allows you to delicately extract Acidic Glands from animals when skinning. |
| `Iron_Wood_Pickaxe` | Miasmic Pickaxe | 1 | 0.5 kg | A toxin-coated Pickaxe that allows you to delicately extract Noxious Crust when mining. |
| `Iron_Wood_Sickle` | Miasmic Sickle | 1 | 0.5 kg | A toxin-coated Sickle, carefully crafted using Miasma harvested from Icarus wildlife. Gives a chance to receive larger harvests. |
| `Iron_Wood_Sledgehammer` | Miasmic Sledgehammer | 1 | 0.5 kg | A toxin-coated Hammer that allows you to delicately extract Noxious Crust when mining. |
| `Milk_Bucket` | Milk Pail | 1 | 0.5 kg | A steel pail made for storing milk. Milk will spoil and the Pail will empty when this occurs. |
| `Mining_Laser` | Mining Laser | 1 | 2.5 kg | A high-energy cutting beam engineered to vaporize rock and expose valuable ore with precision. |
| `Mission_DNA_MixedBufferSolution` | Mixed Buffer Solution | 1 | 0.01 kg | The result of mixing a sample with Tris-EDTA Buffer. |
| `AnimalCarcass_Moa` | Moa Carcass | 1 | 5 kg | A once-extinct large predatory bird, native to New Zealand, brought back to life on Icarus through the terraforming process. And then killed again, by you. |
| `AnimalCarcass_Moa_Mount` | Moa Carcass | 1 | 5 kg | A once-extinct large predatory bird, native to New Zealand, brought back to life on Icarus through the terraforming process. And then killed again, by you. |
| `Nailgun` | Nailgun | 1 | 2 kg | Fires Nails to Repair Buildings from a Distance |
| `Mission_Drone_Navigation` | Navigation Core Module | 1 | 50 kg | A navigation computer core, custom made for a heavy duty drone. |
| `AnimalCarcass_Needler` | Needler Carcass | 1 | 5 kg | Genetically divergent reptile. |
| `Obsidian_Axe` | Obsidian Axe | 1 | 0.5 kg | A lightweight Axe created with a sharpened head of Obsidian. Gives a chance to collect coal from trees. |
| `Obsidian_Knife` | Obsidian Knife | 1 | 0.5 kg | A lightweight knife created with a sharpened blade of Obsidian. Gives a chance for food to be instantly cooked when skinning. |
| `Obsidian_Pickaxe` | Obsidian Pickaxe | 1 | 0.5 kg | A lightweight Pickaxe created with a sharpened point of Obsidian. Gives a chance to instantly smelt ore when mining. |
| `Obsidian_Sickle` | Obsidian Sickle | 1 | 0.5 kg | A lightweight sickle created with a sharpened blade of Obsidian. Gives a chance to cook veges when harvesting but may also produce spoiled plants. |
| `Obsidian_Sledgehammer` | Obsidian Sledgehammer | 1 | 0.5 kg | A lightweight hammer created with a blunted block of Obsidian. Gives a chance to instantly smelt ore when mining. |
| `Oil_Barrel` | Oil Barrel | 1 | 5 kg | A reinforced steel container designed for storing and transporting oil. |
| `Mission_Analyzer_Egg` | Organic Matter Analyzer | 1 | 2 kg | Scans and locates nearby organic matter of the same type. |
| `Oxygen_Bladder` | Oxygen Bladder | 1 | 0.25 kg | A simple airtight vessel for storing extra oxygen. |
| `Oxygen_Tank` | Oxygen Tank | 1 | 0.5 kg | A small tank for storing and consuming oxygen. |
| `AnimalCarcass_Pack_Wolf` | Pack Wolf Carcass | 1 | 8 kg | A once-savage hunter. |
| `Pet_Bandana_Pattern1_Blue` | Paisley Blue Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern1_Green` | Paisley Green Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern1_Red` | Paisley Red Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern1_White` | Paisley White Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `AnimalCarcass_Pig` | Pig Carcass | 1 | 6 kg | Was once a little pig, raised for the slaughter. |
| `AnimalCarcass_Piglet` | Piglet Carcass | 1 | 5 kg | The remains of an animals, whose life was cut too short. |
| `AnimalCarcass_Deer_Variant` | Plains Equix Carcass | 1 | 10 kg | Muscular corpse of a deer-like creature. |
| `Platinum_Axe` | Platinum Axe | 1 | 1 kg | An axceedingly reliable, accurate hewing tool. |
| `Platinum_Hammer` | Platinum Hammer | 1 | 2 kg | Light, durable, accurate, but still a hammer. |
| `Platinum_Knife` | Platinum Knife | 1 | 0.5 kg | A precision blade, stronger than steel. |
| `Platinum_Pickaxe` | Platinum Pickaxe | 1 | 1 kg | Strong, high-yield and extremely accurate. |
| `Shield_Platinum` | Platinum Shield | 1 | 2 kg | A premium-grade shield made of the finest materials, providing superior protection against the dangers of Icarus. |
| `Platinium_Shovel` | Platinum Shovel | 1 | 0.5 kg | Can be used to dig dirt mounds on dirt or grass, or shovel snow off your roof. Provides slight storm resistance to your crops. |
| `Platinum_Sickle` | Platinum Sickle | 1 | 1 kg | An extremely precise, high yield harvesting tool. |
| `AnimalCarcass_PolarBear` | Polar Bear Carcass | 1 | 10 kg | Emperor of the ice, highly aggressive. |
| `AnimalCarcass_PolarBearCub` | Polar Bear Cub Carcass | 1 | 10 kg | Highly aggressive, protected by the emperor of the arctic. |
| `Portable_Tank_Biofuel` | Portable Biofuel Tank | 1 | 5 kg | Useful for hauling biofuel long distances. |
| `Portable_Tank_Water` | Portable Water Tank | 1 | 5 kg | Useful for hauling water long distances. Can be connected to water networks. |
| `Bandage_Poultice` | Poultice Bandage | 10 | 0.1 kg | A cloth bandage that stems bleeding, heals minor wounds, and prevents future wounds. |
| `Mission_DNA_Precipitated` | Precipitated DNA Solution | 1 | 0.01 kg | Result of combining Ethanol with the Supernatant Solution. |
| `AnimalCarcass_Pronghorn` | Pronghorn Carcass | 1 | 9 kg | A herd animal, able to endure the extremes of Icarus's environment. |
| `Saddle_SpeederBike` | Prototype Hoverframe | 1 | — | — |
| `Speeder_Kit` | Prototype Hoverframe | 1 | 50 kg | A mechanical vehicle which can be deployed to ride. Powered by Refined Oil. |
| `Thumper` | Prototype Thumper | 1 | 90 kg | Deploy and activate to unearth mineable ore. Replenishes mineable ore in the surrounding area. |
| `AnimalCarcass_Tame_Dog_C` | Pug Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `AnimalCarcass_Tame_Dog_C2` | Pug Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `AnimalCarcass_Tame_Dog_E` | Pug Carcass | 1 | 5 kg | A good dog lies at your feet now dead. |
| `AnimalCarcass_Rabbit_Variant` | Pygmy Lop Carcass | 1 | 1 kg | As on Earth, a survivor, but not today. |
| `AnimalCarcass_RockGolem_Juvie` | Quarrite Carcass | 1 | 10 kg | This thing could have grown into a monster if it was left alive. |
| `Rock_Golem_Module` | Quarrite Mining Module | 1 | 0.5 kg | Provides Bonuses to Mining. |
| `Rock_Golem_Sledgehammer` | Quarrite Sledgehammer | 1 | 0.5 kg | A Sledgehammer crafted from the spoils of victory against a Quarrite. |
| `AnimalCarcass_Rabbit` | Rabbit Carcass | 1 | 1 kg | As on Earth, a survivor, but not today. |
| `Saddle_Racing` | Racing Saddle | 1 | 1.5 kg | A slim sleek saddle that allows the mount to move uninhibited. |
| `Faction_Mission_Radar` | Radar | 1 | 2 kg | A portable topographical radar unit. |
| `Kit_Radar` | Radar | 1 | 2 kg | A portable topographical radar unit. |
| `Mission_Radiator` | Radiator | 1 | 50 kg | A makeshift radiator made on planet for repairing a mining truck. |
| `AnimalCarcass_Ram` | Ram Carcass | 1 | 5 kg | A woolly friend lies at your feet, now dead. |
| `AnimalCarcass_Raptor` | Raptor Carcass | 1 | 8 kg | Razor talons and lean muscle tell the story of a relentless hunter. |
| `AnimalCarcass_Raptor_Mount` | Raptor Carcass | 1 | 5 kg | A tamed fierce creature now lies dead. |
| `AnimalCarcass_Flying_Tank` | Ravager Carcass | 1 | 8 kg | Scarred flesh and an oversized shell mark a creature shaped by constant aggression. |
| `AnimalCarcass_Reaver` | Reaver Carcass | 1 | 8 kg | The reaver's predatory form is twisted and torn, its threat finally ended. |
| `AnimalCarcass_Tame_Fox_A` | Red Fox Carcass | 1 | 5 kg | A furry friend lies dead at your feet. |
| `AnimalCarcass_BlueBack_Lava` | Redback Carcass | 1 | 10 kg | The corpse of a sometimes gentle giant. |
| `AnimalCarcass_Blueback_Lava_Mount` | Redback Carcass | 1 | 10 kg | The corpse of a sometimes gentle giant. |
| `Refined_Wood_Fishing_Rod` | Refined Wood Fishing Rod | 1 | 1 kg | A lightweight and reliable fishing rod. |
| `Mission_Seismic_Probe` | Resonance Surveyor | 1 | 2 kg | After a brief scan this will point towards the source of unnatural vibrations. |
| `AnimalCarcass_Irradiated_Abomination` | Revenant Carcass | 1 | 8 kg | The mangled remains of what appears to have once been a prospector... |
| `IceMammoth_Module` | Rimetusk Arctic Module | 1 | 0.5 kg | Provides advantages in Arctic Environments. |
| `AnimalCarcass_Ice_Mammoth` | Rimetusk Carcass | 1 | 10 kg | A behemoth from prehistory. |
| `AnimalCarcass_Mammoth_Icy` | Rimetusk Carcass | 1 | 10 kg | A behemoth from prehistory. |
| `IceMammoth_Shield` | Rimetusk Shield | 1 | 1.5 kg | An impressive shield crafted from the spoils of defeating a Rimetusk. |
| `AnimalCarcass_Rooster` | Rooster Carcass | 1 | 5 kg | A feathered friend lies at your feet, now dead. |
| `Mission_DNA_Ruined` | Ruined DNA Sample | 100 | 0.01 kg | Result of a Failed DNA Extraction |
| `AnimalCarcass_Flightless_Tank` | Sandhorn Carcass | 1 | 8 kg | The sandhorn's plated head and curved horn are half-buried in dust. |
| `Flightless_Tank_Horn` | Sandhorn Horn | 1 | 7.5 kg | A large tusk of the Sandhorn, can be broken down into a large amount of organic resin. |
| `Sandworm_Module` | Sandworm Desert Module | 1 | 0.1 kg | Provides advantages in Desert Environments. |
| `Sandworm_Knife` | Sandworm Knife | 1 | 0.5 kg | A rare, highly durable blade. |
| `Saddle_Sandworm` | Sandworm Scale Saddle | 1 | 1.5 kg | A fashionable saddle for your mount made from luxurious Sandworm skin. |
| `AnimalCarcass_Sandwyrm_Queen` | Sandwyrm Queen Carcass | 1 | 8 kg | The remains of a fearsome beast, now dead at your feet. |
| `Sandwyrm_Lantern` | Sandwyrm Queen Lantern | 1 | 0.25 kg | Uses bioluminescent bile for low-heat lighting. A reliable fallback for when your battery inevitably fails in the dunes. |
| `Mission_DNA_Scalpel` | Scalpel | 1 | 0.01 kg | A very sharp implement for cutting through flesh. |
| `AnimalCarcass_Scorpion` | Scorpion Carcass | 1 | 8 kg | One of the most dangerous creatures in the desert |
| `Scorpion_FishingRod` | Scorpion Fishing Rod | 1 | 1.25 kg | An impressive fishing rod crafted from the spoils of defeating a Giant Scorpion. |
| `AnimalCarcass_SandScuttle` | Scuttler Carcass | 1 | 1 kg | This creature will scuttle no more. |
| `Saddle_Cart_Plough` | Seeding Cart | 1 | 80 kg | A cart which when stocked with seeds, dirt, and pulled by a Buffalo, Tusker, or Bull, will create mounds with planted seeds. |
| `AnimalCarcass_Wooly_Zebra` | Shaggy Zebra Carcass | 1 | 10 kg | A gregarious, migratory grazer and icon of the savannah. |
| `AnimalCarcass_Wooly_Zebra_Mount` | Shaggy Zebra Carcass | 1 | 10 kg | A gregarious, migratory grazer and icon of the savannah. |
| `AnimalCarcass_Sheep` | Sheep Carcass | 1 | 5 kg | A woolly friend lies at your feet, now dead. |
| `AnimalCarcass_Orka_Arctic` | Skulk Carcass | 1 | 10 kg | The carcass of a creature with far too many teeth. |
| `AnimalCarcass_Orka_Mount` | Skulk Carcass | 1 | 10 kg | The carcass of a creature with far too many teeth. |
| `AnimalCarcass_Mange_Wolf` | Skulmutt Carcass | 1 | 8 kg | The corpse of a ferocious animal. |
| `AnimalCarcass_Mange_Wolf_Alpha` | Skulmutt Prime Carcass | 1 | 16 kg | A fallen creature that is as terrifying as it is large. |
| `AnimalCarcass_Slinker` | Slinker Carcass | 1 | 8 kg | This slinker's twisted frame lies motionless, its unnatural agility finally spent. |
| `AnimalCarcass_Slinker_Mount` | Slinker Carcass | 1 | 5 kg | A tamed fierce creature now lies dead. |
| `AnimalCarcass_BabyDeer` | Small Deer Carcass | 1 | 3 kg | Far from Earth, further from help. |
| `AnimalCarcass_SnowLeopard` | Snow Leopard Carcass | 1 | 12 kg | An exotic, evasive predator of the ice. |
| `AnimalCarcass_Rabbit_Variant_Snow` | Snow Pygmy Lop Carcass | 1 | 1 kg | As on Earth, a survivor, but not today. |
| `AnimalCarcass_Snow_Rabbit` | Snow Rabbit Carcass | 1 | 1 kg | As on Earth, a survivor, but not today. |
| `AnimalCarcass_Snow_Striker` | Snow Stalker Carcass | 1 | 8 kg | Fringe Zone apex predator, native to Icarus. |
| `AnimalCarcass_Snow_Striker_Mount` | Snow Stalker Carcass | 1 | 8 kg | Fringe Zone apex predator, native to Icarus. |
| `AnimalCarcass_Snow_Wolf` | Snow Wolf Carcass | 1 | 8 kg | A savage pack hunter. |
| `Saddle_Raptor` | Specialised Raptor Saddle | 1 | 1.5 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `AnimalCarcass_Irradiated_Prospector` | Spectre Carcass | 1 | 8 kg | The mangled remains of what appears to have once been a prospector... |
| `AnimalCarcass_Spider` | Spider Carcass | 1 | 8 kg | An example of scientific overreach. |
| `AnimalCarcass_Swamp_Slug_Enzyme` | Spliced Viscid Carcass | 1 | 20 kg | Corpse of a giant slug, modified by enzyme research. |
| `Splint` | Splint | 10 | 1 kg | Heals a broken leg. |
| `AnimalCarcass_Tame_Bunny_B` | Spotted Bunny Carcass | 1 | 5 kg | A furry friend lies dead at your feet. |
| `Mission_DNA_Sample` | Stable Garganutan DNA Sample | 1 | 0.01 kg | A Stable Sample of Garganutan DNA ready for Transport. |
| `Stasis_Bag_Full_ELY4_NPC1` | Stasis Bag (Agent Bob) | 1 | 75 kg | Wedge is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_IM_Researcher2` | Stasis Bag (Associate Researcher Felix) | 1 | 75 kg | Felix is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_RG_NPC3` | Stasis Bag (Drill Chief Biggs) | 1 | 75 kg | Biggs is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_RG_NPC4` | Stasis Bag (Excavator Wedge) | 1 | 75 kg | Wedge is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_RG_NPC1` | Stasis Bag (Foreman Voss) | 1 | 75 kg | Voss is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_Ape` | Stasis Bag (Infant Ape) | 1 | 75 kg | Infant Ape is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_Iris` | Stasis Bag (Iris) | 1 | 75 kg | Iris is frozen in a medically induced stasis ready to be transported to safety. |
| `Mission_Stasis_Bag_Full_NPC_5` | Stasis Bag (Lieutenant Washington) | 1 | 75 kg | Washington is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_NPC_4` | Stasis Bag (Private Simmons) | 1 | 75 kg | Simmons is frozen in a medically induced stasis ready to be transported off planet. |
| `Mission_Stasis_Bag_Full_RG_NPC2` | Stasis Bag (Technician Harken) | 1 | 75 kg | Harken is frozen in a medically induced stasis ready to be transported off planet. |
| `Steel_Axe` | Steel Axe | 1 | 0.5 kg | A steel axe, for swifter felling and hewing. |
| `Steel_Hammer` | Steel Hammer | 1 | 2 kg | The most efficient tool for repairing damaged structures. |
| `Shield_Steel` | Steel Heater Shield | 1 | 2.5 kg | A sturdy shield made of durable steel, providing reliable protection against threats. |
| `Steel_Knife` | Steel Knife | 1 | 0.5 kg | A tempered needlepoint hunting blade. |
| `Steel_Pickaxe` | Steel Pickaxe | 1 | 0.5 kg | Tempered steel, suitable for even the toughest of metals. |
| `AnimalCarcass_Stomper` | Stomper Carcass | 1 | 5 kg | The ground no longer trembles beneath the stomper's immense legs. |
| `AnimalCarcass_Stomper_Matriarch` | Stomper Matriarch Carcass | 1 | 5 kg | Larger and more heavily armored, this matriarch once ruled its territory through sheer force. |
| `Stone_Axe` | Stone Axe | 1 | 0.5 kg | A roughly-made axe, but fells trees well enough. |
| `Stone_Knife` | Stone Knife | 1 | 0.5 kg | A basic hunting tool, strong and sharp enough ... just. |
| `Stone_Pickaxe` | Stone Pickaxe | 1 | 0.5 kg | Break rocks with stone. |
| `AnimalCarcass_RockDog` | Stonejaw Carcass | 1 | 10 kg | A large predator with a rock-like outer coating that protects it from most damage. |
| `AnimalCarcass_Storca` | Storca Carcass | 1 | 8 kg | The sleek storca lies here, never to rejoin its pack. |
| `Pet_Bandana_Pattern3_Blue` | Striped Blue Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern3_Green` | Striped Green Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern3_Red` | Striped Red Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern3_White` | Striped White Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `AnimalCarcass_SwampQuad_Mount` | Stryder Carcass | 1 | 10 kg | The Stryder evolved to run. This one did not run fast enough. |
| `AnimalCarcass_Swamp_Quad` | Stryder Carcass | 1 | 10 kg | The Stryder evolved to run. This one did not run fast enough. |
| `Pet_Collar_Studded_Black_Gold` | Studded Black & Gold Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Black_Silver` | Studded Black & Silver Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Black_Black` | Studded Black Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Brown_Black` | Studded Brown & Black Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Brown_Gold` | Studded Brown & Gold Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Brown_Silver` | Studded Brown & Silver Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Pink_Black` | Studded Pink & Black Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Pink_Gold` | Studded Pink & Gold Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_Pink_Silver` | Studded Pink & Silver Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_White_Black` | Studded White & Black Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_White_Gold` | Studded White & Gold Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Pet_Collar_Studded_White_Silver` | Studded White & Silver Pet Collar | 1 | 0.25 kg | A fashionable accessory for your favourite friend. |
| `Suture_Kit` | Suture Kit | 10 | 0.2 kg | A basic medical kit for healing deep wounds. |
| `AnimalCarcass_HoppingCreature_Swamp` | Swamp Hopper Carcass | 1 | 10 kg | Matted hide and swollen limbs hint at a life spent in stagnant wetlands. |
| `AnimalCarcass_Roat_Swamp` | Swamp Roat Carcass | 1 | 1 kg | A dead specimen of local wildlife. |
| `Taxidermy_Knife` | Taxidermy Knife | 1 | 0.5 kg | A small, strong precision cutting tool. |
| `AnimalCarcass_Horse` | Terrenus Carcass | 1 | 10 kg | A once powerful steed now lies cold at your feet. |
| `AnimalCarcass_Horse_Mount` | Terrenus Carcass | 1 | 10 kg | A once powerful steed now lies cold at your feet. |
| `Thermos` | Thermos | 1 | 0.75 kg | Like a Canteen, but with better thermal protection |
| `Titanium_Axe` | Titanium Axe | 1 | 0.5 kg | A savagely sharp, extremely durable hand axe. |
| `Titanium_Hammer` | Titanium Hammer | 1 | 2 kg | A durable and reliable tool for structure repair. |
| `Titanium_Knife` | Titanium Knife | 1 | 0.5 kg | A blade as hard and lightweight as life itself. |
| `Titanium_Pickaxe` | Titanium Pickaxe | 1 | 0.5 kg | An extremely strong, lightweight mining tool. |
| `Titanium_Shovel` | Titanium Shovel | 1 | 0.5 kg | Can be used to dig dirt mounds on dirt or grass, or shovel snow off your roof. Provides moderate storm resistance to your crops. |
| `Titanium_Sickle` | Titanium Sickle | 1 | 0.5 kg | A resilient version of an antique design. |
| `Shield_Titanium` | Titanium Tower Shield | 1 | 2 kg | A heavy-duty shield made from ultra-strong titanium, providing excellent protection against threats. |
| `AnimalCarcass_Tame_Tortoise_A` | Tortoise Carcass | 1 | 5 kg | A steady friend lies dead at your feet. |
| `DEV_Transform_Tool` | Transform Tool | 1 | 0.01 kg | Left click to select in-world actor to transform. Use the popup to fine-tune location, rotation, and scale |
| `AnimalCarcass_Ghost_Crocodile` | Trapjaw Carcass | 1 | 5 kg | Carcass of a large snapping creature. |
| `Pet_Bandana_Pattern2_Blue` | Tribal Blue Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern2_Green` | Tribal Green Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern2_Red` | Tribal Red Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern2_White` | Tribal White Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `AnimalCarcass_Tusker` | Tusker Carcass | 1 | 10 kg | The massive bulk of this tusker has finally collapsed, its armor-like hide still warm. |
| `AnimalCarcass_Tusker_Mount` | Tusker Carcass | 1 | 10 kg | The massive bulk of this tusker has finally collapsed, its armor-like hide still warm. |
| `AnimalCarcass_SwampBird` | Ubis Carcass | 1 | 10 kg | The body of a large flightless bird. Its bone-like face makes a natural death mask. |
| `AnimalCarcass_SwampBird_Mount` | Ubis Carcass | 1 | 10 kg | The body of a large flightless bird. Its bone-like face makes a natural death mask. |
| `Exotic_Uranium_Collector` | Uranium Extraction Unit | 1 | 8 kg | A portable mining unit powered by electricity, used to extract resources from Uranium deposits. Creatures will attack this device when active. |
| `AnimalCarcass_DragonFly` | Venomfly Carcass | 1 | 8 kg | Iridescent wings lie crumpled, their toxic payload now harmless. |
| `Mission_Vesper_Cage` | Vesper Cage | 1 | 5 kg | Can trap small creatures such as Vespers. |
| `AnimalCarcass_Swamp_Slug` | Viscid Carcass | 1 | 20 kg | Corpse of a giant slug, poisonous slime still drips off its lifeless body. |
| `Jerry_Can_Water` | Water Can | 1 | 3 kg | Large bulky water can, useful for travelling. |
| `SplineTool_Water` | Water Pipe Tool | 1 | 0.1 kg | A tool to help create and connect Water networks. |
| `Watering_Can` | Watering Can | 1 | 0.5 kg | When used will water any crop plots or dirt mounds in a small area in front of you. |
| `Saddle_Cart_Water` | Watering Cart | 1 | 80 kg | A cart which when stocked with water and pulled by a Buffalo, Tusker, or Bull, will water nearby crops. |
| `Waterskin` | Waterskin | 1 | 0.25 kg | A basic water bladder. |
| `Pet_Bandana_Pattern4_Blue` | Wavy Blue Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern4_Green` | Wavy Green Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern4_Red` | Wavy Red Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `Pet_Bandana_Pattern4_White` | Wavy White Pet Bandana | 1 | 0.1 kg | A fashionable accessory for your favourite friend. |
| `AnimalCarcass_WildBoar` | Wild Boar Carcass | 1 | 6 kg | The remains of one of nature's most feral creations. |
| `AnimalCarcass_WildBoar_Tame` | Wild Boar Carcass | 1 | 6 kg | The remains of one of nature's most feral creations. |
| `AnimalCarcass_Conifer_Wolf` | Wolf Carcass | 1 | 8 kg | A savage pack hunter. |
| `AnimalCarcass_Conifer_Wolf_Tame` | Wolf Carcass | 1 | 8 kg | A savage pack hunter. |
| `Building_RepairTool` | Wood Hammer | 1 | 1 kg | Maintain or upgrade your structures against the wrath of Icarus. |
| `Wood_Rag_Torch` | Wood Rag Torch | 1 | 0.5 kg | An easily crafted source of illumination. |
| `Wooden_Shield` | Wood Shield | 1 | 1.5 kg | A rudimentary shield that can be used to block incoming attacks. |
| `Wood_Flare` | Wood Torch | 1 | 0.5 kg | A longer burning source of light in the darkness. |
| `Saddle_Cart` | Wooden Cart | 1 | 80 kg | Place this cart inside a tamed Buffalo, Tusker, or Bull's inventory to greatly increase its carrying capacity. |
| `Wooden_Fishing_Rod` | Wooden Fishing Rod | 1 | 1 kg | A sturdy fishing rod. |
| `Stone_Shovel` | Wooden Shovel | 1 | 0.5 kg | Can be used to collect dirt and sand when digging, or shovel snow off your roof. |
| `AnimalCarcass_Mammoth` | Woolly Mammoth Carcass | 1 | 10 kg | A behemoth from prehistory. |
| `AnimalCarcass_WoollyMammoth_Mount` | Woolly Mammoth Carcass | 1 | 10 kg | A behemoth from prehistory. |
| `Saddle_Mammoth_Standard` | Woolly Mammoth Saddle | 1 | 1.5 kg | Place this saddle inside a tamed creature's inventory to allow it to become rideable |
| `AnimalCarcass_Ape_Juvenile_Wounded` | Wounded Garganutan | 1 | 5 kg | The Wounded Body of what looks like a Giant Ape. |
| `AnimalCarcass_Irradiated_Mutation` | Wraith Carcass | 1 | 8 kg | The carcass of a mutated prospector. |
| `AnimalCarcass_Zebra` | Zebra Carcass | 1 | 10 kg | A gregarious, migratory grazer and icon of the savannah. |
| `AnimalCarcass_Zebra_Mount` | Zebra Carcass | 1 | 10 kg | A gregarious, migratory grazer and icon of the savannah. |

## Attachments & Modules

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Feet_Legs_Attachment_Movement_Bonus_2` | Advanced Aerodynamic Attachment | 1 | 1 kg | An attachment that greatly improves swimming and climbing speed, and greatly reduces jumping stamina cost. |
| `Tool_Attachment_Attack_Speed_2` | Advanced Attack Speed Attachment | 1 | 1 kg | An attachment that greatly increases your attack speed. |
| `Arms_Attachment_Tool_Use_2` | Advanced Calibrated Grip Attachment | 1 | 1 kg | An attachment that greatly reduces the stamina used for tool actions and the durability loss of tools. |
| `Knife_Attachment_Bone_Yield_2` | Advanced Carcass Harvesting Attachment | 1 | 1 kg | An attachment that greatly increases the yield of bone from creatures. |
| `Pickaxe_Attachment_Copper_Yield_2` | Advanced Copper Attachment | 1 | 1 kg | An attachment that greatly increases the yield of Copper from ore nodes. |
| `Ranged_Weapon_Attachment_Economic_2` | Advanced Economic Attachment | 1 | 1 kg | An attachment that increases the durability of your weapon. |
| `Axe_Attachment_FellingDamage_2` | Advanced Felling Damage Attachment | 1 | 1 kg | An attachment that increases damage to felling trees, cutting them down in less strikes. |
| `Ranged_Weapon_Attachment_Lightweight_2` | Advanced Flexible Frame Attachment | 1 | 1 kg | An attachment that increases your movement speed while aiming, and the amount you can carry. |
| `Pickaxe_Attachment_Gold_Yield_2` | Advanced Gold Attachment | 1 | 1 kg | An attachment that greatly increases the yield of Gold from ore nodes. |
| `Ranged_Weapon_Attachment_Damage_2` | Advanced Handcannon Attachment | 1 | 1 kg | An attachment that greatly increases both projectile and critical damage. |
| `Advanced_Iron_Lure` | Advanced Iron Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of iron, to attract more fish. |
| `Knife_Attachment_Leather_Yield_2` | Advanced Leather Attachment | 1 | 1 kg | An attachment that greatly increases your chance of gathering leather from creatures. |
| `Ranged_Weapon_Attachment_Speed_2` | Advanced Lightweight Frame Attachment | 1 | 1 kg | An attachment that increases your movement speed while aiming and your reload speed. |
| `Tool_Attachment_Melee_Damage_2` | Advanced Melee Damage Attachment | 1 | 1 kg | An attachment that greatly increases your melee damage. |
| `Ranged_Weapon_Attachment_Decreased_Spread_2` | Advanced Narrow Barrel Attachment | 1 | 1 kg | An attachment that greatly reduces the spread of your shots. |
| `Feet_Body_Legs_Attachment_Stealth_Movement_2` | Advanced Noise Suppression Attachment | 1 | 1 kg | An attachment that greatly reduces the threat while stealth and greatly improves crouched movement speed. |
| `Chest_Attachment_StomachCapacity_2` | Advanced Nutrition Attachment | 1 | 1 kg | An attachment that allows an extra active food buff and increases the duration of food buffs. |
| `Body_Legs_Attachment_Regen_Resistance_2` | Advanced Plating Attachment | 1 | 1 kg | An attachment that greatly improves health regeneration and physical resistance. |
| `Pickaxe_Attachment_Platnium_Yield_2` | Advanced Platinum Attachment | 1 | 1 kg | An attachment that greatly increases the yield of Platinum from ore nodes. |
| `Body_Legs_Arms_Attachment_Carrying_Bonus_2` | Advanced Pockets Attachment | 1 | 1 kg | An attachment that greatly increases carrying capacity and inventory slots. |
| `Knife_Attachment_Prime_Meat_Chance_2` | Advanced Prime Meat Attachment | 1 | 1 kg | An attachment that greatly increases your chance of gathering Prime Meat from creatures. |
| `Sickle_Attachment_Reaping_Yield_2` | Advanced Reaping Attachment | 1 | 1 kg | An attachment that greatly increases the yield of plants from reaping. |
| `Hammer_Attachment_Repair_2` | Advanced Repair Speed Attachment | 1 | 1 kg | An attachment that greatly increases your speed of repairs. |
| `Feet_Arms_Attachment_Fall_Resistance_2` | Advanced Rubberized Attachment | 1 | 1 kg | An attachment that greatly reduces falling damage taken and chance to receive a sprain. |
| `Ranged_Weapon_Attachment_ADS_Upgrade_2` | Advanced Scope Attachment | 1 | 1 kg | An attachment that greatly increases your aiming speed. |
| `Ranged_Weapon_Attachment_Stealth_2` | Advanced Silencer Attachment | 1 | 1 kg | An attachment that greatly increases your damage while stealthed. |
| `Ranged_Weapon_Attachment_Sniper_2` | Advanced Sniper Scope Attachment | 1 | 1 kg | An attachment that allows you an even closer view of your target, and greatly increases damage. |
| `Helmet_Attachment_Storm_Resistance_2` | Advanced Storm Visor Attachment | 1 | 1 kg | An attachment that greatly improves stamina regeneration in storms and exposure resistance. |
| `Ranged_Weapon_Attachment_Wear_2` | Advanced Strengthened Strings Attachment | 1 | 1 kg | An attachment that greatly increases the speed of projectiles and uses less stamina. |
| `Helmet_Attachment_Poison_Water_2` | Advanced Supplemental Filtration Attachment | 1 | 1 kg | An attachment that greatly reduces the chance of poison and water usage. |
| `Helmet_Attachment_Cave_Resistance_2` | Advanced Supplemental Respiration Attachment | 1 | 1 kg | An attachment that greatly helps prevent cave sickness and greatly improves health regeneration while in caves. |
| `Pickaxe_Attachment_Titanium_2` | Advanced Titanium Attachment | 1 | 1 kg | An attachment that greatly increases the yield of Titanium from ore nodes. |
| `Ranged_Weapon_Attachment_Ammo_Highlight_2` | Advanced Trajectory Module Attachment | 1 | 1 kg | An attachment that greatly increases the speed of projectiles. |
| `Axe_Attachment_Felling_Yield_2` | Advanced Wood Yield Attachment | 1 | 1 kg | An attachment that greatly increases the yield of wood from felling trees. |
| `Feet_Legs_Attachment_Movement_Bonus_1` | Aerodynamic Attachment | 1 | 1 kg | An attachment that improves swimming and climbing speed, and reduces jumping stamina cost. |
| `Pickaxe_Attachment_BauxiteYield_1` | Aluminium Attachment | 1 | 1 kg | An attachment that increases the yield of aluminium. |
| `Tool_Attachment_Attack_Speed_1` | Attack Speed Attachment | 1 | 1 kg | An attachment that increases your attack speed. |
| `Bark_Lure` | Bark Lure | 1 | 0.25 kg | A basic lure carefully crafted from bark, to attract more fish. |
| `Ranged_Weapon_Attachment_Increased_Spread` | Barrel Widening Attachment | 1 | 1 kg | An attachment that increases the spread of your shots. |
| `Ranged_Weapon_Attachment_ADS_Upgrade_1` | Basic Scope Attachment | 1 | 1 kg | An attachment that increases your aiming speed. |
| `Black_Wolf_Lure` | Black Wolf Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of the remains of a Black Wolf. |
| `Tool_Attachment_Bleed` | Bleed Attachment | 1 | 1 kg | An attachment that has a chance to inflict Bleed on hit creatures. |
| `Blue_Reed_Lure` | Blue Reed Lure | 1 | 0.25 kg | A delicate lure carefully crafted from flowers, to attract more fish. |
| `Bone_Lure` | Bone Lure | 1 | 0.25 kg | A lightweight lure carefully crafted out of bone, to attract more fish. |
| `Arms_Attachment_Tool_Use_1` | Calibrated Grip Attachment | 1 | 1 kg | An attachment that reduces the stamina used for tool actions and the durability loss of tools. |
| `Knife_Attachment_Bone_Yield_1` | Carcass Harvesting Attachment | 1 | 1 kg | An attachment that increases the yield of bone from creatures. |
| `Sledgehammer_Attachment_ClayYield_1` | Clay Attachment | 1 | 1 kg | An attachment that increases the yield of Clay from ore nodes. |
| `Armor_Attachment_Comfort_1` | Comfort Attachment | 1 | 1 kg | An attachment that increases comfort level on armor. |
| `Pickaxe_Attachment_Copper_Yield_1` | Copper Attachment | 1 | 1 kg | An attachment that increases the yield of Copper from ore nodes. |
| `Cured_Leather_Lure` | Cured Leather Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of leather, to attract more fish. |
| `Dogtags_Lure` | Dogtags Lure | 1 | 0.25 kg | A flashy lure carefully crafted out of... dogtags? |
| `Ranged_Weapon_Attachment_Economic_1` | Economic Attachment | 1 | 1 kg | An attachment that increases the durability of your weapon. |
| `Laser_Attachment_Electric` | Electric Conversion Attachment | 1 | 1 kg | Converts Laser Collision Damage into Electric. |
| `Tool_Attachment_Electroshock` | Electroshock Attachment | 1 | 1 kg | An attachment that has a chance to inflict Electroshock on hit creatures. |
| `Guns_Attachment_ExtendedAmmo_1` | Extended Ammo Attachment | 1 | 1 kg | An attachment that increases ammo capacity and reload speed for guns. |
| `Ranged_Weapon_Attachment_Extended_Mag` | Extended Chamber Attachment | 1 | 1 kg | An attachment that increases your ammo capacity and reload speed. |
| `Axe_Attachment_FellingDamage_1` | Felling Damage Attachment | 1 | 1 kg | An attachment that increases damage to felling trees, cutting them down in less strikes. |
| `Fiber_Lure` | Fiber Lure | 1 | 0.25 kg | A basic lure carefully crafted out of fiber, to attract more fish. |
| `Laser_Attachment_Fire` | Fire Conversion Attachment | 1 | 1 kg | Converts Laser Collision Damage into Fire. |
| `Fish_Paste_Lure` | Fish Paste Lure | 1 | 0.25 kg | A compressed ball of fish paste designed to dissolve slowly in water. |
| `Ranged_Weapon_Attachment_Lightweight_1` | Flexible Frame Attachment | 1 | 1 kg | An attachment that increases your movement speed while aiming, and the amount you can carry. |
| `Laser_Attachment_Frost` | Frost Conversion Attachment | 1 | 1 kg | Converts Laser Collision Damage into Frost. |
| `Pickaxe_Attachment_Gold_Yield_1` | Gold Attachment | 1 | 1 kg | An attachment that increases the yield of Gold from ore nodes. |
| `Gold_Ore_Lure` | Gold Ore Lure | 1 | 0.25 kg | A luxurious lure carefully crafted out of gold, to attract more fish. |
| `Gorse_Flower_Lure` | Gorse Flower Lure | 1 | 0.25 kg | A delicate lure carefully crafted out of flowers, to attract more fish. |
| `Ranged_Weapon_Attachment_Damage_1` | Handcannon Attachment | 1 | 1 kg | An attachment that increases both projectile and critical damage. |
| `Ranged_Weapon_Attachment_Animal_Highlight` | Hunting Scope Attachment | 1 | 1 kg | An attachment that highlights your target when aiming. |
| `Iron_Lure` | Iron Lure | 1 | 0.25 kg | A heavier lure carefully crafted out of iron, to attract more fish. |
| `Legs_Attachment_Jump_1` | Jump Attachment | 1 | 1 kg | An attachment that increases jump height and decreases stamina cost. |
| `Knife_Attachment_VestigeChance_1` | Knife Vestige Attachment | 1 | 1 kg | An attachment that adds a chance to obtain a vestige when skinning. |
| `Knife_Attachment_Leather_Yield_1` | Leather Attachment | 1 | 1 kg | An attachment that increases your chance of gathering leather from creatures. |
| `Ranged_Weapon_Attachment_Speed_1` | Lightweight Frame Attachment | 1 | 1 kg | An attachment that increases your movement speed while aiming and your reload speed. |
| `Tool_Attachment_Melee_Damage_1` | Melee Damage Attachment | 1 | 1 kg | An attachment that increases your melee damage. |
| `Pickaxe_Attachment_MiningRadius_1` | Mining Radius Attachment | 1 | 1 kg | An attachment that increases the mining radius of a pickaxe. |
| `Ranged_Weapon_Attachment_Decreased_Spread_1` | Narrow Barrel Attachment | 1 | 1 kg | An attachment that reduces the spread of your shots. |
| `Feet_Body_Legs_Attachment_Stealth_Movement_1` | Noise Suppression Attachment | 1 | 1 kg | An attachment that reduces the threat while stealth and improves crouched movement speed. |
| `Body_Attachment_Stomach_Capacity` | Nutrition Attachment | 1 | 1 kg | An attachment that allows an extra active food buff and increases the duration of food buffs. |
| `Sledgehammer_Attachment_ObsidianYield_1` | Obsidian Attachment | 1 | 1 kg | An attachment that increases the yield of Obsidian from ore nodes. |
| `Chest_Attachment_Oxygen_1` | Oxygen Attachment | 1 | 1 kg | An attachment that decreases Oxygen consumption. |
| `Pistol_Attachment_Accuracy_1` | Pistol Accuracy Attachment | 1 | 1 kg | An attachment that increases accuracy for Pistols. |
| `Body_Legs_Attachment_Regen_Resistance_1` | Plating Attachment | 1 | 1 kg | An attachment that improves health regeneration and physical resistance. |
| `Pickaxe_Attachment_Platnium_Yield_1` | Platinum Attachment | 1 | 1 kg | An attachment that increases the yield of Platinum from ore nodes. |
| `Body_Legs_Arms_Attachment_Carrying_Bonus_1` | Pockets Attachment | 1 | 1 kg | An attachment that increases carrying capacity and inventory slots. |
| `Tool_Attachment_Poison` | Poison Attachment | 1 | 1 kg | An attachment that has a chance to inflict Poison on hit creatures. |
| `Laser_Attachment_Poison` | Poison Conversion Attachment | 1 | 1 kg | Converts Laser Collision Damage into Fire. |
| `Poison_Sack_Lure` | Poison Sac Lure | 1 | 0.25 kg | A basic lure carefully crafted from an intact poison sac. |
| `Knife_Attachment_Prime_Meat_Chance_1` | Prime Meat Attachment | 1 | 1 kg | An attachment that increases your chance of gathering Prime Meat from creatures. |
| `Guns_Attachment_Damage_1` | Projectile Damage Attachment | 1 | 1 kg | An attachment that increases damage for guns. |
| `Ranged_Weapon_Attachment_Additional_Projectiles` | Prototype Notch Attachment | 1 | 1 kg | An attachment that increases your chance to fire two bolts at once. |
| `Arms_Attachment_FistDamage_1` | Punch Damage Attachment | 1 | 1 kg | An attachment that increases damage from fist attacks. |
| `Rock_Golem_Attachment` | Quarrite Armor Attachment | 1 | 0.5 kg | An attachment that grants damage reduction and health regen. |
| `Ranged_Weapon_Attachment_Rapid_Fire` | Rapid Fire Attachment | 1 | 1 kg | An attachment that increases the speed of projectiles and your reload speed. |
| `Sickle_Attachment_Reaping_Yield_1` | Reaping Attachment | 1 | 1 kg | An attachment that increases the yield of plants from reaping. |
| `Body_Head_Attachment_Quick_Healing` | Recovery Attachment | 1 | 1 kg | An attachment that improves the recovery speed of all afflictions. |
| `Reed_Flower_Lure` | Reed Flower Lure | 1 | 0.25 kg | A delicate lure carefully crafted out of flowers, to attract more fish. |
| `Refined_Wood_Lure` | Refined Wooden Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of wood, to attract more fish. |
| `Hammer_Attachment_Repair_1` | Repair Speed Attachment | 1 | 1 kg | An attachment that increases your speed of repairs. |
| `Rifle_Attachment_Accuracy_1` | Rifle Accuracy Attachment | 1 | 1 kg | An attachment that increases accuracy for Rifles. |
| `Rotten_Meat_Lure` | Rotten Meat Lure | 1 | 0.25 kg | A basic lure carefully crafted from... rotten meat. |
| `Rubber_Lure` | Rubber Lure | 1 | 0.25 kg | A basic lure carefully crafted out of rubber, to attract more fish. |
| `Feet_Arms_Attachment_Fall_Resistance_1` | Rubberized Attachment | 1 | 1 kg | An attachment that reduces falling damage taken and chance to receive a sprain. |
| `Sandwyrm_Lure` | Sandwyrm Queen Lure | 1 | 0.25 kg | A lure created from the spoils of a fight against a Queen. |
| `Sledgehammer_Attachment_ScoriaYield_1` | Scoria Attachment | 1 | 1 kg | An attachment that increases the yield of Scoria from ore nodes. |
| `Scorpion_Lure` | Scorpion Tail Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of a deadly Scorpion tail. |
| `Seed_Harvester` | Seed Harvesting Attachment | 1 | 15 kg | An attachment for the Harvesting Cart enabling collection of seeds while harvesting |
| `Plough_Platinum` | Seeding Cart Platinum Plow | 1 | 15 kg | An attachment for the seeding cart to create medium quality mounds when seeding. |
| `Plough_Steel` | Seeding Cart Steel Plow | 1 | 15 kg | An attachment for the seeding cart to create quality mounds when seeding. |
| `Plough_Titanium` | Seeding Cart Titanium Plow | 1 | 15 kg | An attachment for the seeding cart to create high quality mounds when seeding. |
| `Ranged_Weapon_Attachment_Stealth_1` | Silencer Attachment | 1 | 1 kg | An attachment that increases your damage while stealthed. |
| `Sledgehammer_Attachment_Slow_1` | Slow Attachment | 1 | 1 kg | An attachment that adds a chance to slow on attack. |
| `Ranged_Weapon_Attachment_Sniper_1` | Sniper Scope Attachment | 1 | 1 kg | An attachment that allows you a closer view of your target, and increases damage. |
| `Pickaxe_Attachment_BauxiteYield_2` | Specialist Aluminium Attachment | 1 | 1 kg | An attachment that increases the yield of aluminium. |
| `Sledgehammer_Attachment_ClayYield_2` | Specialist Clay Attachment | 1 | 1 kg | An attachment that increases the yield of Clay from ore nodes. |
| `Armor_Attachment_Comfort_2` | Specialist Comfort Attachment | 1 | 1 kg | An attachment that increases comfort level on armor. |
| `Guns_Attachment_ExtendedAmmo_2` | Specialist Extended Ammo Attachment | 1 | 1 kg | An attachment that increases ammo capacity and reload speed for guns. |
| `Legs_Attachment_Jump_2` | Specialist Jump Attachment | 1 | 1 kg | An attachment that increases jump height and decreases stamina cost. |
| `Knife_Attachment_VestigeChance_2` | Specialist Knife Vestige Attachment | 1 | 1 kg | An attachment that adds a chance to obtain a vestige when skinning. |
| `Pickaxe_Attachment_MiningRadius_2` | Specialist Mining Radius Attachment | 1 | 1 kg | An attachment that increases the mining radius of a pickaxe. |
| `Sledgehammer_Attachment_ObsidianYield_2` | Specialist Obsidian Attachment | 1 | 1 kg | An attachment that increases the yield of Obsidian from ore nodes. |
| `Chest_Attachment_Oxygen_2` | Specialist Oxygen Attachment | 1 | 1 kg | An attachment that decreases Oxygen consumption. |
| `Pistol_Attachment_Accuracy_2` | Specialist Pistol Accuracy Attachment | 1 | 1 kg | An attachment that greatly increases accuracy for Pistols. |
| `Guns_Attachment_Damage_2` | Specialist Projectile Damage Attachment | 1 | 1 kg | An attachment that increases damage for guns. |
| `Arms_Attachment_FistDamage_2` | Specialist Punch Damage Attachment | 1 | 1 kg | An attachment that increases damage from fist attacks. |
| `Rifle_Attachment_Accuracy_2` | Specialist Rifle Accuracy Attachment | 1 | 1 kg | An attachment that greatly increases accuracy for Rifles. |
| `Sledgehammer_Attachment_ScoriaYield_2` | Specialist Scoria Attachment | 1 | 1 kg | An attachment that increases the yield of Scoria from ore nodes. |
| `Sledgehammer_Attachment_Slow_2` | Specialist Slow Attachment | 1 | 1 kg | An attachment that adds a chance to slow on attack. |
| `Arms_Attachment_ThrowAccuracy_2` | Specialist Throw Accuracy Attachment | 1 | 1 kg | An attachment that increases accuracy of thrown projectiles. |
| `Tool_Attachment_Durability_2` | Specialist Tool Durability Attachment | 1 | 1 kg | An attachment that decreases durability loss for tools. |
| `Tool_Attachment_StaminaCost_2` | Specialist Tool Stamina Attachment | 1 | 1 kg | An attachment that decreases stamina loss for tool usage. |
| `Helmet_Attachment_Storm_Resistance_1` | Storm Visor Attachment | 1 | 1 kg | An attachment that improves stamina regeneration in storms and exposure resistance. |
| `Ranged_Weapon_Attachment_Wear_1` | Strengthened Strings Attachment | 1 | 1 kg | An attachment that increases the speed of projectiles and uses less stamina. |
| `Helmet_Attachment_Poison_Water_1` | Supplemental Filtration Attachment | 1 | 1 kg | An attachment that reduces the chance of poison and water usage. |
| `Helmet_Attachment_Cave_Resistance_1` | Supplemental Respiration Attachment | 1 | 1 kg | An attachment that helps prevent cave sickness and improves health regeneration while in caves. |
| `Sickle_Attachment_Harvest_Seeds` | Threshing Attachment | 1 | 1 kg | An attachment that allows the collection of Seeds directly from plants when harvesting. |
| `Arms_Attachment_ThrowAccuracy_1` | Throw Accuracy Attachment | 1 | 1 kg | An attachment that increases accuracy of thrown projectiles. |
| `Pickaxe_Attachment_Titanium_1` | Titanium Attachment | 1 | 1 kg | An attachment that increases the yield of Titanium from ore nodes. |
| `Tool_Attachment_Durability_1` | Tool Durability Attachment | 1 | 1 kg | An attachment that decreases durability loss for tools. |
| `Tool_Attachment_StaminaCost_1` | Tool Stamina Attachment | 1 | 1 kg | An attachment that decreases stamina loss for tool usage. |
| `Head_Attachment_Boss_Tracker` | Tracking Attachment | 1 | 1 kg | An attachment that allows the tracking of world bosses and improves damage to enemy weak points. |
| `Ranged_Weapon_Attachment_Ammo_Highlight_1` | Trajectory Module Attachment | 1 | 1 kg | An attachment that increases the speed of projectiles. |
| `White_Jelly_Lure` | White Jelly Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted from White Jelly, to attract more fish. |
| `Wolf_Lure` | Wolf Lure | 1 | 0.25 kg | A sophisticated lure carefully crafted out of a rather unfortunate Wolf. |
| `Axe_Attachment_Felling_Yield_1` | Wood Yield Attachment | 1 | 1 kg | An attachment that increases the yield of wood from felling trees. |
| `Wood_Lure` | Wooden Lure | 1 | 0.25 kg | A basic lure carefully crafted out of wood, to attract more fish. |
| `Yeast_Lure` | Yeast Lure | 1 | 0.25 kg | A basic lure carefully crafted from yeast, to attract more fish. |

## Consumables, Food & Medicine

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Agave` | Agave | 100 | 0.25 kg | A desert plant known for its hardy growth and sweet core. |
| `Agave_Syrup` | Agave Syrup | 10 | 0.15 kg | A natural sweetener extracted from Agave. |
| `Animal_Gruel_Fish` | Animal Fish Gruel | 25 | 0.05 kg | Will satisfy an animals hunger, but not their taste buds. |
| `Animal_Gruel_Fruit` | Animal Fruit Gruel | 25 | 0.05 kg | Will satisfy an animals hunger, but not their taste buds. |
| `Animal_Gruel_Meat` | Animal Meat Gruel | 25 | 0.05 kg | Will satisfy an animals hunger, but not their taste buds. |
| `Animal_Gruel_Vegetable` | Animal Vegetable Gruel | 25 | 0.05 kg | Will satisfy an animals hunger, but not their taste buds. |
| `Antiparasitic_Paste` | Anti-parasitic Paste | 10 | 0.25 kg | A medical preparation for reducing the duration of festering wounds, dysentry and other parasites. |
| `Antiparasitic_Pill` | Anti-parasitic Pill | 10 | 0.01 kg | A potent antibacterial preparation for preventing festering wounds, dysentry and other parasites. |
| `Antiparasitic_Tonic` | Anti-parasitic Tonic | 10 | 0.25 kg | A medicinal preparation for curing festering wounds, dysentry and other parasites. |
| `Antipoison_Paste` | Anti-poison Paste | 10 | 0.25 kg | A basic toxicology and anti-venom kit to reduce the duration of poisoning. |
| `Antipoison_Pill` | Anti-poison Pill | 10 | 0.01 kg | An long-acting anti-venom to prevent poisoning. |
| `Antipoison_Tonic` | Anti-poison Tonic | 10 | 0.25 kg | Fast-working anti-venom to combat poisoning. |
| `AntiRadiation_Tonic` | Anti-Radiation Tonic | 10 | 0.25 kg | Slowly Cleans Irradiated Blood and Stimulates The Repair of Cells |
| `AntiRadiation_Transfusion` | Anti-Radiation Transfusion | 10 | 0.25 kg | Slowly Cleans Irradiated Blood and Stimulates The Repair of Cells. |
| `Antibiotic_Paste` | Antibiotic Paste | 10 | 0.25 kg | Reduces the duration of food poisoning, and other low grade infections. |
| `Antibiotic_Pill` | Antibiotic Pill | 10 | 0.01 kg | A broad-spectrum antibacterial agent, protecting against food poisoning, wound infections and cave sickness. |
| `Antibiotic_Tonic` | Antibiotic Tonic | 10 | 0.25 kg | An antibacterial distillation that cures food poisoning, wound infections and afflictions like cave sickness. |
| `Food_Animal_Feed_Pumpkin` | Arctic Animal Feed | 100 | 0.5 kg | A feed that will help animals survive arctic environments. |
| `Avocado` | Avocado | 100 | 0.25 kg | A fruit with a creamy texture and nutty flavor, high in healthy fats. |
| `Bacon_Sandwich` | Bacon Butty | 10 | 0.25 kg | A simple yet delicious dish. |
| `Banana` | Banana | 30 | 0.01 kg | A Delicious looking Yellow Banana. |
| `Banana_Bread` | Banana Bread | 10 | 0.15 kg | Banana bread which should only be consumed in the workplace. |
| `Banana_Porridge` | Banana Porridge | 10 | 0.15 kg | A hot, starchy meal made by simmering banana into a thick, sustaining mash. |
| `Banana_Tart` | Banana Tart | 10 | 0.15 kg | A baked pastry filled with sweetened banana, offering a rare taste of comfort. |
| `Banana_Toast` | Banana Toast | 10 | 0.2 kg | Some diced up banana placed gently on some lightly toasted bread. |
| `Cooked_Carrot` | Barbecue Carrot | 10 | 0.5 kg | New planet, new rules. |
| `Dried_Meat_Generic` | Basic Dried Meat | 10 | 0.25 kg | A plain piece of dried meat |
| `Beer` | Beer | 12 | 0.5 kg | Proving you can brew beer from just about anything. |
| `Food_Berry_Bar` | Berry & Seed Bar | 25 | 0.2 kg | Full of energy for long hikes. |
| `Glass_Jar_Jam` | Berry Jam | 20 | 0.5 kg | Slightly bitter, but unsurpassed. |
| `Smoked_Saltwater_Fillet` | Berry Smoked Saltwater Fillet | 10 | 0.25 kg | A flavorful snack made by smoking and preserving tender fillets of saltwater fish. |
| `Big_Breakfast` | Big Breakfast | 10 | 0.5 kg | Fried meat, eggs, tomatoes and potatoes! |
| `Blood_Thinning_Paste` | Blood Thinning Paste | 10 | 0.25 kg | A folk remedy for diminishing the effects of concussions and contusions. |
| `Blood_Thinning_Pill` | Blood Thinning Pill | 10 | 0.01 kg | A potent preventative for concussions and contusions. |
| `Blood_Thinning_Tonic` | Blood Thinning Tonic | 10 | 0.25 kg | An effective remedy for relieving concussions and contusions. |
| `Fertility_Serum_Boar` | Boar Fertility Serum | 10 | 0.05 kg | Primes a Male Boar for mating. Once primed, will seek out and fertilize a nearby Female Boar. |
| `Tequila` | Bottled Tequila | 10 | 0.1 kg | A strong distilled spirit with a fiery kick. |
| `Food_Bread` | Bread | 50 | 0.05 kg | Wholesome, filling and slow to spoil. |
| `Cooked_Kumara` | Broiled Kumara | 10 | 0.5 kg | This meal has a caramelized exterior and soft and fluffy interior. |
| `Fertility_Serum_Buffalo` | Buffalo Fertility Serum | 10 | 0.05 kg | Primes a Male Buffalo for mating. Once primed, will seek out and fertilize a nearby Female Buffalo. |
| `Fertility_Serum_Cow` | Bull Fertility Serum | 10 | 0.05 kg | Primes a Bull for mating. Once primed, will seek out and fertilize a nearby Cow. |
| `Caramel_Fruit_Tart` | Caramel Berry Tart | 10 | 0.2 kg | A scrumptious caramel tart, with berries for added flavour. |
| `Salted_Caramel_Pastry` | Caramel Pastry | 10 | 0.25 kg | An intricately baked pastry, filled with caramel and topped with salt. |
| `Caramelized_Onions` | Caramelized Onions | 10 | 0.15 kg | Slow-cooked onions with rich, sweet flavour. |
| `Carrot` | Carrot | 100 | 0.03 kg | A carrot, like many before it. |
| `Carrot_Cake` | Carrot Cake | 1 | 2 kg | A big carrot cake of 8 pieces. Deploy this to enjoy with friends. |
| `Carrot_Cake_Piece` | Carrot Cake Piece | 8 | 0.5 kg | A piece of carrot cake, made from scratch on Icarus. |
| `Grilled_Chicken` | Chargrilled Chicken | 20 | 0.5 kg | Grilled to perfection. |
| `Cooked_Corn` | Charred Corn | 10 | 0.5 kg | Grilled to perfection, depending on your standards. |
| `Cheese` | Cheese | 50 | 0.25 kg | A chunk of cheese, made on Icarus with Soybean as a rennet. |
| `Cheese_Pizza` | Cheese Pizza Slice | 8 | 0.25 kg | The most basic form of pizza that exists. |
| `Cheese_Roll` | Cheese Roll | 10 | 0.25 kg | Cheese, wrapped in bread, toasted. |
| `Coconut_Cookie` | Chewy Coconut Cookie | 20 | 0.15 kg | A chewy coconut cookie. |
| `Choc_Chip_Cookie` | Choc-Chip Cookie | 20 | 0.15 kg | A delicious chocolate chip cookie. |
| `Chocolate_Cake` | Chocolate Cake | 1 | 2 kg | A big chocolate cake of 8 pieces. Deploy this to enjoy with friends. |
| `Chocolate_Cake_Piece` | Chocolate Cake Piece | 8 | 0.5 kg | A piece of chocolate cake, made from scratch on Icarus. |
| `Smoked_Soft_Meat` | Cocoa Smoked Soft Meat | 20 | 0.05 kg | A piece of sweet smokey meat. |
| `Coconut_Cake` | Coconut Cake | 1 | 2 kg | A big coconut cake of 8 pieces. Deploy this to enjoy with friends. |
| `Coconut_Cake_Piece` | Coconut Cake Piece | 8 | 0.5 kg | A piece of coconut cake, made from scratch on Icarus. |
| `Coconut_Fish_Curry` | Coconut Fish Curry | 10 | 0.15 kg | Fish simmered in a fragrant, spiced coconut milk broth. |
| `Smoked_Fatty_Tbone` | Coffee Smoked Fatty T-bone | 20 | 0.5 kg | A large, fatty piece of smoked meat, with a punch of energy. |
| `Cooked_Agave` | Cooked Agave | 10 | 0.25 kg | Roasted to release subtle sweetness and energy. |
| `Cooked_Bacon` | Cooked Bacon | 50 | 0.1 kg | A delicately thin slice of meat |
| `Fatty_Tbone_Cooked` | Cooked Fatty T-Bone | 20 | 0.5 kg | A fiercely won, delicious steak dinner |
| `Gamey_Meat_Cooked` | Cooked Gamey Meat | 20 | 0.25 kg | A reasonably well cooked piece of meat |
| `Cooked_Garlic` | Cooked Garlic | 10 | 0.15 kg | Roasted cloves with a rich, mellow taste. |
| `Giant_Steak_Cooked` | Cooked Giant Steak | 20 | 1 kg | A prime cut from the larger beasts |
| `Cooked_Meat` | Cooked Meat | 20 | 0.05 kg | Can be eaten to satisfy hunger. |
| `Cooked_Onion` | Cooked Onion | 10 | 0.15 kg | Softened and sweetened, perfect for simple meals. |
| `Cooked_PricklyPear` | Cooked Prickly Pear | 10 | 0.25 kg | Softened cactus fruit with a mellow sweetness. |
| `Soft_Meat_Cooked` | Cooked Soft Meat | 20 | 0.2 kg | A wonderfully soft piece of meat |
| `Stringy_Meat_Cooked` | Cooked Stringy Meat | 20 | 0.25 kg | A tough, sinewy steak |
| `Cooked_Truffle` | Cooked Truffle | 10 | 0.1 kg | Cooked to enhance its earthy, luxurious flavour. |
| `White_Meat_Cooked` | Cooked White Meat | 20 | 0.2 kg | A slightly overcooked piece of meat |
| `Corn` | Corn | 100 | 0.1 kg | A staple on several planets. |
| `Food_Creamed_Corn` | Creamed Corn | 10 | 0.5 kg | Pureed corn, animal fat and water, easy to digest. |
| `Crispy_Bacon` | Crispy Bacon | 50 | 0.1 kg | A deliciously fried rasher |
| `Cooked_Potato` | Crispy Potato | 10 | 0.5 kg | Improves stamina and keeps you fuller for longer. |
| `Food_Crumbed_Fish_Fillet` | Crumbed Fish Fillet | 10 | 0.5 kg | Battered in breadcrumbs, lightly fried, boosts health and stamina. |
| `Crumbed_Saltwater_Fillet` | Crumbed Saltwater Fillet | 10 | 0.5 kg | A crispy and savory dish made by coating tender fillets of fish in breadcrumbs and frying until golden brown. |
| `Cooked_Soy_Bean` | Crunchy Soy Bean | 10 | 0.5 kg | Filling and healthy. |
| `Food_Animal_Feed_Squash` | Desert Animal Feed | 100 | 0.5 kg | A feed that will help animals survive desert environments. |
| `Dried_Avocado` | Dried Avocado | 20 | 0.1 kg | A snack with a chewy texture and concentrated flavor |
| `Dried_Banana` | Dried Banana Chips | 10 | 0.15 kg | Thinly sliced banana dehydrated for long-term storage and easy transport. |
| `Fatty_Tbone_Dried` | Dried Fatty T-Bone | 20 | 0.5 kg | A large, fatty piece of dried meat |
| `Dried_Fish_Chunks` | Dried Fish Chunks | 10 | 0.25 kg | Hard, dehydrated chunks of cured fish prepared for maximum shelf life in the field. |
| `Dried_Freshwater_Fillet` | Dried Freshwater Fillet | 10 | 0.25 kg | A savory snack made by drying and preserving tender fillets of freshwater fish. |
| `Gamey_Meat_Dried` | Dried Gamey Meat | 20 | 0.25 kg | A plain piece of dried meat |
| `Giant_Steak_Dried` | Dried Giant Steak | 20 | 1 kg | A large dried piece of meat |
| `Dried_Kiwifruit` | Dried Kiwifruit Chips | 20 | 0.02 kg | Sliced and dried kiwifruit, good for a quick snack. |
| `Dried_Rhubarb` | Dried Rhubarb | 20 | 0.1 kg | A healthy snack with a rather tart flavor. |
| `Dried_Saltwater_Fillet` | Dried Saltwater Fillet | 10 | 0.25 kg | A flavorful snack made by drying and preserving tender fillets of saltwater fish. |
| `Soft_Meat_Dried` | Dried Soft Meat | 20 | 0.2 kg | A plain piece of dried meat |
| `Stringy_Meat_Dried` | Dried Stringy Meat | 20 | 0.25 kg | A plain piece of dried meat |
| `Dried_Tomato` | Dried Tomato | 20 | 0.1 kg | A snack with an intense sweet and savory flavor |
| `White_Meat_Dried` | Dried White Meat | 20 | 0.2 kg | A plain piece of dried meat |
| `Egg` | Egg | 100 | 0.25 kg | A fresh egg, can be cooked in all manner of ways. |
| `Food_Animal_Feed_Corn` | Endurance Animal Feed | 100 | 0.5 kg | A feed that promotes long distance travel. |
| `Energy_Bar` | Energy Bar | 10 | 0.5 kg | A quickly made snack out of natural ingrediants. |
| `Fish_And_Chips` | Fish and Chips | 10 | 0.15 kg | Crispy battered fish served alongside deep-fried root slices. |
| `Fish_Chowder` | Fish Chowder | 10 | 0.15 kg | A thick, steaming stew of flaky fish meat simmered in rich broth. |
| `Fish_Chunk_Stew` | Fish Chunk Stew | 10 | 0.15 kg | A hearty and flavorful soup made with tender chunks of fish and vegetables in a rich and savory broth. |
| `Fish_Chunks` | Fish Chunks | 20 | 0.05 kg | A pile of roughly diced fish. |
| `Food_Fish_Dish` | Fish curry | 10 | 0.5 kg | A simple curry with a large health boost. |
| `Fish_Fillet_Pie` | Fish Pie | 10 | 0.5 kg | A comforting and hearty dish made with a creamy filling of mixed fish and vegetables. |
| `Food_Flatbread` | Flatbread | 100 | 0.03 kg | Longlasting and healthful. |
| `Paste_Food_Consumption` | Food Consumption Paste | 100 | 0.01 kg | An organic confection that arrests hunger for a limited time. |
| `French_Onion_Soup` | French Onion Soup | 10 | 0.2 kg | A hearty broth topped with onions. |
| `Freshwater_Fillet_Curry` | Freshwater Fillet Curry | 10 | 0.3 kg | A spicy and aromatic dish made with tender pieces of fish cooked in a rich and creamy sauce with a blend of herbs and spices. |
| `Freshwater_Fish_Fillet` | Freshwater Fish Fillet | 25 | 0.25 kg | A neatly trimmed fillet ready for cooking. |
| `Freshwater_Tartare` | Freshwater Tartare | 10 | 0.15 kg | Finely minced raw freshwater fish tossed with gathered planetary herbs. |
| `Fried_Chicken` | Fried Chicken | 10 | 0.5 kg | Battered and fried to perfection. |
| `Fried_Chunky_Vegetables` | Fried Chunky Vegetables | 10 | 0.5 kg | These veges are deep-fried until crispy and golden. |
| `Cooked_Eggs` | Fried Eggs | 10 | 0.5 kg | A fresh egg fried just right. |
| `Fried_Fish_Chunks` | Fried Fish Chunks | 10 | 0.1 kg | An easy snack for the hungry prospector who's short on time. |
| `Cooked_Tomato` | Fried Tomato | 10 | 0.5 kg | A hearty vegetable that improves health regeneration. |
| `Frozen_Banana` | Frozen Banana | 10 | 0.15 kg | A preserved banana frozen into a sweet treat. |
| `Fruit_Muffin` | Fruit Muffin | 10 | 0.5 kg | The perfect breakfast snack. |
| `Food_Fruit_Pie` | Fruit Pie | 10 | 0.5 kg | Watermelon plus berries and pastry creates a passable, stamina boosting pie. |
| `Food_Fruit_Salad` | Fruit Salad | 10 | 0.5 kg | An all-natural, surprisingly delicious melon-berry mix, boosts stamina and health. |
| `Fruit_Snack_Pack` | Fruit Snack Pack | 25 | 0.5 kg | A fresh fruit snack pack, good for long trips. |
| `Fur_Stack` | Fur Stack | 1 | 12.5 kg | A neatly rolled stack containing 200 Fur. 'CONSUME' to open bundle. |
| `Ape_Tonic` | Garganutan Frenzy Tonic | 10 | 0.25 kg | A tonic that sends one into a frenzy ready to engage in fist to fist combat. |
| `Garlic` | Garlic | 100 | 0.25 kg | A pungent bulb used to elevate savoury dishes. |
| `Garlic_Bread` | Garlic Bread | 10 | 0.2 kg | Toasted bread dripping with garlic and butter. |
| `Garlic_Butter` | Garlic Butter | 10 | 0.15 kg | Creamy butter infused with garlic's bold flavour. |
| `Garlic_Pizza` | Garlic Pizza | 10 | 0.25 kg | A simple, aromatic pizza topped with garlic. |
| `Glazed_Carrots` | Glazed Carrots | 10 | 0.15 kg | Sweet, tender carrots coated in a glossy glaze. |
| `Smoked_Gamey_Meat` | Gorse Smoked Gamey Meat | 20 | 0.25 kg | A piece of smoked meat. |
| `Fertility_Serum_Tundra_Monkey` | Gribbler Fertility Serum | 10 | 0.05 kg | Primes a Male Gribbler for mating. Once primed, will seek out and fertilize a nearby Female Gribbler. |
| `Grilled_Freshwater_Fish` | Grilled Freshwater Fillet | 20 | 0.05 kg | Recently filleted fish grilled over an open fire. |
| `Cooked_Pumpkin` | Grilled Pumpkin | 10 | 0.5 kg | Lightly charred, fairly delicious. |
| `Grilled_Saltwater_Fish` | Grilled Saltwater Fillet | 20 | 0.05 kg | Recently filleted fish grilled over an open fire. |
| `Gruel` | Gruel | 100 | 0.01 kg | Will satisfy your hunger, but not your taste buds. |
| `Paste_Health_Buff` | Health Buff Paste | 100 | 0.01 kg | An organic preparation that temporarily increases health. |
| `Health_Remedy` | Health Recovery Concoction | 10 | 0.25 kg | Providing a small amount of health recovery. |
| `Health_Elixir` | Health Recovery Elixir | 10 | 0.5 kg | Providing a huge amount of health recovery. |
| `Health_Enhancement_Tonic` | Health Recovery Tonic | 10 | 0.25 kg | Providing a decent amount of health recovery. |
| `Paste_Health_Regen` | Health Regeneration Paste | 100 | 0.01 kg | A herbal confection that speeds healing. |
| `Paste_Health_Restore` | Health Restoration Paste | 100 | 0.01 kg | An organic fusion that restores health. |
| `Food_Hearty_Salad` | Hearty Salad | 10 | 0.5 kg | Gives a boost to health and stamina. |
| `Honey` | Honey | 50 | 0.5 kg | Freshly processed Honey, ready to eat or add to your food. |
| `Honey_Pastry` | Honey Glazed Pastry | 20 | 0.5 kg | A baked good generously drizzled with honey. |
| `Honey_Mead` | Honey Mead | 20 | 0.5 kg | Delicious Honey Mead, a refreshing treat. |
| `Smoked_Bacon` | Honey Smoked Bacon | 25 | 0.5 kg | Delightfully smoked bacon infused with honey. |
| `Honeycomb` | Honeycomb | 25 | 1 kg | A raw source of food that can be processed into Honey and Beeswax using a Mortar and Pestle, or Beehive Extractor. |
| `Food_Honey_Bar` | Honeycomb Bar | 25 | 0.2 kg | A sweet and tasty snack for your travels. |
| `Glass_Jar_Honey` | Jarred Honey | 20 | 0.5 kg | A handy way to store your honey. |
| `Kiwi_Fruit` | Kiwifruit | 100 | 0.05 kg | Sweet and Refreshing and a little bit Tangy. |
| `Kiwifruit_Jam` | Kiwifruit Jam | 20 | 0.5 kg | Tangy Jam made from Kiwifuit. |
| `Kiwifruit_Sorbet` | Kiwifruit Sorbet | 5 | 0.75 kg | A delicious frozen dessert made from local ingredients. |
| `Kumara` | Kumara | 100 | 0.1 kg | A sweet potato, typically with red skin and yellow or orange flesh. |
| `Enzyme_Elixir` | Luriform Serum | 10 | 0.5 kg | When used Aggressive Enzyme-Enhanced Creatures will be drawn to you. |
| `Coconut_mature` | Mature Coconut | 10 | 0.8 kg | Maturity diminishes liquid content, but offers more satisfying flesh. |
| `Food_Meat_Pie` | Meat Pie | 10 | 0.5 kg | A rustic pie that delivers a big health boost. |
| `Smoked_Giant_Steak` | Melon Smoked Giant Steak | 20 | 1 kg | A large steak, smoked and infused with a sweet watermelon flavor. |
| `Mixed_Berries` | Mixed Berries | 10 | 0.5 kg | A tasty combination of berries to keep you going. |
| `Fertility_Serum_Moa` | Moa Fertility Serum | 10 | 0.05 kg | Primes a Male Moa for mating. Once primed, will seek out and fertilize a nearby Female Moa. |
| `Food_Animal_Feed_Mushroom` | Mountaineering Animal Feed | 100 | 0.5 kg | A feed that promotes rough terrain and rocky traversal. |
| `Mushroom` | Mushroom | 100 | 0.1 kg | A nutritious fungus, can be eaten raw, but best fried. |
| `Mushroom_Omlette` | Mushroom Omlette | 10 | 0.5 kg | Fried egg with a generous helping of mushrooms. |
| `Food_Mushroom_Soup` | Mushroom Soup | 10 | 0.5 kg | A passable impression of a classic dish. |
| `Food_Animal_Feed_High_Quality` | Omni Animal Feed | 25 | 0.05 kg | Created in the Ranching Station. When fed to animals, increases food effectiveness and provides all-round bonuses. |
| `Onion` | Onion | 100 | 0.15 kg | A versatile vegetable that enhances the flavour of most dishes. |
| `Onion_Rings` | Onion Rings | 10 | 0.1 kg | Crispy fried rings that make for a comforting snack. |
| `Onion_Souffle` | Onion Souffle | 10 | 0.2 kg | A delicate dish with a surprisingly savoury kick. |
| `Oxite` | Oxite | 50 | 0.4 kg | Can be refined into breathable oxygen. |
| `Paste_Oxygen_Buff` | Oxygen Buff Paste | 100 | 0.01 kg | A natural concoction that increases available oxygen. |
| `Paste_Oxygen_Consumption` | Oxygen Consumption Paste | 100 | 0.01 kg | A natural beta blocker. |
| `Paste_Oxygen_Restore` | Oxygen Restoration Paste | 100 | 0.01 kg | An organic co-factor that rapidly restores oxygen. |
| `Pastry` | Pastry | 10 | 0.5 kg | A simple but satisfying shortcrust pastry. |
| `Pavlova` | Pavlova | 5 | 0.25 kg | A light, fluffy and tasty dessert. |
| `Pickled_Avocado` | Pickled Avocado | 20 | 0.5 kg | Avocado that has been marinated resulting in a tangy and slightly sour flavor. |
| `Food_Pickled_Carrot` | Pickled Carrot | 20 | 0.5 kg | An acquired taste, boosts stamina. |
| `Pickled_Eggs` | Pickled Eggs | 20 | 0.5 kg | Boiled Eggs preseved in a pickling solution, to be consumed at a later date. |
| `Pickled_Freshwater_Fillet` | Pickled Freshwater Fillet | 20 | 0.5 kg | A tangy dish made by preserving tender fillets of freshwater fish in a flavorful mixture. |
| `Pickled_Saltwater_Fillet` | Pickled Saltwater Fillet | 20 | 0.5 kg | Ocean fish fillets preserved in a salty brine. |
| `Food_Pickled_Tomato` | Pickled Tomato | 20 | 0.5 kg | Increases stamina, health regeneration, and shared XP. |
| `Fertility_Serum_Pig` | Pig Fertility Serum | 10 | 0.05 kg | Primes a Male Pig for mating. Once primed, will seek out and fertilize a nearby Female Pig. |
| `Smoked_Meat_Generic` | Plain Jerky | 10 | 0.25 kg | A piece of plain jerky. |
| `Potato` | Potato | 100 | 0.3 kg | A starchy tuber that makes up the base of many meals. |
| `Food_Potato_Carrot_Fries` | Potato and Carrot Fries | 10 | 0.5 kg | Delivers a wide range of health benefits. |
| `Food_Potato_Bread` | Potato Bread | 10 | 0.5 kg | Improves stamina and keeps you fuller for longer. |
| `PricklyPear` | Prickly Pear | 100 | 0.25 kg | A cactus fruit with vibrant colour and mild sweetness. |
| `PricklyPear_Jelly` | Prickly Pear Jelly | 10 | 0.1 kg | A sweet treat made from cactus fruit pulp. |
| `PricklyPear_Margarita` | Prickly Pear Margarita | 10 | 0.1 kg | A refreshing beverage with a tart twist. |
| `PricklyPear_Muffins` | Prickly Pear Muffins | 10 | 0.2 kg | Moist, fruity muffins baked with delightful flavours. |
| `Pumpkin` | Pumpkin | 20 | 0.5 kg | A deep yellow squash cultivar. |
| `Food_Pumpkin_Bread` | Pumpkin Bread | 10 | 0.5 kg | A noticeably yellow loaf that significantly increases endurance. |
| `Pumpkin_Pie` | Pumpkin Pie | 10 | 0.3 kg | A spiced dessert baked with a golden crust. |
| `Fertility_Serum_Sheep` | Ram Fertility Serum | 10 | 0.05 kg | Primes a Ram for mating. Once primed, will seek out and fertilize a nearby Sheep. |
| `Fertility_Serum_Raptor` | Raptor Fertility Serum | 10 | 0.05 kg | Primes a Male Raptor for mating. Once primed, will seek out and fertilize a nearby Female Raptor. |
| `Raw_Bacon` | Raw Bacon | 50 | 0.1 kg | Dropped By Boars |
| `Raw_Chicken` | Raw Chicken | 5 | 1 kg | Raw Chicken meat harvested from a once cryogenically frozen chicken. |
| `Fatty_Tbone` | Raw Fatty T-Bone | 20 | 0.5 kg | The largest of steaks can typically only be found in the largest of creatures |
| `Raw_Fish` | Raw Fish | 20 | 0.05 kg | Will nourish, but better if cooked. |
| `Gamey_Meat` | Raw Gamey Meat | 20 | 0.25 kg | Raw gamey meat, typically found amongst the more passive wildlife |
| `Giant_Steak` | Raw Giant Steak | 20 | 1 kg | A giant steak from the belly of only the largest creatures. |
| `DebugViking` | Raw Meat | 20 | 0.05 kg | Meat from a recently killed animal, worth cooking first. |
| `Raw_Meat` | Raw Meat | 20 | 0.05 kg | Meat from a recently killed animal, worth cooking first. |
| `Soft_Meat` | Raw Soft Meat | 20 | 0.2 kg | A soft, supple meat |
| `Stringy_Meat` | Raw Stringy Meat | 20 | 0.25 kg | Stringy meat, typically found in fast, predatory creatures |
| `White_Meat` | Raw White Meat | 20 | 0.2 kg | A small cut of white meat |
| `Rhubarb` | Rhubarb | 100 | 0.1 kg | A tart and tangy vegetable with large green leaves and pink or red stalks. |
| `Rhubarb_Stew` | Rhubarb Stew | 10 | 0.5 kg | A sweet and tangy snack. |
| `Coconut_mid` | Ripe Coconut | 10 | 0.8 kg | A balance of light sustenance and moderate hydration, in a fibrous shell. |
| `Roast_Chicken` | Roast Chicken | 10 | 0.5 kg | A slow roasted chicken, smells delicious. |
| `Cooked_Squash` | Roast Squash | 10 | 0.5 kg | Like roast pumpkin, boasting a similar flavor and most of the same effects. |
| `Food_Roasted_Vegetables` | Roast Vegetables | 10 | 0.5 kg | A melange of cooked vegetables, provides a serious stamina boost. |
| `Cooked_Banana` | Roasted Banana | 10 | 0.15 kg | A banana cooked over open heat, concentrating its sugars into a warm, filling snack. |
| `Fertility_Serum_Chicken` | Rooster Fertility Serum | 10 | 0.05 kg | Primes a Rooster for mating. Once primed, will seek out and fertilize a nearby Chicken. |
| `Saltwater_Fillet_Sashimi` | Saltwater Fillet Sashimi | 10 | 0.3 kg | A delicacy consisting of raw, thinly sliced saltwater fish. |
| `Saltwater_Fish_Fillet` | Saltwater Fish Fillet | 25 | 0.25 kg | A neatly trimmed fillet ready for cooking. |
| `Cooked_Rhubarb` | Sauteed Rhubarb | 10 | 0.5 kg | This snack is lightly cooked in a pan with sugar or honey |
| `Savory_Roll` | Savory Roll | 10 | 0.5 kg | A hearty pastry baked to perfection. |
| `Scrambled_Eggs` | Scrambled Eggs | 10 | 0.5 kg | A portion of gently cooked whisked eggs spread on lightly toasted bread. |
| `Cooked_Mushroom` | Seared Mushroom | 10 | 0.5 kg | Lightly fried fungus. |
| `Food_Animal_Feed` | Seed Animal Feed | 100 | 0.05 kg | Nutritionally dense animal feed. |
| `Food_Animal_Feed_CarryWeight` | Seed Animal Feed | 100 | 0.05 kg | Nutritionally dense animal feed. |
| `Food_Animal_Feed_Speed` | Seed Animal Feed | 100 | 0.05 kg | Nutritionally dense animal feed. |
| `Food_Seed_Bread` | Seed Bread | 20 | 0.5 kg | Healthy, wholemeal seed bread. |
| `Food_Seed_Cracker` | Seed Cracker | 100 | 0.05 kg | A very dense crunchy snack. |
| `Food_Shepherds_Pie` | Shepherd's Pie | 10 | 0.5 kg | An all rounder, this will keep you going. |
| `Shepherds_Roll` | Shepherd's Roll | 10 | 0.5 kg | A savory pastry baked until golden. |
| `Animal_Silage` | Silage | 50 | 0.05 kg | Long-life, fermented animal feed. Simple but Convenient. |
| `Fertility_Serum_Orka` | Skulk Fertility Serum | 10 | 0.05 kg | Primes a Male Skulk for mating. Once primed, will seek out and fertilize a nearby Female Skulk. |
| `Fertility_Serum_Slinker` | Slinker Fertility Serum | 10 | 0.05 kg | Primes a Male Slinker for mating. Once primed, will seek out and fertilize a nearby Female Slinker. |
| `Smashed_Avocado` | Smashed Avocado Toast | 10 | 0.5 kg | A generous helping of smashed avocado spread on lightly toasted bread. |
| `Smoked_Fillet_Sandwich` | Smoked Fillet Sandwich | 10 | 0.25 kg | Flaky smoked fish layered between thick slices of baked bread. |
| `Smoked_Garlic` | Smoked Garlic | 10 | 0.15 kg | Garlic cured with smoke for a deep, earthy taste. |
| `Bean` | Soy Bean | 100 | 0.03 kg | Close to the perfect food source. |
| `Food_Fried_Soy_Beans` | Soy Bean Stir-fry | 10 | 0.5 kg | Boosts health, lifts stamina, enhances self-satisfaction. |
| `Spoiled_Meat` | Spoiled Meat | 100 | 0.05 kg | Animal flesh, considerably past its best-by date. |
| `Spoiled_Plants` | Spoiled Plants | 100 | 0.03 kg | This produce is certainly past its best |
| `Sponge` | Sponge | 1 | 0.1 kg | A useful herbal ingredient, and holds a small amount of water. |
| `Food_Animal_Feed_Carrot` | Sprinters Animal Feed | 100 | 0.5 kg | A feed that promotes short and fast travel. |
| `Squash` | Squash | 100 | 0.1 kg | An edible herbaceous vine fruit. |
| `Animal_Gruel_Rotten` | Stale Animal Gruel | 25 | 0.05 kg | The bare minimum in terms of nutrition. |
| `Paste_Stamina_Buff` | Stamina Buff Paste | 100 | 0.01 kg | A herbal concoction, temporarily increasing stamina. |
| `Paste_Stamina_Consumption` | Stamina Consumption Paste | 100 | 0.01 kg | A biotic compound that slows stamina loss temporarily. |
| `Stamina_Enhancement_Tonic` | Stamina Enhancement Tonic | 10 | 0.25 kg | Providing a large amount of stamina and boosting maximum stamina and stamina regen for a short time. |
| `Paste_Stamina_Regen` | Stamina Regeneration Paste | 100 | 0.01 kg | An organic stimulant that accelerates stamina recovery. |
| `Paste_Stamina_Restore` | Stamina Restoration Paste | 100 | 0.01 kg | A natural stimulant that restores lost stamina. |
| `Cooked_Fish` | Steamed Fish | 20 | 0.05 kg | Nourishing, high in protein. |
| `Food_Meat_Stew` | Stew | 10 | 0.5 kg | A rich, nourishing casserole. |
| `Strawberries_And_Cream` | Strawberries & Cream | 10 | 0.25 kg | Fresh Cream and Strawberries existing in perfect harmony. |
| `Strawberry` | Strawberry | 100 | 0.1 kg | A sweet and juicy fruit with a bright red color. |
| `Strawberry_Candy` | Strawberry Hard Candy | 50 | 0.01 kg | A small candy perfect for quick bursts of energy. |
| `Strawberry_Jam` | Strawberry Jam | 20 | 0.5 kg | A sweet and fruity spread. |
| `Strength_Enhancement_Tonic` | Strength Enhancement Tonic | 10 | 0.25 kg | Provides a large boost to melee damage, throwing speed and physical resistance, for a short time. |
| `Smoked_Stringy_Meat` | Stringy Jerky | 20 | 0.25 kg | A piece of tough jerky. |
| `Stuffed_Avocado` | Stuffed Avocado | 10 | 0.5 kg | This avocado has been halved and filled with a savory mixture. |
| `Food_Animal_Feed_Bean` | Survival Animal Feed | 100 | 0.5 kg | A feed that promotes defence and survival. |
| `Dressing_Kit` | Survival Kit | 10 | 1 kg | Heals basic wounds, deep wounds, frostbite and heatstroke. |
| `Sustenence_Enhancement_Tonic` | Sustenance Enhancement Tonic | 10 | 0.25 kg | Providing a large amount of food, water and oxygen, and reducing their consumption for a short time. |
| `Food_Corn_Soup` | Sweetcorn Soup | 10 | 0.5 kg | A classic dish, even without shredded chicken. |
| `Smoked_Freshwater_Fillet` | Tea Smoked Freshwater Fillet | 10 | 0.25 kg | A savory snack made by smoking and preserving tender fillets of freshwater fish. |
| `Tomato` | Tomato | 100 | 0.3 kg | A staple in many diets that can be eaten raw or cooked. |
| `Egg_Salad` | Tomato & Egg Bowl | 10 | 0.5 kg | Considered a delicacy back on earth. |
| `Food_Tomato_Soup` | Tomato Soup | 10 | 0.5 kg | Boosts stamina and health regeneration. |
| `Mission_Tomato` | Transgenic Tomato | 100 | 0.3 kg | A tomato spliced with the genes of a goat for surviving harsh climates. |
| `Trophy_Fish_Feast` | Trophy Fish Feast | 10 | 0.5 kg | A decadent meal fit for celebrating a successful mission. |
| `Truffle` | Truffle | 100 | 0.1 kg | A rare fungus prized for its strong aroma and flavour. |
| `Truffle_Focaccia` | Truffle Focaccia | 10 | 0.1 kg | A soft, savoury bread laced with truffle flavour. |
| `Truffle_Fries` | Truffle Fries | 10 | 0.15 kg | Crispy golden fries drizzled with earthy truffle flavour. |
| `Truffle_Pasta` | Truffle Pasta | 10 | 0.3 kg | Rich pasta enhanced with the depth of truffle. |
| `Truffle_Vodka` | Truffle Spiced Vodka | 10 | 0.1 kg | Vodka infused with earthy truffle essence. |
| `Fertility_Serum_Tusker` | Tusker Fertility Serum | 10 | 0.05 kg | Primes a Male Tusker for mating. Once primed, will seek out and fertilize a nearby Female Tusker. |
| `Fertility_Serum_SwampBird` | Ubis Fertility Serum | 10 | 0.05 kg | Primes a Male Ubis for mating. Once primed, will seek out and fertilize a nearby Female Ubis. |
| `Food_Vegetable_Pie` | Vegetable Pie | 10 | 0.5 kg | Warm, health-giving, stamina-boosting - virtue in every pie. |
| `Vegetable_Roll` | Vegetable Roll | 10 | 0.5 kg | An easy choice packed with veges. |
| `Vitamins` | Vitamins | 20 | 0.5 kg | Provides resistance to many of the afflictions on Icarus. |
| `Vodka` | Vodka | 10 | 0.1 kg | A clear spirit that packs a sharp, clean bite. |
| `Food_Animal_Feed_Potato` | Volcanic Animal Feed | 100 | 0.5 kg | A feed that will help animals survive volcanic environments. |
| `Paste_Water_Consumption` | Water Consumption Paste | 100 | 0.01 kg | A natural preparation, temporarily reducing the body's need for water. |
| `Purification_Pill` | Water Treatment Pill | 10 | 0.01 kg | Will remove the risk of Dysentery from Tainted / Rain water. Removes any flavour effects. To use, Craft the 'Cool Water' recipe on your character with this tablet and a non-pure water source in your inventory. |
| `Watermelon` | Watermelon | 20 | 0.5 kg | Mainly water and sugar. |
| `Watermelon_Lollypop` | Watermelon Lollypop | 50 | 0.01 kg | A watermelon flavoured lollypop, perfect for quick bursts of energy. |
| `Smoked_White_Meat` | White Jerky | 20 | 0.05 kg | A piece of white meat jerky. |
| `Berry` | Wild Berry | 100 | 0.01 kg | Berries will satisfy hunger, hydrate slightly, and extend endurance, but not for long. |
| `Food_Wild_Salad` | Wild Salad | 10 | 0.5 kg | Mixed pieces of squash and pumpkin at room temperature. |
| `Wine` | Wine | 12 | 0.5 kg | One of humanity's oldest inventions. |
| `Fertility_Serum_Wolf` | Wolf Fertility Serum | 10 | 0.05 kg | Primes a Male Wolf for mating. Once primed, will seek out and fertilize a nearby Female Wolf. Applies to Wolves found in both Forest and Arctic biomes. |
| `Fertility_Serum_Mammoth_Arctic` | Woolly Mammoth Fertility Serum | 10 | 0.05 kg | Primes a Male Woolly Mammoth for mating. Once primed, will seek out and fertilize a nearby Female Woolly Mammoth. |
| `Coconut_young` | Young Coconut | 10 | 0.8 kg | Mostly water, young coconuts will quench thirst but won't do much for hunger. |

## Resources & Materials

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Shotgun_Casing` | 12-Gauge Casing | 200 | 0.01 kg | An empty shotgun shell that can be used to create all types of shotgun ammo. |
| `Acidic_Glands` | Acidic Glands | 50 | 0.25 kg | A diseased specimen that can be cleaned to gain animal fat. Toxic to humans, this will damage you when carried. |
| `Lithium_Refined` | Active Lithium | 50 | 0.1 kg | Refined Lithium that is ready to be used in the creation of batteries and electrical components. |
| `Advanced_Alteration_Bench` | Advanced Alteration Bench | 1 | 20 kg | A bench with a 3d printer to create any attachment. Allows faster altering of items than the basic Alteration Bench. |
| `Advanced_Aquarium` | Advanced Aquarium | 1 | 2.5 kg | A very fancy fish tank for keeping your favorite finned friends around, must be connected to both power and water. |
| `Armour_Stand_T4` | Advanced Armor Stand | 1 | 15 kg | A stylish display case for your armor, which when powered, will slowly repair stored armor pieces |
| `Battery_Shelf_T4` | Advanced Battery Rack | 1 | 60 kg | A rack of high-capacity batteries that can supply power to your network. |
| `Spawn_Blocker_T3` | Advanced Creature Deterrent | 1 | 8 kg | A handy item that creates a zone of protection, reducing the likelihood of creatures within its large radius. Requires Biofuel. |
| `Masonry_Bench_T3` | Advanced Masonry Bench | 1 | 25 kg | A manual workspace for detailed stonework and crafting. |
| `Mission_Aerosol_Emitter` | Aerosol Emitter | 1 | 5 kg | A device for emitting an aerosol solution. |
| `Aluminium` | Aluminium Ingot | 20 | 0.25 kg | A lightweight and easily milled ingot of aluminium. |
| `Bauxite` | Aluminium Ore | 100 | 0.4 kg | Sedimentary bauxite with a high aluminium content. |
| `Aluminium_Screw` | Aluminium Screw | 100 | 0.02 kg | Reinforced Aluminium fastener. |
| `Ammo_Casing` | Ammo Casing | 200 | 0.01 kg | A rough iron ammo casing that can be used to create all types of ammo. |
| `Animal_Fat` | Animal Fat | 10 | 0.5 kg | The next best thing to butter. |
| `Mission_Animal_Tracker` | Animal Tracker | 1 | 10 kg | A tracker used to locate tagged animals. |
| `Aquarium` | Aquarium | 1 | 1 kg | A handy fish tank for keeping your favorite finned friends around, powered by biofuel. |
| `Polarbear_Pelt` | Arctic Pelt | 50 | 0.5 kg | A fur hide from the largest known carnivore on two planets. |
| `Gold_Chandelier` | Art Deco Chandelier | 1 | 5 kg | A gilded chandelier that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Fireplace` | Art Deco Fireplace | 1 | 5 kg | A gilded fireplace that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Standing_Lamp` | Art Deco Floor Lamp | 1 | 5 kg | A gilded lamp that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Wall_Light` | Art Deco Wall Light | 1 | 5 kg | A gilded light that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Turret_Flamethrower` | Auto-Turret: Flamethrower | 1 | 20 kg | A modified turret which fires a steady stream of flame at nearby enemies. |
| `Turret_Pistol` | Auto-Turret: Pistol | 1 | 20 kg | A turret that uses pistol ammunition to defend its surroundings. Fires a steady shots at a medium range. Power consumption reduced when idle. |
| `Turret_Rifle_Precision` | Auto-Turret: Rifle | 1 | 25 kg | A turret that uses rifle ammunition to defend its surroundings. Fires slowly, at long range. Power consumption reduced when idle. |
| `Battery_Shelf_T3` | Basic Battery Rack | 1 | 15 kg | A rack of batteries that can supply power to your network. |
| `Basic_Fertilizer` | Basic Fertilizer | 20 | 2 kg | Provides a small bonus to growth speed and crop yield |
| `Basic_Wall_Light` | Basic Wall Light | 1 | 1 kg | A wall-mounted lamp, providing wide illumination, needing power. |
| `CaveLight` | Battery Cavelight | 1 | 2 kg | Provides a temporary light for cave exploration for marking a path. Can be recharged in a Charging Station or with a Powerbank. |
| `CaveSpotLight` | Battery Spotlight | 1 | 5 kg | Provides a strong temporary light for keeping things lit at night. Can be recharged in a Charging Station or with a Powerbank. |
| `Beehive` | Beehive | 1 | 5 kg | A beehive that can be used to start your beekeeping journey. |
| `Glass_Bottle_Beer` | Beer Bottle | 12 | 0.5 kg | A small, empty glass bottle. |
| `Beeswax` | Beeswax | 50 | 0.25 kg | Freshly processed Beeswax, ready for use. |
| `T3_Cleaning_Device` | Biofuel Bio-Cleaner | 1 | 2.5 kg | Cleans Volatile Exotics and processes select boss material into biomass for use in the orbital Biolab. |
| `Composter` | Biofuel Composter | 1 | 30 kg | Rapidly decomposes organic matter into biofuel, which is collected by adding a biofuel can. Can be connected to a water network for increased processing speed. |
| `Deep_Mining_Drill_Biofuel` | Biofuel Deep-Mining Drill | 1 | 10 kg | A biofuel-powered drill capable of mining ore trapped deep under the surface. |
| `Faction_Mission_Drill` | Biofuel Drill | 1 | 2 kg | A portable, heavy duty boring rig powered by biofuel. |
| `Gas_Fireplace` | Biofuel Fireplace | 1 | 30 kg | A biofuel powered fireplace, suitable for both basic cooking and heating. |
| `Kit_Generator` | Biofuel Generator | 1 | 40 kg | An efficient, if basic biofuel-driven electric generator. |
| `Mission_Generator_NoDestroy` | Biofuel Generator | 1 | 40 kg | An efficient, if basic biofuel-driven electric generator. |
| `Metal_Oxite_Dissolver` | Biofuel Oxite Dissolver | 1 | 8 kg | A faster and more efficient, biofuel-powered oxidizer with greater storage. |
| `Kitchen_Stove` | Biofuel Stove | 1 | 20 kg | An efficient, biofuel-powered cooking unit. |
| `Biofuel_Water_Pump` | Biofuel Water Pump | 1 | 20 kg | A small, but powerful axial-flow pump useful for creating water networks. |
| `Black_Fur` | Black Wolf Fur | 25 | 1 kg | A patch of fur taken after battle with a fearsome creature. |
| `Black_Wolf_Tooth` | Black Wolf Tooth | 20 | 0.05 kg | A razor sharp canine pulled from the mouth of a beast. |
| `Enemy_Turret_Flamethrower` | Blackmarket Auto-Turret: Flamethrower | 1 | 20 kg | A modified turret which fires a steady stream of flame at nearby enemies. |
| `Enemy_Turret_Pistol` | Blackmarket Auto-Turret: Pistol | 1 | 20 kg | A turret that fires on anyone not registered to the system, fires pistol ammo. |
| `Bone` | Bone | 100 | 0.01 kg | Useful for crafting basic tools and weapons. |
| `Dough_Bread` | Bread Dough | 50 | 0.05 kg | Makes bread, just add to a fire. |
| `Brutalist_Lamp` | Brutalist Lamp | 1 | 1 kg | A robust lamp crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Lamp_Square` | Brutalist Square Lamp | 1 | 1 kg | A robust lamp crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Basic_Ceiling_Light` | Bunker Light | 10 | 0.75 kg | A bunker-style lamp, providing wide illumination, needing power. |
| `Butter` | Butter | 20 | 0.05 kg | A block of butter. |
| `Single_Ceiling_Light` | Caged Light | 10 | 0.5 kg | A simple caged light. |
| `Campfire` | Campfire | 1 | 10 kg | A place to cook food and fend the cold away. |
| `Carbon_Fiber` | Carbon Fiber | 20 | 0.25 kg | A lightweight, flexible construction material with high tensile strength. |
| `Carbon_Paste` | Carbon Paste | 20 | 0.25 kg | A carbon-based admixture used in advanced constructions. |
| `Carved_Desk_Lamp` | Carved Wood Desk Lamp | 1 | 1 kg | A finely crafted lamp. |
| `Cement_Mixer` | Cement Mixer | 1 | 2 kg | Craft concrete construction elements. |
| `Charcoal` | Charcoal | 500 | 0.1 kg | Abundant after forest fires. |
| `Charging_Device` | Charging Station | 1 | 10 kg | Charges basic battery powered devices when they are placed inside. |
| `Chemistry_Bench` | Chemistry Bench | 1 | 20 kg | A rough but effective laboratory. |
| `Clay` | Clay | 100 | 0.25 kg | A mouldable, fine-grained material that can be baked into bricks. |
| `Clay_Brick` | Clay Brick | 100 | 0.3 kg | A solid and reliable tool for building strong structures. |
| `Coal_Ore` | Coal Ore | 100 | 0.5 kg | A readily combustible, energy dense ore. |
| `Cocoa` | Cocoa | 100 | 0.1 kg | Fruit of the cocoa tree. |
| `Coffee` | Coffee Bean | 100 | 0.1 kg | Seed of the coffee plant. |
| `Cold_Steel_Ingot` | Cold Steel Ingot | 20 | 0.4 kg | Formed by melding a Steel Ingot with Super Cooled Ice. |
| `Composite_Paste` | Composite Paste | 20 | 0.25 kg | A high grade ferro-organic precursor. |
| `Composites` | Composites | 20 | 0.25 kg | An extremely strong, light and endurant construction material. |
| `Compounds` | Compounds | 100 | 0.1 kg | Reactive fluids and reagents for use in adhesives, solvents and acids. |
| `Concrete_Furnace_V2` | Concrete Furnace | 1 | 40 kg | An insulated, high-temperature furnace for smelting a wide range of materials including steel. |
| `Kit_Concrete_Furnace` | Concrete Furnace | 1 | 40 kg | An insulated, high-temperature furnace for smelting a wide range of materials including steel. |
| `Concrete_Mix` | Concrete Mix | 100 | 0.15 kg | A rudimentary, but serviceable concrete analogue. |
| `Condensed_Enzymes` | Condensed Enzymes | 100 | 0.2 kg | Condensed Enzymes Extracted from an Enzyme Geyser |
| `Refined_Copper` | Copper Ingot | 20 | 0.25 kg | A pure ingot of copper, humanity's first metal. |
| `Copper_Ore` | Copper Ore | 50 | 0.4 kg | Low grade copper ore, can be refined into pure ingots. |
| `Copper_Wire` | Copper Wire | 200 | 0.03 kg | This wire can be used in Electrical Circuits |
| `Cream` | Cream | 50 | 0.05 kg | Fresh cream, cannot be eaten on its own. |
| `Oil_Power_Generator` | Crude Oil Generator | 1 | 40 kg | A combustion-driven generator that converts crude oil into reliable electrical output. |
| `Crude_Oil_Refiner` | Crude Oil Refiner | 1 | 10 kg | A high-heat refinery that breaks down crude oil into cleaner, machine-ready output. |
| `Crushed_Bone` | Crushed Bone | 50 | 0.01 kg | A calcium-rich powder. |
| `Crushed_Limestone` | Crushed Limestone | 100 | 0.2 kg | Limestone that has been crushed, ready for use. |
| `Raw_Iron_Wood` | Crystallised Miasma | 200 | 0.1 kg | A delicate substance often found coating creatures that inhabit swampy areas of Icarus. |
| `Ruby_Ore` | Crystallized Ruby | 100 | 0.25 kg | The key ingredient for storing and amplifying light used in laser based equipment. |
| `Advanced_Leather` | Cured Leather | 250 | 0.01 kg | Treated leather for a more durable prospector protection solution. |
| `Advanced_Leather_Process` | Curing Leather | 1 | 0.01 kg | Treated leather in the process of drying. |
| `Deep_Freeze` | Deep Freeze | 1 | 25 kg | A freezer that preserves food but amasses ice very slowly and uses a fairly large amount of power. |
| `Light_Worklamp_Directional` | Directional Worklamp | 1 | 1 kg | A basic lamp for illuminating a large area. |
| `Dirt` | Dirt | 50 | 0.2 kg | Some rich Icarus soil extracted from the ground with a shovel. |
| `Refined_Iron_Wood` | Distilled Miasmic Coating | 50 | 0.3 kg | A distilled essence of the Miasma that can be found on creatures in heavily exotic-affected areas. |
| `Landing_Pad_Player` | Dropship Landing Pad | 1 | 25 kg | When placed, new dropships will land in this location. You can call your dropship to this location, if unoccupied. Requires Electricity to use. |
| `Carpentry_Bench_T4` | Electric Carpentry Bench | 1 | 20 kg | Powered workbench and machine tools for advanced woodworking. |
| `Composter_Electric` | Electric Composter | 1 | 30 kg | Advanced biofuel unit for accelerated production. |
| `Faction_MIssion_Analyzer` | Electric Composter | 1 | 30 kg | Advanced biofuel unit for accelerated production. |
| `Deep_Mining_Drill_Electric` | Electric Deep-Mining Drill | 1 | 10 kg | A convenient drilling device that runs on electricity. |
| `Electric_Dehumidifier` | Electric Dehumidifier | 1 | 20 kg | Diminishes such health risks as cave sickness, while also seeming to dispel cave worms. |
| `Electric_Dehumidifier_V2` | Electric Dehumidifier | 1 | 20 kg | Diminishes such health risks as cave sickness, while also seeming to dispel cave worms. |
| `Electric_Fireplace` | Electric Fireplace | 1 | 30 kg | An electric fireplace, suitable for both basic cooking and heating. |
| `Electric_Furnace_Large` | Electric Furnace | 1 | 50 kg | A laboratory grade arc furnace, smelts basic and advanced materials alike. |
| `Kit_Electric_Furnace` | Electric Furnace | 1 | 50 kg | A laboratory grade arc furnace, smelts basic and advanced materials alike. |
| `Masonry_Bench_T4` | Electric Masonry Bench | 1 | 35 kg | Powered bench for heavy stonework and carving. |
| `Electric_Seed_Extractor` | Electric Seed Extractor | 1 | 8 kg | An electric powered machine that extracts seeds quickly from vegetation. |
| `Electric_Stove` | Electric Stove | 1 | 20 kg | A swifter, safer cooking system. |
| `Electric_Armor_Bench` | Electric Textiles Bench | 1 | 20 kg | Powered workbench for advanced textiles production and maintenance. |
| `Water_Pump` | Electric Water Pump | 1 | 10 kg | A small, but powerful axial-flow pump useful for creating water networks. |
| `Water_Purifier_T4` | Electric Water Purifier | 1 | 5 kg | A water purifier that can refill bottles for you automatically. |
| `Electric_Oxite_Dissolver` | Electrolytic Oxygen Synthesizer | 1 | 8 kg | Through a process of Electrolysis, oxygen is extracted from water. |
| `Food_Trough_T4` | Electronic Food Trough | 1 | 3 kg | A feeder which can create different types of animal gruel depending on what is placed inside. |
| `Electronics` | Electronics | 100 | 0.01 kg | A modular control unit, adaptable to most I/Os. |
| `Mission_STYX_D_Research2_Bomb` | Environmental Monitoring Station | 1 | 1 kg | A device used for monitoring the nearby environment. |
| `Mission_Enzyme_Propogation_Hub` | Enzyme Propagation Hub | 1 | 2 kg | A device which disperses a modified terraforming enzyme into the surrounding environment for creature experimentation |
| `Mission_Enzyme_Propogation_Unit` | Enzyme Propagation Unit | 1 | 2 kg | A device which disperses a modified terraforming enzyme into the surrounding environment for creature experimentation |
| `Mission_Enzyme_Propogation_Unit_Craftable` | Enzyme Propagation Unit | 1 | 2 kg | A device which disperses a modified terraforming enzyme into the surrounding environment for creature experimentation |
| `Epoxy` | Epoxy | 100 | 0.01 kg | A basic but strong and hard-setting organic polymer. |
| `Exotic_Harvester` | Exotic Harvester | 1 | 3 kg | A machine that harvests volatile raw exotics from trees in volcanic regions. |
| `Thumper_Sandworm` | Experimental Sandworm Thumper | 1 | 50 kg | A compact version of the Thumper designed to draw out creatures living underground. |
| `SonicDevice` | Experimental Sonic Device | 1 | 10 kg | A sonic device made based on the findings from the Research station. |
| `Exposed_Ceiling_Light` | Exposed Light | 10 | 0.25 kg | A classic exposed light bulb. |
| `Exposed_Wall_Light` | Exposed Wall Light | 1 | 1 kg | A classic exposed light bulb. |
| `Fabricator` | Fabricator | 1 | 30 kg | A marvel of survival technology. |
| `Fiber` | Fiber | 200 | 0.01 kg | A bundle of soft fiber, highly useful. |
| `Water_Trough_T4` | Filtered Water Trough | 1 | 3 kg | When powered incoming water is filtered fresh for your animals to drink. |
| `FirePit` | Firepit | 1 | 20 kg | A large, stone-lined pit for swift cooking and heating. |
| `Fireplace` | Fireplace | 1 | 30 kg | Cooks food swiftly and safely. Basically a large enclosed firepit, for a more homely feel. |
| `Fish_Paste` | Fish Paste | 100 | 0.02 kg | Pureed fish and salt which can be used as a binding agent for a multitude of products. |
| `Fish_Pond` | Fish Pond | 1 | 35 kg | A decorative habitat for your aquatic friends. |
| `Flat_Solar_Panel` | Flat Solar Panel | 5 | 10 kg | This solar panel needs to be in direct sunlight to create power. Can be placed on any flat or angled surface. |
| `Dough_Flatbread` | Flatbread Dough | 100 | 0.03 kg | Makes flatbread, just add to a fire. |
| `Flour` | Flour | 100 | 0.03 kg | Ground wheat, ready for cooking. |
| `Flow_Meter` | Flow Meter | 1 | 1 kg | Connect this to any resource network for a breakdown of flow rates and devices. |
| `Anvil_Bench_T3` | Forge | 1 | 30 kg | A versatile forge powered by coal for crafting various weapons and tools. |
| `Anvil_Bench_T4` | Foundry | 1 | 100 kg | An impressive foundry powered by electricity for crafting various higher quality weapons and tools. |
| `Anvil_Bench_T4_v2` | Foundry | 1 | 50 kg | An impressive foundry powered by electricity for crafting various higher quality weapons and tools. |
| `Exposed_Ceiling_Light_Foggy` | Frosted Light | 10 | 0.25 kg | A frosted-style light bulb. |
| `Exposed_Wall_Light_Foggy` | Frosted Wall Light | 1 | 1 kg | A classic exposed light bulb. |
| `Frozen_Ore` | Frozen Ore | 50 | 0.25 kg | A chunk of frozen ore, must be heated to identify and use. |
| `Frozen_Wood` | Frozen Wood | 100 | 0.15 kg | Frozen Wood drilled from an old root system underneath the ice. |
| `Frozen_Wool` | Frozen Wool | 25 | 1 kg | A patch of frozen wool taken after battle with a fearsome creature. |
| `Fur` | Fur | 100 | 0.05 kg | One of nature's more perfect insulation materials. |
| `Garden_Waterfall` | Garden Waterfall | 1 | 50 kg | A self-circulating stone water feature crafted as a decorative prop for animal enclosures and courtyards. |
| `Ape_Hide` | Garganutan Hide | 5 | 1 kg | A piece of hide taken from the body of a great beast. |
| `Ape_Attractor` | Garganutan Sonic Attractor | 1 | 5 kg | A device which when powered will draw creatures to its location. Less effective if there are other attractors present already. |
| `Ape_Bicep` | Garganutan Tendon | 5 | 1 kg | A piece of tendon taken from the body of a great beast. |
| `Glass` | Glass | 20 | 0.25 kg | Despite its imperfections, a workable sheet of glass. |
| `Glass_Bottle` | Glass Bottle | 12 | 0.15 kg | A large, empty glass bottle. |
| `Glass_Jar` | Glass Jar | 20 | 0.1 kg | A roughly made, but perfectly serviceable mason jar. |
| `Glassworking_Bench` | Glassworking Bench | 1 | 25 kg | Tools for creating glass items and construction elements. |
| `Glassworking_Bench_V2` | Glassworking Bench | 1 | 25 kg | Tools for creating glass items and construction elements. |
| `Gold_Ore` | Gold Ore | 50 | 0.4 kg | Gold ore returned from the depths of Icarus. |
| `Gold_Wire` | Gold Wire | 200 | 0.03 kg | This wire can be used in Electrical Circuits |
| `WildTea` | Gorse Flower | 100 | 0.05 kg | Gorse flowers, can be turned into a warming drink. |
| `Faction_Mission_DownLaser` | Ground Penetrating Vapor Laser | 1 | 2 kg | A high intensity strontium vapor laser prototype. |
| `Speed_Fertilizer` | Growth Fertilizer | 20 | 2 kg | Helps your crops to grow faster |
| `Guano` | Guano | 500 | 0 kg | Excrement of some bat-like creatures in Icarus, very rich in Nitrogen and Phosphorus. |
| `Gunpowder` | Gunpowder | 100 | 0.01 kg | Creating and solving problems for over one thousand years. |
| `Slug_Skin` | Hammerhead Skin | 5 | 1 kg | A piece of skin taken from the body of a great beast. |
| `Slug_Slime` | Hammerhead Slime | 5 | 1 kg | A glob of slime taken from the body of a great beast. |
| `Lava_Hunter_Horn` | Hardened Horn | 5 | 1 kg | A piece of horn taken from the body of a great beast. |
| `Lava_Hunter_Magma` | Hardened Magma | 5 | 1 kg | A piece of tough magma taken from the body of a great beast. |
| `Cooler_Large` | Heavy Air Conditioner | 1 | 20 kg | A powered heat exchange unit for cooling larger areas. |
| `Heater_Large` | Heavy Heater | 1 | 20 kg | A powered heating device for warming larger areas. |
| `Yield_Fertilizer` | High-Quality Fertilizer | 20 | 2 kg | Increases the yield of your crops |
| `Homestead_Fireplace` | Homestead Fireplace | 1 | 5 kg | A delightfully rustic fireplace, perfect for your cozy homestead. |
| `Homestead_Iron_Stove` | Homestead Iron Stove | 1 | 20 kg | An efficient, wood burning cooking unit. |
| `Homestead_Kitchen_Bench` | Homestead Kitchen Bench | 1 | 20 kg | A full food preparation area. |
| `Homestead_Kitchen_Sink` | Homestead Kitchen Sink | 1 | 20 kg | Fully plumbed basin and running water, a luxury of sorts. |
| `Homestead_Kitchen_Stove` | Homestead Kitchen Stove | 1 | 20 kg | An efficient, biofuel-powered cooking unit. |
| `Homestead_Kitchen_Herbalism` | Homestead Medicine Bench | 1 | 1 kg | Used for creating tonics, pills and other medicines. |
| `Homestead_PlanterBox_SML` | Homestead Planter Box | 10 | 2 kg | A small raised planting bed. |
| `Homestead_Refrigerator` | Homestead Refrigerator | 1 | 20 kg | Greatly reduces food spoilage. |
| `Homestead_Spawn_Blocker_Scarecrow` | Homestead Scarecrow | 1 | 5 kg | A fiber filled Scarecrow, can be used to create a zone of protection, reducing the likelihood of creatures within its small radius. Requires Spoiled Meat to Function. |
| `Homestead_Water_Tank` | Homestead Water Tank | 1 | 50 kg | A large water tank for storing water. |
| `Homestead_Well` | Homestead Well | 1 | 2 kg | A simple and durable way to collect rain water. |
| `Farming_CropPlot_T4_v2` | Hydroponic Crop Plot | 10 | 2 kg | An advanced option for the busy farmer. Supports inputs from both Power and Water networks for increased crop growth speed. Fully-grown crops left too long will eventually wither and only provide spoiled plants. |
| `Ice` | Ice | 100 | 0.02 kg | Frozen water, can be melted for drinking. |
| `Ice_Armor_Fragment` | Ice Armor Fragment | 25 | 1 kg | An ice armor fragment taken after battle with a fearsome creature. |
| `Ice_Borer` | Ice Borer | 1 | 10 kg | A biofuel-powered drill capable of extracting Super-Cooled Ice or Frozen Wood from Arctic areas. |
| `Metal_Lamp` | Industrial Lamp | 1 | 10 kg | A sleek and minimalist metal lamp. |
| `Uranium_Inert` | Inert Uranium Ingot | 20 | 0.25 kg | Uranium Metal that can be moulded to be used in crafting. |
| `Volatile_Substance_Inert` | Inert Volatile Substance | 25 | 0.25 kg | Formally highly explosive substance made from locally found materials native to Icarus. |
| `Infected_Bark` | Infected Bark | 50 | 0.25 kg | A piece of twisted and crumbling bark, can be stripped for Epoxy. Toxic to humans, this will damage you when carried. |
| `Terraforming_Dust` | Ionic Dust | 500 | 0.01 kg | Remnants of the terraforming process brimming with ions for catalysation. |
| `Farming_CropPlot_T3_v2` | Iron Crop Plot | 10 | 2 kg | A sturdy option for farming with water intake for faster crop growth. Fully-grown crops left too long will eventually wither and only provide spoiled plants. |
| `Refined_Metal` | Iron Ingot | 20 | 0.25 kg | A refined ingot of iron. |
| `Metal_Ore` | Iron Ore | 50 | 0.4 kg | Natural iron ore of high purity, easily smelted. |
| `Kitchen_Bench` | Kitchen Bench | 1 | 20 kg | A modular workspace for cooking and concocting complex recipes. |
| `Mission_ELY3_AccessCard` | LAB-01 Access Card | 1 | 0.5 kg | A Battered Access Card to LAB-01 - Door Code [52201] |
| `Large_Advanced_Aquarium` | Large Advanced Aquarium | 1 | 5 kg | A very fancy large fish tank for keeping your favorite finned friends around, must be connected to both power and water. |
| `Fish_Pond_Large` | Large Fish Pond | 1 | 70 kg | A large decorative habitat for your aquatic friends. |
| `Water_Trough_Large` | Large Water Trough | 1 | 3 kg | Allows multiple creatures to drink from at once and can be connected to a water network. |
| `Leather` | Leather | 100 | 0.01 kg | Tanned and stretched animal skin. |
| `Lily` | Lily | 100 | 0.01 kg | A wildflower reputed to have medicinal properties. |
| `Limestone` | Limestone | 100 | 0.3 kg | A chunk of limestone that can be used in a variety of ways. |
| `Lithium_Ore` | Lithium Ore | 100 | 0.4 kg | The core component for the creation of high tier energy storage devices. |
| `Enzyme_Cannon_Hub` | Localized Terraforming Device | 1 | 30 kg | When Connected to Power and Given Condensed Enzymes will Charge Up. After Charging can be Triggered to Force Regrow trees in a surrounding area. |
| `Manufacturer` | Manufacturer | 1 | 40 kg | Upgrades your manufacturing abilities with industrial equipment. |
| `Advanced_Kitchen_Bench` | Marble Kitchen Bench | 1 | 20 kg | A full food preparation area. |
| `Advanced_Kitchen_Sink` | Marble Plumbed Sink | 1 | 20 kg | Fully plumbed basin and running water, a luxury of sorts. |
| `Material_Processor` | Material Processor | 1 | 30 kg | Swiftly craft advanced ingredients and resources. |
| `Medicine_Bench` | Medicine Bench | 1 | 1 kg | Used for creating tonics, pills and other medicines. |
| `Rain_Reservoir_T3` | Metal Rain Reservoir | 1 | 20 kg | Can collect rain water and be connected to a network to fill up other devices. |
| `Water_Trough_Metal` | Metal Water Trough | 1 | 3 kg | Allows multiple creatures to drink from at once and can be connected to a water network. |
| `Natural_Oil_Refiner` | Natural Oil Refiner | 1 | 40 kg | A thermal refining unit engineered to distill biofuel into cleaner, high-efficiency oil. |
| `Pyritic_Crust_Bauxite` | Noxious Crust (Aluminium) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Aluminium Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Clay` | Noxious Crust (Clay) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Clay. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Coal` | Noxious Crust (Coal) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Coal. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Cobalt` | Noxious Crust (Cobalt) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Coal. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Copper` | Noxious Crust (Copper) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Copper Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Purple_Exotic` | Noxious Crust (Exotic) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Exotics. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Gold` | Noxious Crust (Gold) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Gold Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Iron` | Noxious Crust (Iron) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Iron Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Limestone` | Noxious Crust (Limestone) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Limestone. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Lithium` | Noxious Crust (Lithium) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Coal. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Obsidian` | Noxious Crust (Obsidian) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Obsidian. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Oxite` | Noxious Crust (Oxite) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Oxite. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Platinum` | Noxious Crust (Platinum) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Platinum Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Ruby` | Noxious Crust (Ruby) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Coal. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Salt` | Noxious Crust (Salt) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Salt. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Scoria` | Noxious Crust (Scoria) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Scoria. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Silicon` | Noxious Crust (Silica) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Silica. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Stone` | Noxious Crust (Stone) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Stone. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Sulfur` | Noxious Crust (Sulfur) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Sulfur. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Titanium` | Noxious Crust (Titanium) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Titanium Ore. Toxic to humans, this will damage you when carried. |
| `Pyritic_Crust_Red_Exotic` | Noxious Crust (Volatile Raw Exotic) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain Volatile Raw Exotics. Toxic to humans, this will damage you when carried. |
| `Uranium_Converter` | Nuclear Centrifuge | 1 | 50 kg | A high-speed centrifuge engineered to refine fissile material with maximum efficiency. |
| `Uranium_Generator` | Nuclear Reactor | 1 | 40 kg | A compact reactor unit engineered to provide massive, continuous power in remote operations. |
| `Obsidian` | Obsidian | 100 | 0.3 kg | Glass formed from the belly of the earth, as chunks of solid lava. |
| `Deep_Mining_Drill_Oil` | Oil Deep-Mining Drill | 1 | 15 kg | An oil-powered drill capable of mining ore trapped deep under the surface. Has even more storage space. |
| `Mission_Organic_Analyzer` | Organic Analyzer | 1 | 10 kg | A device which will Analyze Organic Samples. |
| `Organic_Extractor` | Organic Extractor | 1 | 10 kg | A processing unit that breaks down organic matter (foods/plants) into high-grade Biofuel for field deployment. |
| `Seed_Oil` | Organic Oil | 100 | 0.05 kg | Thick oil, perfect for cooking. |
| `Exotic_Processor` | Organic Residue Cleanser | 1 | 2.5 kg | A machine that can process Volatile Exotics into usable materials. |
| `Organic_Resin` | Organic Resin | 100 | 0.01 kg | A natural and highly flexible bonding agent. |
| `Water_Trough_Fountain` | Ornate Water Trough | 1 | 3 kg | Allows multiple creatures to drink from at once and can be connected to a water network. |
| `Basic_Oxite_Dissolver` | Oxidizer | 1 | 2 kg | A simple device for processing oxite into oxygen. |
| `Kit_Oxite_Dissolver` | Oxite Dissolver | 1 | 10 kg | A more efficient oxidizer for processing oxite into oxygen. |
| `Packed_Fuel_Brick` | Packed Fuel Brick | 25 | 0.5 kg | Compressed Fur mixed with Tree Sap to create a longer lasting fuel. |
| `Paints` | Paints | 500 | 0.01 kg | Paints lovingly crafted for Painting bags, certain deployables and portraits. |
| `Plastics` | Plastics | 50 | 0.5 kg | Mouldable panels for use in containers, shells, casings, housings, etc. |
| `Platinum_Ingot` | Platinum Ingot | 20 | 0.25 kg | An inert and corrosion-resistant metal, perfect for electronics. |
| `LightningRod_Platinum` | Platinum Lightning Rod | 1 | 2 kg | Channels lightning strikes safely toward the ground, saving structures from fiery destruction. Can be connected to a power network to charge batteries when struck. |
| `Platinum_Ore` | Platinum Ore | 100 | 0.4 kg | As rare on Icarus as on Earth. |
| `Platinum_Shealth` | Platinum Sheath | 25 | 0.25 kg | A small sheath of platinum which can be used in a variety of electronics and machinery. |
| `Platinum_Weave` | Platinum Weave | 250 | 0.01 kg | Platinum strands interwoven with a fiber based fabric. |
| `Kitchen_Sink` | Plumbed Sink | 1 | 20 kg | Fully plumbed basin and running water, a luxury of sorts. |
| `Poison_Paste` | Poison Paste | 20 | 0.15 kg | A slow-working toxin made from spoiled meat. |
| `Poison_Sack` | Poison Sac | 25 | 1 kg | A slightly squishy organ harvested from native creatures |
| `Polymerizer` | Polymerizer | 1 | 10 kg | A chemical processing unit that bonds refined materials into high-strength synthetic polymers. |
| `Portable_Generator` | Portable Biofuel Generator | 1 | 2 kg | An efficient, if basic biofuel-driven electric generator. |
| `PotBellyStove` | Potbelly Stove | 1 | 4 kg | A wrought iron stove for cooking basic meals. |
| `Spawn_Blocker_T4` | Powered Creature Deterrent | 1 | 10 kg | A handy item that creates a zone of protection, reducing the likelihood of creatures within its large radius. Requires electricity. |
| `Seed_Fertilizer` | Progenitive Fertilizer | 20 | 2 kg | Stimulates the Crop to Produce Seeds over Produce. |
| `Thumper_Mini` | Prototype Mini Thumper | 1 | 50 kg | A compact version of the Thumper designed to draw out creatures living underground. |
| `Pump_Jack` | Pump Jack | 1 | 20 kg | A powered extraction rig engineered to draw deep oil reserves to the surface for processing. |
| `Rock_Golem_Juvenile_Armor_Coal` | Quarrite Armor Fragment (Coal) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Juvenile_Armor_Copper` | Quarrite Armor Fragment (Copper) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Juvenile_Armor_Exotic` | Quarrite Armor Fragment (Exotic) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Juvenile_Armor_Gold` | Quarrite Armor Fragment (Gold) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Juvenile_Armor_Iron` | Quarrite Armor Fragment (Iron) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Juvenile_Armor_Oxite` | Quarrite Armor Fragment (Oxite) | 5 | 1 kg | A large chunk of Quarrite Armor. Can be Converted into Raw Ore in a Bio-Cleaner or Organic Residue Cleanser. |
| `Rock_Golem_Core` | Quarrite Core | 5 | 1 kg | A piece of matter taken from the body of a great beast. |
| `Rock_Golem_Fragment` | Quarrite Fragment | 5 | 1 kg | A piece of matter taken from the body of a great beast. |
| `Queen_Bee` | Queen Bee | 1 | 0.1 kg | A Queen Bee that can be used for making Honeycomb or for breeding more bees. |
| `Radioactive_Waste` | Radioactive Waste | 100 | 0.5 kg | Highly Radioactive Waste. |
| `Rain_Reservoir` | Rain Reservoir | 1 | 2 kg | A simple and durable way to collect rain water. |
| `Uranium_Raw` | Raw Uranium | 10 | 1 kg | Raw Radioactive Uranium, will cause radiation poisoning if not stored correctly. Can be processed to convert into Inert and Rod Form. |
| `Quailty_Fertilizer` | Recovery Fertilizer | 20 | 2 kg | Promotes recovery of Crop Quality while the Crop is Wet. |
| `Reed_Flower` | Reed Flower | 100 | 0.01 kg | A wildflower reputed to have medicinal properties. |
| `Refined_Gold` | Refined Gold | 20 | 0.25 kg | A cold, golden ingot. |
| `Wood_Refined` | Refined Wood | 100 | 0.08 kg | Processed, high quality timber for construction. |
| `Refrigerator` | Refrigerator | 1 | 20 kg | Greatly reduces food spoilage. |
| `Repair_Bench` | Repair Bench | 1 | 15 kg | Repairs any item, requiring power to repair Tier 4, Tier 5, and Workshop items. |
| `Mission_Incubator` | Research Incubator | 1 | 10 kg | A device designed to replicate various atmospheres to allow for optimal egg growth for multiple creatures. |
| `Resistance_Fertilizer` | Resistance Fertilizer | 20 | 2 kg | Helps a Crop maintain its quality during storms. |
| `Rope` | Rope | 100 | 0.01 kg | Remains one of humanity's greatest inventions. |
| `Raw_Wood_Lamp` | Rustic Lamp | 1 | 1 kg | A charming lamp that emits a cozy glow. |
| `Salt` | Salt | 500 | 0.01 kg | A small pile of Salt, can be used on a salting station to preserve food. |
| `Sand` | Sand | 50 | 0.05 kg | Clear Icarus Sand extracted from the ground with a shovel. |
| `Sandworm_Scale` | Sandworm Scale | 5 | 1 kg | A titan's cast-off armor. |
| `Sandworm_Tendon` | Sandworm Tendon | 25 | 1 kg | A tendon taken after battle with a fearsome creature. |
| `Sandwyrm_Egg` | Sandwyrm Queen Egg | 25 | 1 kg | A calcified gestation pod taken from a (likely very angry) Sandwyrm Queen. |
| `Sandwyrm_Wing` | Sandwyrm Wing Fragment | 25 | 1 kg | A torn wing fragment which is surprisingly tough. |
| `Scoria` | Scoria | 100 | 0.35 kg | A rough-textured rock ejected from the earth during volcanic activity. |
| `Scoria_Brick` | Scoria Brick | 100 | 0.3 kg | A basic building block for all Scoria Brick building pieces. |
| `Scorpion_Carapace` | Scorpion Carapace | 5 | 1 kg | A remnant of a great beast. |
| `Shaped_Obsidian` | Shaped Obsidian | 100 | 0.3 kg | Carefully carved, this material can hold a razor edge. |
| `Ruby_Shaped` | Shaped Ruby | 50 | 0.1 kg | A Ruby Lens that has been shaped to facilitate the amplification of light for laser based technologies. |
| `Shroud_Light` | Shrouded Light | 10 | 2.5 kg | A handy shrouded light that gives off a cozy glow. |
| `Silica` | Silica Ore | 50 | 0.4 kg | A key ingredient in concrete, glass and many other materials. |
| `Spawn_Blocker_T2` | Simple Creature Deterrent | 1 | 5 kg | A handy item that creates a zone of protection, reducing the likelihood of creatures within its small radius. Requires Spoiled Meat to Function. |
| `Single_Wall_Light` | Single Wall Light | 1 | 1 kg | A simple wall light. |
| `Smoker_T3` | Smoker | 1 | 1.75 kg | A helpful device that can preserve food, using the power of smoke. |
| `Solar_Panel` | Solar Panel | 1 | 10 kg | This solar panel needs to be in direct sunlight to create power, best deployed in a large, open area. |
| `Spider_Silk` | Spider Silk | 200 | 0.01 kg | Strong silk produced by spiders created from their webbing. |
| `Spotlight` | Spotlight | 10 | 3 kg | A high intensity spotlight. |
| `Steel_Bloom` | Steel Bloom | 50 | 0.25 kg | A precursor mixture of iron ore and coal, smelted in a concrete furnace to create steel. |
| `Steel_Ingot` | Steel Ingot | 20 | 0.25 kg | A medium-density ingot of carbon steel. |
| `Steel_Rebar` | Steel Rebar | 50 | 0.03 kg | Heavy, ribbed steel wire for reinforcing concrete. |
| `Steel_Screw` | Steel Screw | 100 | 0 kg | Heavy-duty, highly durable fasteners. |
| `Stone_Brick` | Stone Brick | 100 | 0.3 kg | A solid and reliable stone brick, for building strong structures. |
| `StoneBrick_Fireplace` | Stone Brick Fireplace | 1 | 25 kg | A classically built fireplace. Built for longevity, can be used to cook and heat. |
| `Kit_Stone_Furnace` | Stone Furnace | 1 | 30 kg | A simple stone furnace for smelting iron, copper and steel. |
| `Water_Trough_Stone` | Stone Water Trough | 1 | 3 kg | Allows multiple creatures to drink from at once and can be connected to a water network. |
| `Sugar_Cane` | Sugar Cane | 100 | 0.25 kg | A piece of raw sugar cane, ready for processing. |
| `Sugar` | Sugar Cubes | 500 | 0.1 kg | A handful of sweet sugar cubes. |
| `Sulfur` | Sulfur | 50 | 0.4 kg | A common, flammable ingredient for torches and gunpowder. |
| `Super_Cooled_Ice` | Super Cooled Ice | 100 | 0.3 kg | A volatile substance that can cause frostbite in seconds. |
| `Synthetic_Enzymes` | Synthetic Enzymes | 100 | 0.2 kg | Synthetic Enzymes used in the Terraforming Process in Icarus. |
| `Synthetics` | Synthetics | 50 | 0.2 kg | Engineered flexible materials for use in fabrics and insulation. |
| `GreenTea` | Tea | 100 | 0.05 kg | Unprocessed leaves from a variant of the common tea tree. |
| `Tesla_Coil` | Tesla Coil | 1 | 20 kg | A sturdy tower which will thrust lightning at nearby enemies. |
| `Titanium_Ingot` | Titanium Ingot | 20 | 0.25 kg | Light, strong and extremely durable. |
| `Titanium_Ore` | Titanium Ore | 100 | 0.4 kg | High purity ore, strong and extremely durable |
| `Titanium_Plate` | Titanium Plate | 25 | 0.25 kg | A small plate of titanium which can be used in a variety of electronics and machinery. |
| `Mission_TPS_Communication_Tower` | TPS Communication Tower | 1 | 2 kg | Intercepting Communication Signals within the Area |
| `Tree_Sap` | Tree Sap | 100 | 0.01 kg | A natural adhesive used in concrete and epoxy. |
| `Faction_Mission_WallDrill` | Tunnelling Drill | 1 | 3 kg | An industrial-grade, portable electric mining rig designed for horizontal aperture drilling. |
| `Faction_Mission_Laser` | Vapor Laser | 1 | 2 kg | A high intensity strontium vapor laser prototype. |
| `Venom_Sac` | Venom Sac | 25 | 1 kg | A venom sac taken after battle with a fearsome creature. |
| `Exotic_Red_Raw` | Volatile Raw Exotic | 10 | 2.5 kg | Requires heavy processing with the Organic Residue Cleanser to be of any use. |
| `Volatile_Substance` | Volatile Substance | 25 | 0.25 kg | A highly explosive substance made from locally found materials native to Icarus. |
| `Charging_Device_Wall` | Wall Charging Station | 1 | 5 kg | Charges basic battery powered devices when they are placed on top. Wall mounted and snaps to other wall chargers for easy placement. |
| `Water_Barrel` | Water Barrel | 1 | 10 kg | A classic wooden barrel used to store water. |
| `Water_Borer` | Water Borer | 1 | 20 kg | Can be placed over Enzyme Geysers across Icarus to collect & filter water from subterranean deposits. |
| `Water_Purifier_T2` | Water Purifier | 1 | 2.5 kg | A water purifier that can be connected to a water network to filter water and make it safe for human consumption. |
| `Water_Sprinkler` | Water Sprinkler | 1 | 0.5 kg | Fire reduction, just add water. |
| `WaterWheel_Generator` | Water Wheel | 1 | 15 kg | A combined wheel and generator, turns fluid motion into angular momentum. |
| `Wheat` | Wheat | 100 | 0.03 kg | Process into flour using the mortar and pestle. |
| `Wind_Turbine` | Wind Turbine | 1 | 10 kg | A rudimentary wind turbine that will generate electricity for your work. |
| `Windmill` | Windmill | 1 | 20 kg | A mill using mechanical power from wind to grind various items found on Icarus. |
| `Glass_Bottle_Wine` | Wine Bottle | 12 | 0.5 kg | A large, empty glass bottle. |
| `Wood` | Wood | 100 | 0.15 kg | Roughly cut wooden timber, ready for the crafting bench. |
| `Wood_Burner` | Wood Burner | 1 | 10 kg | For keeping you warm in cold environments and basic cooking. |
| `Wool` | Wool | 50 | 0.5 kg | Raw wool shorn from a sheep or collected from its corpse. |
| `Worker_Bee` | Worker Bee | 5 | 0.1 kg | A simple worker bee that can be used for making Honeycomb. |
| `Light_Worklamp_Omnidirectional` | Worklamp | 10 | 2 kg | A fluorescent lamp for illuminating a large area. |
| `Caveworm_Scale` | Worm Scale | 25 | 1 kg | A tough, durable scale |
| `Yeast` | Yeast | 100 | 0.01 kg | A sugary herb, rich in natural yeasts. Add to a cooking |

## Building Pieces & Trim

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Iron_Beam` | Aluminium Beam | 20 | 0.1 kg | Anchors structures to the ground for higher building. |
| `Iron_Door` | Aluminium Door | 20 | 0.1 kg | A rough but resilient corrugated aluminium door. |
| `Iron_Floor` | Aluminium Floor | 20 | 0.1 kg | Lightweight but resilient sheet aluminium flooring. |
| `Iron_Halfpiece` | Aluminium Halfpieces | 20 | 0.1 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Iron_Half_Pitch` | Aluminium Halfpitches | 20 | 0.1 kg | Shallow-sloped roof building elements. |
| `Metal_Ladder` | Aluminium Ladder | 20 | 0.1 kg | A sturdy metal ladder for climbing. |
| `Iron_Railing` | Aluminium Railing | 20 | 0.1 kg | Reduce risk, improve resale value. |
| `Iron_Railing_Gate` | Aluminium Railing Gate | 20 | 0.1 kg | Reduce risk, improve resale value. |
| `Iron_Roof_Corner` | Aluminium Roof Corner | 20 | 0.1 kg | A strong, lightweight insert for angled roofs. |
| `Iron_Ramp` | Aluminium Roof/Ramp | 20 | 0.1 kg | A lightweight sheet aluminium ramp or roofing sheet. |
| `Iron_TrapDoor` | Aluminium Trapdoor | 20 | 0.1 kg | A simple aluminium door-in-the-floor. |
| `Iron_Wall` | Aluminium Wall | 20 | 0.1 kg | A lightweight corrugated aluminium wall |
| `Iron_Wall_Angle` | Aluminium Wall Angled | 20 | 0.1 kg | A lightweight, corrugated aluminium gable. |
| `Iron_Window` | Aluminium Window | 20 | 0.1 kg | A rough, wood-framed aluminium window. |
| `Homestead_Barbed_Wire_Fence` | Barbed Wire Fence | 20 | 1 kg | A countryside-inspired decor feature that brings character to your home. |
| `ReinforcedWood_Beam` | Beeswax Wood Beam | 20 | 0.5 kg | Anchors structures to the ground for higher building. |
| `ReinforcedWood_Floor` | Beeswax Wood Floor | 20 | 0.5 kg | Rugged timber flooring, treated with a coating of beeswax for reinforcement. |
| `ReinforcedWood_Halfpiece` | Beeswax Wood Halfpieces | 20 | 0.5 kg | Half- and quarter-sized building elements for detailed construction work. |
| `ReinforcedWood_Half_Pitch` | Beeswax Wood Halfpitches | 20 | 0.5 kg | Shallow-sloped roof building elements. |
| `ReinforcedWood_Roof_Corner` | Beeswax Wood Roof Corner | 20 | 0.5 kg | A roughly cut and coated insert for angled roofs. |
| `ReinforcedWood_Ramp` | Beeswax Wood Roof/Ramp | 20 | 0.5 kg | A basic wooden ramp or roof, coated in beeswax to protect it from the elements. |
| `ReinforcedWood_Wall` | Beeswax Wood Wall | 20 | 0.5 kg | A wall of treated wooden logging. |
| `ReinforcedWood_Wall_Angle` | Beeswax Wood Wall Angled | 20 | 0.5 kg | Treated angular inserts for gables and other tilted designs. |
| `Chain_Link_Floor` | Chain-Link Floor | 20 | 2 kg | A durable woven-wire floor panel used to construct secure animal enclosures. |
| `Chain_Link_Ramp` | Chain-Link Ramp | 20 | 2 kg | A durable woven-wire ramp panel used to construct secure animal enclosures. |
| `Chain_Link_Wall` | Chain-Link Wall | 20 | 2 kg | A durable woven-wire fence panel used to construct secure animal enclosures. |
| `ClayBrick_Advanced_Beam_Set` | Clay Brick Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Clay_Brick_Beam` | Clay Brick Beam | 20 | 2.5 kg | A beam that provides both style and function. |
| `ClayBrick_Curved_Set` | Clay Brick Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `ClayBrick_Diagonal_Curved_Wall_Angles` | Clay Brick Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `ClayBrick_Diagonal_Set` | Clay Brick Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Clay_Brick_Floor` | Clay Brick Floor | 20 | 2.5 kg | A solid and reliable foundation. |
| `Clay_Brick_Halfpiece` | Clay Brick Halfpieces | 20 | 2.5 kg | A homely half-piece for your walls. |
| `Clay_Brick_Roof_Half_Pitch` | Clay Brick Halfpitches | 20 | 2.5 kg | A cosy roofing option. |
| `Clay_Brick_Ramp` | Clay Brick Ramp | 20 | 2.5 kg | A solid option for any construction. |
| `Clay_Brick_Roof_Corner` | Clay Brick Roof Corner | 20 | 2.5 kg | A resilient piece of roofing. |
| `ClayBrick_Roof_CurvedAngles` | Clay Brick Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Clay_Brick_Wall` | Clay Brick Wall | 20 | 2.5 kg | A well-constructed base for your base. |
| `Clay_Brick_Wall_Angle` | Clay Brick Wall Angle | 20 | 2.5 kg | A sturdy angled option. |
| `ClayBrick_Wall_Curved` | Clay Brick Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Concrete_Advanced_Beam_Set` | Concrete Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Concrete_Beam` | Concrete Beam | 20 | 2.5 kg | Anchors structures to the ground for extremely high building. |
| `Concrete_Curved_Set` | Concrete Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Concrete_Diagonal_Curved_Wall_Angles` | Concrete Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Concrete_Diagonal_Set` | Concrete Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Concrete_Door` | Concrete Door | 20 | 1 kg | A thick metal door. |
| `Concrete_Floor` | Concrete Floor | 20 | 5 kg | Strong and stable, a floor that endures the worst Icarus can deliver. |
| `Concrete_Frame` | Concrete Frame | 20 | 5 kg | The strongest, most stable foundation for any structure. |
| `Concrete_Halfpiece` | Concrete Halfpieces | 20 | 2.5 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Concrete_Half_Pitch` | Concrete Halfpitches | 20 | 2.5 kg | Shallow-sloped roof building elements. |
| `Concrete_Railing` | Concrete Railing | 20 | 1 kg | Safety first. |
| `Concrete_Railing_Gate` | Concrete Railing Gate | 20 | 1 kg | Safety first. |
| `Concrete_Ramp` | Concrete Ramp/Stairs | 20 | 5 kg | A high strength slope, supports great weight. |
| `Concrete_Roof_CurvedAngles` | Concrete Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Concrete_Wall` | Concrete Wall | 20 | 5 kg | Resilient, with high structural strength. |
| `Concrete_Wall_Angle` | Concrete Wall Angled | 20 | 5 kg | Moulded inserts for gables and other angular constructions. |
| `Concrete_Wall_Curved` | Concrete Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Bunker_Broken_Window` | Cracked Window | 5 | 5 kg | A window cracked beyond repair. |
| `Dirt_Corner` | Dirt Corner | 20 | 2.5 kg | A simple corner to help with foundation building. |
| `Dirt_Frame` | Dirt Foundation | 20 | 2.5 kg | A simple block of dirt that can serve as the foundation of a structure. Must be placed attached to the terrain. |
| `Dirt_Ramp` | Dirt Ramp | 20 | 2.5 kg | A simple dirt ramp that can serve as basic vertical travesal. Must be placed attached to the terrain. |
| `SilkWeave_Curtain_Door` | Elegant Curtain Door | 20 | 1 kg | A luxurious curtained doorway. |
| `SilkWeave_Curtain_Window` | Elegant Curtain Window | 20 | 1 kg | Luxurious window curtains. |
| `Homestead_Farm_Railing` | Farm Fence | 20 | 1 kg | A rustic railing perfect for your farm. |
| `Homestead_Farm_Railing_Gate` | Farm Fence Gate | 20 | 1 kg | A rustic gate perfect for your farm. |
| `Heavy_Glass_Floor` | Fortified Glass Floor | 20 | 0.1 kg | Thick, laminated glass building pieces engineered to provide clear visibility alongside high structural durability. |
| `Heavy_Glass_Ramp` | Fortified Glass Ramp | 20 | 0.1 kg | Thick, laminated glass building pieces engineered to provide clear visibility alongside high structural durability. |
| `Heavy_Glass_Wall` | Fortified Glass Wall | 20 | 0.1 kg | Thick, laminated glass building pieces engineered to provide clear visibility alongside high structural durability. |
| `Fur_Curtain_Door` | Fur Curtain Door | 20 | 1 kg | A rugged curtained doorway. |
| `Fur_Curtain_Window` | Fur Curtain Window | 20 | 1 kg | Rugged window curtains. |
| `Glass_Advanced_Beam_Set` | Glass Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Glass_Beam` | Glass Beam | 20 | 0.1 kg | Anchors structures to the ground for higher building. |
| `Glass_Curved_Set` | Glass Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Glass_Diagonal_Curved_Wall_Angles` | Glass Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Glass_Diagonal_Set` | Glass Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Glass_Door` | Glass Door | 20 | 1 kg | A delicate door. |
| `Glass_Floor` | Glass Floor | 20 | 0.1 kg | A fully transparent floor. |
| `Glass_Halfpiece` | Glass Halfpieces | 20 | 0.1 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Glass_Half_Pitch` | Glass Halfpitches | 20 | 0.1 kg | Shallow-sloped roof building elements. |
| `Glass_Ramp` | Glass Roof | 20 | 0.1 kg | A transparent roof piece or ramp. |
| `Glass_Roof_Corner` | Glass Roof Corner | 20 | 0.1 kg | A transparent insert for angled roofs. |
| `Glass_Roof_CurvedAngles` | Glass Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Glass_Wall` | Glass Wall | 20 | 0.1 kg | A fully transparent, mullioned wall section. |
| `Glass_Wall_Angle` | Glass Wall Angled | 20 | 0.1 kg | Angular inserts for gables and other tilted designs. |
| `Glass_Wall_Curved` | Glass Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Glass_Window` | Glass Window | 20 | 1 kg | A single-pane glass window. |
| `Concrete_Window` | Heavy Glass Window | 20 | 1 kg | A heavy duty, highly durable window. |
| `Concrete_TrapDoor` | Heavy Trapdoor | 20 | 1 kg | A heavy duty trapdoor. |
| `Homestead_Curtain` | Homestead Curtain | 20 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Saloon_Door` | Homestead Saloon Door | 20 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Shutter` | Homestead Shutter | 20 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Ice_Advanced_Beam_Set` | Ice Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Ice_Beam` | Ice Beam | 20 | 0.5 kg | A beam that provides style and function. |
| `Ice_Curved_Set` | Ice Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Ice_Roof_CurvedAngles` | Ice Curved Roof Angles | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Ice_Diagonal_Curved_Wall_Angles` | Ice Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Ice_Diagonal_Set` | Ice Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Ice_Floor` | Ice Floor | 20 | 0.5 kg | A solid but chilly foundation. |
| `Ice_Halfpiece` | Ice Halfpieces | 20 | 0.5 kg | A basic half-piece for your walls. |
| `Ice_Half_Pitch` | Ice Halfpitches | 20 | 0.5 kg | A tidy roofing option. |
| `Ice_Roof_Corner` | Ice Roof Corner | 20 | 0.5 kg | A chilly piece of roofing. |
| `Ice_Ramp` | Ice Roof/Ramp | 20 | 0.5 kg | A chilly option for any construction. |
| `Ice_Wall` | Ice Wall | 20 | 0.5 kg | A chilly base for your base. |
| `Ice_Wall_Angle` | Ice Wall Angled | 20 | 0.5 kg | A sturdy angled option. |
| `Ice_Wall_Curved` | Ice Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Metal_Grate_Floor` | Industrial Floor | 20 | 1 kg | Flooring with an industrial feel. |
| `Metal_Grate_Stairs` | Industrial Stairs | 20 | 1 kg | Stairs with an industrial feel. |
| `Wood_Floor_Refined_Curved` | Interior Curved Wood Floor | 20 | 0.5 kg | Light wooden flooring, best used internally. |
| `Interior_Wood_Beam` | Interior Wood Beam | 20 | 0.5 kg | Anchors structures to the ground for higher building. |
| `Wood_Door_Refined` | Interior Wood Door | 20 | 1 kg | A light wooden door, best suited to internal use. |
| `Wood_Floor_Refined` | Interior Wood Floor | 20 | 0.5 kg | Light wooden flooring, best used internally. |
| `Wood_Railing_Gate_Refined` | Interior Wood Gate | 20 | 1 kg | A light wooden railing gateway for interior use. |
| `Refined_Halfpiece` | Interior Wood Halfpieces | 20 | 0.25 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Refined_Half_Pitch` | Interior Wood Halfpitches | 20 | 0.25 kg | Shallow-sloped roof building elements. |
| `Interior_Wood_Ladder` | Interior Wood Ladder | 20 | 0.5 kg | A ladder for internal use. |
| `Wood_Railing_Refined` | Interior Wood Railing | 20 | 1 kg | A light wooden railing for internal construction. |
| `Wood_Railing_Gate_Refined_V2` | Interior Wood Railing Gate | 20 | 1 kg | A light wooden railing for internal construction, with a gate for easy access. |
| `Wood_Ramp_Refined` | Interior Wood Ramp | 20 | 0.5 kg | A light ramp, best used internally. |
| `Wood_TrapDoor_Refined` | Interior Wood Trapdoor | 20 | 1 kg | A light wooden hatch. |
| `Wood_Wall_Refined` | Interior Wood Wall | 20 | 0.5 kg | A light wooden wall, best used internally. |
| `Wood_Wall_Angle_Refined` | Interior Wood Wall Angled | 20 | 0.5 kg | Angular inserts for interior construction. |
| `Leather_Curtain_Door` | Leather Curtain Door | 20 | 1 kg | A heavily curtained doorway. |
| `Leather_Curtain_Window` | Leather Curtain Window | 20 | 1 kg | Heavy duty leather curtains. |
| `Limestone_Advanced_Beam_Set` | Limestone Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Limestone_Beam` | Limestone Beam | 20 | 5 kg | A beam that provides both style and function. |
| `Limestone_Curved_Set` | Limestone Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Limestone_Diagonal_Curved_Wall_Angles` | Limestone Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Limestone_Diagonal_Set` | Limestone Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Limestone_Floor` | Limestone Floor | 20 | 5 kg | A solid and reliable foundation. |
| `Limestone_Frame` | Limestone Frame | 20 | 5 kg | A sturdy frame to build with. |
| `Limestone_Halfpiece` | Limestone Halfpieces | 20 | 5 kg | An elegant half-piece for your walls. |
| `Limestone_Half_Pitch` | Limestone Halfpitches | 20 | 5 kg | An elegant roofing option. |
| `Limestone_Ramp` | Limestone Ramp | 20 | 5 kg | An elegant option for any construction. |
| `Limestone_Roof_Corner` | Limestone Roof Corner | 20 | 5 kg | An elegant piece of roofing. |
| `Limestone_Roof_CurvedAngles` | Limestone Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Limestone_Wall` | Limestone Wall | 20 | 5 kg | An elegant base for your base. |
| `Limestone_Wall_Angle` | Limestone Wall Angled | 20 | 5 kg | An elegant angled option. |
| `Limestone_Wall_Curved` | Limestone Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `PlatinumWeave_Curtain_Door` | Reinforced Curtain Door | 20 | 1 kg | A reinforced fabric curtained doorway. |
| `PlatinumWeave_Curtain_Window` | Reinforced Curtain Window | 20 | 1 kg | Reinforced fabric window curtains. |
| `Reinforced_Door` | Reinforced Door | 20 | 1 kg | A heavy wooden door reinforced with iron bracing. |
| `Glass_Advanced_Beam_Set_Tempered` | Reinforced Glass Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Glass_Beam_Tempered` | Reinforced Glass Beam | 20 | 0.1 kg | Anchors structures to the ground for higher building. |
| `Glass_Curved_Set_Tempered` | Reinforced Glass Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Glass_Diagonal_Curved_Wall_Angles_Tempered` | Reinforced Glass Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Glass_Diagonal_Set_Tempered` | Reinforced Glass Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Glass_Door_Reinforced` | Reinforced Glass Door | 20 | 1 kg | A less delicate door. |
| `Glass_Floor_Tempered` | Reinforced Glass Floor | 20 | 0.1 kg | A fully transparent floor. |
| `Glass_Halfpiece_Tempered` | Reinforced Glass Halfpieces | 20 | 0.1 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Glass_Half_Pitch_Tempered` | Reinforced Glass Halfpitches | 20 | 0.1 kg | Shallow-sloped roof building elements. |
| `Glass_Ramp_Tempered` | Reinforced Glass Roof | 20 | 0.1 kg | A transparent roof piece or ramp. |
| `Glass_Roof_Corner_Tempered` | Reinforced Glass Roof Corner | 20 | 0.1 kg | A transparent insert for angled roofs. |
| `Glass_Roof_CurvedAngles_Tempered` | Reinforced Glass Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Glass_Wall_Tempered` | Reinforced Glass Wall | 20 | 0.1 kg | A fully transparent, mullioned wall section. |
| `Glass_Wall_Angle_Tempered` | Reinforced Glass Wall Angled | 20 | 0.1 kg | Angular inserts for gables and other tilted designs. |
| `Glass_Wall_Curved_Tempered` | Reinforced Glass Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Glass_Window_Reinforced` | Reinforced Glass Window | 20 | 1 kg | A tempered single-pane glass window. |
| `Reinforced_Ladder` | Reinforced Ladder | 20 | 0.1 kg | A strong ladder, highly durable. |
| `Reinforced_Railing` | Reinforced Railing | 20 | 1 kg | Build a better balcony. |
| `Reinforced_Railing_Gate` | Reinforced Railing Gate | 20 | 1 kg | Build a better balcony. |
| `Reinforced_TrapDoor` | Reinforced Trapdoor | 20 | 1 kg | A braced and bolstered wooden trapdoor. |
| `Reinforced_Window` | Reinforced Window | 20 | 1 kg | A braced and bolstered wooden window. |
| `Homestead_Retaining_Wall` | Retaining Wall | 20 | 2 kg | Attaches to Dirt Foundation and Ramps to create a retaining wall. |
| `Sandworm_Beam` | Sandworm Beam | 20 | 0.5 kg | A beam that provides rustic style and function. |
| `Sandworm_Floor` | Sandworm Floor | 20 | 0.5 kg | A solid and reliable foundation. |
| `Sandworm_Halfpiece` | Sandworm Halfpieces | 20 | 0.5 kg | A basic half-piece for your walls. |
| `Sandworm_Half_Pitch` | Sandworm Halfpitches | 20 | 0.5 kg | A tidy roofing option. |
| `Sandworm_Roof_Corner` | Sandworm Roof Corner | 20 | 0.5 kg | A resilient piece of roofing. |
| `Sandworm_Ramp` | Sandworm Roof/Ramp | 20 | 0.5 kg | A solid option for any construction. |
| `Sandworm_Wall` | Sandworm Wall | 20 | 0.5 kg | A well-constructed base for your base. |
| `Sandworm_Wall_Angle` | Sandworm Wall Angled | 20 | 0.5 kg | A sturdy angled option. |
| `Scoria_Advanced_Beam_Set` | Scoria Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Scoria_Beam` | Scoria Beam | 20 | 2.5 kg | A beam that provides rustic style and function. |
| `ScoriaBrick_Advanced_Beam_Set` | Scoria Brick Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Scoria_Brick_Beam` | Scoria Brick Beam | 20 | 3 kg | A beam that provides both style and function. |
| `ScoriaBrick_Curved_Set` | Scoria Brick Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `ScoriaBrick_Diagonal_Curved_Wall_Angles` | Scoria Brick Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `ScoriaBrick_Diagonal_Set` | Scoria Brick Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Scoria_Brick_Floor` | Scoria Brick Floor | 20 | 3 kg | A solid and reliable foundation. |
| `Scoria_Brick_Halfpiece` | Scoria Brick Halfpieces | 20 | 3 kg | A fancy half-piece for your walls. |
| `Scoria_Brick_Roof_Half_Pitch` | Scoria Brick Halfpitches | 20 | 3 kg | A cosy roofing option. |
| `Scoria_Brick_Ramp` | Scoria Brick Ramp | 20 | 3 kg | A solid option for any construction. |
| `Scoria_Brick_Roof_Corner` | Scoria Brick Roof Corner | 20 | 3 kg | A resilient piece of roofing. |
| `ScoriaBrick_Roof_CurvedAngles` | Scoria Brick Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Scoria_Brick_Wall` | Scoria Brick Wall | 20 | 3 kg | A well-constructed base for your base. |
| `Scoria_Brick_Wall_Angle` | Scoria Brick Wall Angle | 20 | 3 kg | A sturdy angled option. |
| `ScoriaBrick_Wall_Curved` | Scoria Brick Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Scoria_Curved_Set` | Scoria Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Scoria_Diagonal_Curved_Wall_Angles` | Scoria Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Scoria_Diagonal_Set` | Scoria Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Scoria_Floor` | Scoria Floor | 20 | 5 kg | A solid and reliable foundation. |
| `Scoria_Frame` | Scoria Frame | 20 | 5 kg | A sturdy frame to build with. |
| `Scoria_Halfpiece` | Scoria Halfpieces | 20 | 2.5 kg | A basic half-piece for your walls. |
| `Scoria_Half_Pitch` | Scoria Halfpitches | 20 | 2.5 kg | A tidy roofing option. |
| `Scoria_Roof_Corner` | Scoria Roof Corner | 20 | 5 kg | A resilient piece of roofing. |
| `Scoria_Roof_CurvedAngles` | Scoria Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Scoria_Ramp` | Scoria Roof/Ramp | 20 | 5 kg | A solid option for any construction. |
| `Scoria_Wall` | Scoria Wall | 20 | 5 kg | A well-constructed base for your base. |
| `Scoria_Wall_Angle` | Scoria Wall Angled | 20 | 5 kg | A sturdy angled option. |
| `Scoria_Wall_Curved` | Scoria Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Clay_Brick_Door` | Steel Barred Door | 20 | 1 kg | A sturdy elegant looking door. |
| `Clay_Brick_Railing` | Steel Barred Railing | 20 | 1 kg | A sturdy elegant looking Railing. |
| `Clay_Brick_Railing_Gate` | Steel Barred Railing Gate | 20 | 1 kg | A sturdy elegant looking Railing Gate. |
| `Clay_Brick_TrapDoor` | Steel Barred Trapdoor Hatch | 20 | 1 kg | A sturdy elegant looking trapdoor. |
| `Clay_Brick_Window` | Steel Barred Window | 20 | 1 kg | A sturdy elegant looking window. |
| `Metal_Grate_Building` | Steel Building Kit | 20 | 1 kg | Grating with an industrial feel. |
| `Concrete_Roof_Corner` | Steel Roofing | 20 | 5 kg | A collection of Steel Roofing pieces. |
| `Stone_Advanced_Beam_Set` | Stone Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Stone_Beam` | Stone Beam | 20 | 2.5 kg | Anchors structures to the ground for much higher building. |
| `StoneBrick_Advanced_Beam_Set` | Stone Brick Advanced Beams | 20 | 5 kg | An advanced set of beams for use with diagonal and curved pieces. |
| `Stone_Brick_Beam` | Stone Brick Beam | 20 | 2.5 kg | A beam that provides both style and function. |
| `StoneBrick_Curved_Set` | Stone Brick Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `StoneBrick_Diagonal_Curved_Wall_Angles` | Stone Brick Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `StoneBrick_Diagonal_Set` | Stone Brick Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Stone_Brick_Floor` | Stone Brick Floor | 20 | 2.5 kg | A solid and reliable foundation. |
| `Stone_Brick_Halfpiece` | Stone Brick Halfpieces | 20 | 2.5 kg | A homely half-piece for your walls. |
| `Stone_Brick_Roof_Half_Pitch` | Stone Brick Halfpitches | 20 | 2.5 kg | A cosy roofing option. |
| `Stone_Brick_Ramp` | Stone Brick Ramp | 20 | 2.5 kg | A solid option for any construction. |
| `Stone_Brick_Roof_Corner` | Stone Brick Roof Corner | 20 | 2.5 kg | A resilient piece of roofing. |
| `StoneBrick_Roof_CurvedAngles` | Stone Brick Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Stone_Brick_Wall` | Stone Brick Wall | 20 | 2.5 kg | A well-constructed base for your base. |
| `Stone_Brick_Wall_Angle` | Stone Brick Wall Angle | 20 | 2.5 kg | A sturdy angled option. |
| `StoneBrick_Wall_Curved` | Stone Brick Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Stone_Curved_Set` | Stone Curved Buildings | 20 | 5 kg | A set of cross-tile curved pieces. |
| `Stone_Diagonal_Curved_Wall_Angles` | Stone Curved Wall Angles | 20 | 5 kg | A set of cross-tile curved walls in various angles. |
| `Stone_Diagonal_Set` | Stone Diagonal Buildings | 20 | 5 kg | A set of cross-tile diagonal pieces. |
| `Stone_Floor` | Stone Floor | 20 | 5 kg | Roughly hewn flagstones, unlikely to burn. |
| `Stone_Frame` | Stone Frame | 20 | 5 kg | A heavy stone foundation, extends height and stability of constructions. |
| `Stone_Halfpiece` | Stone Halfpieces | 20 | 2.5 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Stone_Half_Pitch` | Stone Halfpitches | 20 | 2.5 kg | Shallow-sloped roof building elements. |
| `Stone_Roof_Corner` | Stone Roof Corner | 20 | 5 kg | A robust insert for angled roofs. |
| `Stone_Roof_CurvedAngles` | Stone Roof Curved Angle | 20 | 5 kg | A set of curved roof pieces to place over or under curved wall angles. |
| `Stone_Ramp` | Stone Roof/Ramp | 20 | 5 kg | A sturdy stone ramp or roof to resist the elements. |
| `Stone_Wall` | Stone Wall | 20 | 5 kg | Build stronger structures, unthreatened by fire. |
| `Stone_Wall_Angle` | Stone Wall Angled | 20 | 5 kg | Stone half-gables. |
| `Stone_Wall_Curved` | Stone Wall/Roof Curved | 20 | 5 kg | Curved versions of the wall angles, for use underneath curved roofs. |
| `Thatch_Beam` | Thatch Beam | 20 | 0.1 kg | Anchors structures to the ground for higher building. |
| `Thatch_Door` | Thatch Door | 20 | 1 kg | An easily crafted door. |
| `Thatch_Floor` | Thatch Floor | 20 | 0.1 kg | A lightweight, quickly crafted floor piece. |
| `Thatch_Halfpiece` | Thatch Halfpieces | 20 | 0.1 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Thatch_Half_Pitch` | Thatch Halfpitches | 20 | 0.1 kg | Shallow-sloped roof building elements. |
| `Thatch_Ladder` | Thatch Ladder | 20 | 0.1 kg | An easily craftable ladder. |
| `Thatch_Railing` | Thatch Railing | 20 | 1 kg | Light, easily crafted railings. |
| `Thatch_Railing_Gate` | Thatch Railing Gate | 20 | 1 kg | Light, easily crafted railings with a gate. |
| `Thatch_Roof_Corner` | Thatch Roof Corner | 20 | 0.1 kg | A lightweight insert for angled roofs. |
| `Thatch_Ramp` | Thatch Roof/Ramp | 20 | 0.1 kg | A light, easily crafted ramp for roofing or access. |
| `Thatch_TrapDoor` | Thatch Trapdoor | 20 | 1 kg | A thatch hatch. |
| `Thatch_Wall` | Thatch Wall | 20 | 0.1 kg | Lightweight walls, doorways and windows (Hold 'R' for variants). |
| `Thatch_Wall_Angle` | Thatch Wall Angled | 20 | 0.1 kg | Light, easily crafted gables. |
| `Thatch_Window` | Thatch Window | 20 | 1 kg | An easily crafted, openable window. |
| `Wood_Beam` | Wood Beam | 20 | 0.5 kg | Anchors structures to the ground for higher building. |
| `Wood_Door` | Wood Door | 20 | 1 kg | A simply built wooden door. |
| `Wood_Floor` | Wood Floor | 20 | 0.5 kg | Rugged timber flooring, stronger if supported by beams. |
| `Wood_Halfpiece` | Wood Halfpieces | 20 | 0.5 kg | Half- and quarter-sized building elements for detailed construction work. |
| `Wood_Half_Pitch` | Wood Halfpitches | 20 | 0.1 kg | Shallow-sloped roof building elements. |
| `Wood_Ladder` | Wood Ladder | 20 | 0.1 kg | A rudimentary ladder, lashed together with fiber. |
| `Wood_Railing` | Wood Railing | 20 | 1 kg | A rough, but serviceable wooden railing. |
| `Wood_Railing_Gate` | Wood Railing Gate | 20 | 1 kg | A rough, but serviceable wooden railing with a gate. |
| `Wood_Roof_Corner` | Wood Roof Corner | 20 | 0.5 kg | A roughly cut insert for angled roofs. |
| `Wood_Ramp` | Wood Roof/Ramp | 20 | 0.5 kg | A basic wooden ramp or roof. |
| `Wood_TrapDoor` | Wood Trapdoor | 20 | 1 kg | A rough wooden hatch. |
| `Wood_Wall` | Wood Wall | 20 | 0.5 kg | A roughly made wall, window or doorway (Hold 'R' for variants). |
| `Wood_Wall_Angle` | Wood Wall Angled | 20 | 0.5 kg | Angular inserts for gables and other tilted designs. |
| `Wood_Window` | Wood Window | 20 | 1 kg | Open to let Icarus in, close to keep it out. |

## Crafting Benches & Stations

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Advanced_Armor_Bench` | Advanced Textiles Bench | 1 | 20 kg | Craft and assemble advanced protective items and garments. |
| `Alteration_Bench` | Alteration Bench | 1 | 20 kg | A bench with built-in drill press for crafting attachments and a workspace for altering Items. |
| `Anvil_Bench` | Anvil Bench | 1 | 20 kg | Heavyweight work surface for iron and steel tools, using ingots smelted in their appropriate furnaces. |
| `Gold_Candle` | Art Deco Candlestick | 1 | 0.1 kg | A gilded candlestick that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Water_Purifier_T1_Ground` | Basic Rainwater Purifier | 1 | 1 kg | A simple water purifier that collects and purifies rainwater. |
| `Water_Purifier_T1_Water` | Basic Water Purifier | 1 | 1 kg | A simple water purifier that can be placed into a body of water to create filtered water. |
| `Brazier` | Brazier | 1 | 1.75 kg | An easily crafted, open source of light. |
| `Brutalist_Candle` | Brutalist Candlestick | 1 | 1 kg | A robust candlestick crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Butchery_Bench` | Butchery Bench | 1 | 20 kg | A modular workspace for working with all kinds of meat products. |
| `Carpentry_Bench` | Carpentry Bench | 1 | 20 kg | Workbench and tools for advanced wooden crafting. |
| `Carved_Candle` | Carved Wood Candlestick | 1 | 1 kg | A finely crafted candlestick. |
| `FieldGuide_Character` | Character Crafting | 1 | 0.1 kg | Characters can craft basic equipment necessary for survival. |
| `Eden_NPC_Fisher` | Chief Fisheries Officer Dunski | 1 | 20 kg | UDA assigned Specialist who deals in all manner of Aquatic Life on Icarus. Will buy Fish. |
| `Cooking_Station` | Cooking Station | 1 | 2 kg | A food preparation and butchering bench. |
| `Cooking_Station_V2` | Cooking Station | 1 | 2 kg | A food preparation and butchering bench. |
| `Crafting_Bench` | Crafting Bench | 1 | 20 kg | A sturdy construction bench, though useless without shelter. |
| `Eden_NPC_Farmer` | Cultivation Specialist Henrickson | 1 | 20 kg | UDA assigned Specialist who deals in all manner of Plants growable on Icarus. Will buy Crops. |
| `Rustic_Decoration_Bench` | Decoration Bench | 1 | 20 kg | A bench for crafting decorations from a range of tech levels. |
| `Dehumidifier` | Dehumidifier | 1 | 20 kg | Powerful, portable protection against the effects of being underground. |
| `Drying_Rack` | Drying Rack | 1 | 1 kg | A rack for slowly drying various cuts of meat and curing leather. |
| `Filletting_Station` | Fishing Bench | 1 | 20 kg | A place to craft Rods and Lures and to fillet Fish that you've caught. |
| `Fishing_Bench` | Fishing Bench | 1 | 20 kg | A place to craft Rods and Lures and to fillet Fish that you've caught. |
| `Kit_Floor_Torch` | Floor Torch | 20 | 0.5 kg | A free-standing torch requiring sticks for fuel. |
| `Eden_NPC_Chef` | Food Shop | 1 | 20 kg | The Food shop of the Culinary Specialist. |
| `Sandworm_Trophy_Brazier_Large` | Full Sandworm Brazier | 1 | 5 kg | A complete Sandworm that has been skillfully turned into a brazier. |
| `Herbalism_Bench` | Herbalism Bench | 1 | 20 kg | Craft, create, concoct. |
| `Homestead_Kitchen_Butchery` | Homestead Butchery Bench | 1 | 20 kg | A modular workspace for working with all kinds of meat products. |
| `Homestead_Lamp_Ground` | Homestead Lamp Post | 5 | 5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Lantern` | Homestead Rustic Lamp | 5 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Sewing_Machine` | Homestead Sewing Machine | 1 | 30 kg | A rustic bench where you can craft and assemble various protective items and garments. |
| `Homestead_Wall_Candle` | Homestead Wall Candle | 5 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Lamp_Wall` | Homestead Wall Lamp | 5 | 2 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `IceBox` | Ice Box | 1 | 8 kg | Stores food at low temperatures when supplied with ice. |
| `Metal_Candle` | Industrial Candlestick | 1 | 10 kg | A sleek and minimalist metal candlestick. |
| `Kit_Machining_Bench` | Machining Bench | 1 | 25 kg | Upgrades your manufacturing abilities with basic machine tools. |
| `Masonry_Bench` | Masonry Bench | 1 | 20 kg | Tools for working and shaping stone. |
| `Kit_Mortar_And_Pestle` | Mortar and Pestle | 1 | 5 kg | A simple tool for crafting resins, pastes, medicines and more. |
| `Eden_NPC_Norex` | Norex Liaison 'Agent' | 1 | 20 kg | A Norex representative who deals in the trading of Biomass. Buys creature parts. |
| `Eden_NPC_Hunter` | Predator Control Specialist Liardet | 1 | 20 kg | UDA assigned Specialist who deals in all manner of Creatures within the area. Will buy Vestiges. |
| `Animal_Bench` | Ranching Station | 1 | 20 kg | Specialised bench for crafting saddles, troughs, carts and various feeds. |
| `Rustic_Candles` | Rustic Candles | 1 | 0.5 kg | A cluster of candles, with four variations. |
| `Salting_Station` | Salting Station | 1 | 20 kg | Can be used to preserve food, using salt. |
| `Sandworm_Trophy_Brazier` | Sandworm Brazier | 1 | 5 kg | A Sandworm head that has been skillfully turned into a brazier. |
| `Seed_Extractor` | Seed Extractor | 1 | 5 kg | A simple tool which grinds up fruit and vegetables and extracts their seeds. |
| `Kit_Skinning_Bench` | Skinning Bench | 1 | 20 kg | Fully processes animal carcasses for more resources. |
| `Prop_Mortar_And_Pestle` | Sterile Mortar & Pestle | 20 | 0.5 kg | A mortar and pestle used for grinding up elements. |
| `Armor_Bench` | Textiles Bench | 1 | 20 kg | Craft and assemble various protective items and garments. |
| `Trophy_Bench` | Trophy Bench | 1 | 20 kg | Taxidermy tools and mounting equipment. |
| `Kit_Wall_Torch` | Wall Torch | 20 | 0.5 kg | A mounted flame for adorning shelter walls. |
| `NPC_Rancher` | Wildlife Trader Mills | 1 | 20 kg | A Prospector who will buy and trade creatures and their products. |
| `Composter_Wood` | Wood Composter | 1 | 2 kg | Change your trash into Fertilizer with this simple composter. Items placed in this device will spoil at an accelerated rate. |

## Deployables & Defenses

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Mission_Sonic_Disrupter` | Acoustic Cavitation Cannon | 1 | 1 kg | An experimental device for projecting densely clustered micro-shockwaves in a gas medium. |
| `Advanced_Fishing_Trap` | Advanced Fishing Trap | 1 | 1 kg | An advanced trap that can catch all types of fish. |
| `Advanced_Exotic_Delivery_Interface` | Advanced Orbital Exchange Interface | 1 | 25 kg | An Orbital Exchange that is able to direct the exchange pods to an exact location. |
| `Bait` | Animal Bait | 5 | 0.05 kg | A highly 'fragrant' animal lure. |
| `Animal_Bed` | Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Animal_Bed_Nesting` | Animal Nesting Bed | 1 | 1.5 kg | Can be used by animals to speed up the gestation process. |
| `Collectable_Audio_Log` | Audio Log | 1 | 0.5 kg | A note written by someone. Right click to read. |
| `Basic_Fishing_Trap` | Basic Fishing Trap | 1 | 1 kg | A simple trap that can catch Basic Low Quality Fish |
| `Bed_Bedroll` | Bedroll | 1 | 1 kg | Once placed in shelter, a bed can be set as a respawn location. Can also be used to sleep through the night. |
| `Beehive_BreedingCenter` | Beehive Breeding Center | 1 | 5 kg | A Breeding Center that attaches to a beehive that provides the facilities for a Queen Bee to produce Worker Bees. |
| `Beehive_Extractor` | Beehive Extractor | 1 | 5 kg | An extractor that attaches to a beehive that can process Honeycomb into Honey and Beeswax. |
| `Animal_Bed_Tusker` | Black Tusker Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Black_Wolf_Trap` | Black Wolf Claw Trap | 1 | 0.1 kg | A trap that snap's shut to damage creatures that walk within range. |
| `Debug_Target` | Bone | 100 | 0.01 kg | Useful for crafting basic tools and weapons. |
| `Bramble` | Bramble Bush | 20 | 1 kg | Can be deployed, but not picked up |
| `Mission_Bull` | Bull | 10 | 0.1 kg | Trained by the Eris Inquisition for Eden. |
| `Target_Bullseye` | Bullseye Target | 1 | 12.5 kg | Can be used to test out Ranged Damage Per Second. |
| `Animal_Bed_Burlap` | Burlap Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Mission_Device` | C0NT4CT Device | 1 | 10 kg | Certified Online Network Transmitter for Contractor Tasking. Allows contact to Orbital station SMPL3 Missions and Operations. |
| `Mission_Device_EDEN` | C0NT4CT Device | 1 | 10 kg | Certified Online Network Transmitter for Contractor Tasking. Allows contact to Orbital station SMPL3 Missions and Operations. |
| `Captured_Juvenile_Bear` | Captured Bear Cub | 1 | 5 kg | A Bear Cub that was captured by a UDA Specialist. |
| `Cat_Bowl_Food` | Cat Food Bowl | 1 | 0.5 kg | A simple bowl to fill with food for your cat. |
| `Cat_Bowl_Water` | Cat Water Bowl | 1 | 0.5 kg | A simple bowl to fill with water for your cat. |
| `Nesting_Box` | Chicken Nesting Box | 1 | 1.5 kg | Place an egg into this nest to hatch a chicken egg. Hatching speed will increase if a chicken sits on the egg. |
| `Raw_Wood_Sign` | Classic Rustic Sign | 20 | 0.5 kg | A charming sign to display information on. |
| `Fortification_Concrete_Gate` | Concrete Gate Fortification | 20 | 4 kg | A solid gate which can be used to create a fortified encampment. |
| `Fortification_Concrete_Platform` | Concrete Platform Fortification | 20 | 4 kg | A wall attachment that allows you to look over the top of your wall safely. |
| `Fortification_Concrete_Spikes` | Concrete Spikes Fortification | 20 | 4 kg | Attachment for fortification walls that damage creatures who attack. |
| `Fortification_Concrete_Walkway` | Concrete Walkway Fortification | 20 | 4 kg | A walkway and ramp set for the concrete fortification walls. |
| `Fortification_Concrete_Wall` | Concrete Wall Fortification | 20 | 4 kg | A solid concrete wall fortification. |
| `Landmine_Freeze` | Cryo Landmine | 1 | 1 kg | Place to Trigger and Arm. |
| `Dead_Ape` | Dead Ape | 10 | 0.1 kg | Killed by Something Nearby. |
| `Dead_Colonist` | Dead Colonist | 10 | 0.1 kg | The remains of a colonist. |
| `Dead_Miner` | Dead Miner | 10 | 0.1 kg | Mining is a Dangerous Career. |
| `Dead_Researcher` | Dead Researcher | 10 | 0.1 kg | Not all experiments work out. |
| `Dirt_Mound` | Dirt Mound | 10 | 0.25 kg | A place to plant crops. Fully-grown crops left too long will eventually wither and only provide spoiled plants. |
| `Dog_Bowl_Food` | Dog Food Bowl | 1 | 0.5 kg | A simple bowl to fill with food for your dog. |
| `Dog_Bowl_Water` | Dog Water Bowl | 1 | 0.5 kg | A simple bowl to fill with water for your dog. |
| `EdenStation_OEI` | Eden Orbital Exchange Interface | 1 | 10 kg | Your only option for sending or receiving goods between Icarus and orbit. |
| `Mission_Communication_Device_T4` | Encrypted Satellite Upgrade | 1 | 10 kg | An upgrade for the C0NT4CT Device that will allow access to encrypted missions. |
| `Dead_EI_Agent` | Eris Inquisition Agent | 10 | 0.1 kg | Fallen in the line of duty. |
| `Mission_Ethanol` | Ethanol | 30 | 1 kg | Industrial Chemicals for Experimentation. |
| `Mission_Examination_Table` | Examination Table | 1 | 10 kg | A Table for Specimens to be Placed and Examined. |
| `Food_Trough` | Food Trough | 1 | 3 kg | A basic trough to provide food for juvenile and tamed creatures. Accepts most fresh fruits and vegetables. |
| `Survey_Radar` | Geo-Station | 1 | 2 kg | A portable microwave GPR system with a laser networking feature. |
| `Food_Trough_Glass` | Glass Food Trough | 1 | 3 kg | A Glass feeder that allows multiple creatures to eat from at once |
| `Animal_Bed_Heated` | Heated Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Hitching_Post` | Hitching Post | 5 | 0.5 kg | A small structure that allows you to hitch animals to it. |
| `Faction_Mission_AquaScanner` | Hydro-scanner | 1 | 8 kg | A multi-purpose water monitoring, sampling and analysis station. |
| `Landmine_Burn` | Incendiary Landmine | 1 | 1 kg | Place to Trigger and Arm. |
| `Mission_Communication_Device_T3` | Infrasonic Relay Upgrade | 1 | 10 kg | An upgrade for the C0NT4CT Device that will allow access to encoded missions. |
| `Interior_Wood_Cupboard` | Interior Wood Cupboard | 1 | 8 kg | A place to keep items, gear and the rest. |
| `Kit_Metal_Cupboard` | Iron Cupboard | 1 | 12 kg | A robust storage solution. |
| `Animal_Bed_Leopard` | Jaguar Buffalo Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Kitchen_Corner_Bench` | Kitchen Corner Bench | 1 | 1 kg | Can be used to make unique kitchen designs. |
| `Kitchen_Storage` | Kitchen Storage Block | 1 | 10 kg | A compact module for all your kitchen storage needs. |
| `Collectable_Laptop` | Laptop | 1 | 2.5 kg | A Laptop containing sensitive information. |
| `Beehive_Expansion2` | Large Beehive Expansion | 1 | 5 kg | An expansion for your beehive that will increase its inventory space even further. |
| `ResearchCrate` | Large Crate of Research | 1 | 35 kg | A large collection of research. |
| `Food_Trough_Large` | Large Food Trough | 1 | 3 kg | A basic wooden feeder that allows multiple creatures to eat from at once |
| `Laser_Tripwire_Enemy` | Laser Tripwire | 20 | 1 kg | Explodes when the laser is broken. |
| `Lava_Hunter_Mine` | Lava Hunter Bomber Mine | 1 | 1 kg | When placed will break open Lava Hunter Eggs and Release Bombers. |
| `Layered_Plating` | Layered Plating | 1 | 90 kg | Layered metal plates for protection. |
| `LightningRod_Basic` | Lightning Rod | 1 | 2 kg | Channels lightning strikes safely toward the ground, saving structures from fiery destruction. |
| `Collectable_Logbook` | Log Book | 1 | 0.5 kg | A note written by someone. Right click to read. |
| `Chicken_Coop_Red` | Luxury Chicken Coop | 1 | 15 kg | A state of the art coop that chickens can go to feel safe, and lay eggs. |
| `Kiwi_Nest` | Makeshift Kiwi Nest | 1 | 1 kg | A hastily built kiwi nest for establishing a new colony on Icarus. |
| `Landmine` | Makeshift Landmine | 20 | 1 kg | Place to Trigger and Arm. |
| `Landmine_Enemy` | Makeshift Landmine | 20 | 1 kg | Place to Trigger and Arm. |
| `MakeshiftRadio` | Makeshift Radio | 1 | 10 kg | A makeshift radio for basic offworld communication. |
| `Mission_Makeshift_Beacon` | Makeshift Radio Amplifier | 1 | 10 kg | — |
| `Advanced_Kitchen_Corner_Bench` | Marble Kitchen Corner Bench | 1 | 1 kg | Can be used to make unique kitchen designs. |
| `Advanced_Kitchen_Storage` | Marble Kitchen Storage | 1 | 20 kg | The best cabinets this planet can offer. |
| `Interior_Wood_Crate_Medium` | Medium Interior Wood Crate | 1 | 4 kg | A storage unit for items and gear. |
| `Metal_Crate_Medium` | Medium Iron Crate | 1 | 6 kg | A strong, generous storage unit. |
| `Wood_Crate_Medium` | Medium Wood Crate | 1 | 4 kg | Store, share and protect items and resources. |
| `Wood_Hedgehog_Medium` | Medium Wood Hedgehog | 20 | 2 kg | A medium sized hedgehog-style defensive structure. |
| `Food_Trough_Metal` | Metal Food Trough | 1 | 3 kg | A Metal feeder that allows multiple creatures to eat from at once |
| `Weapon_Rack_T3` | Metal Weapon Rack | 5 | 3 kg | A metal rack to display your weapons. |
| `Mission_Prototype_Laser` | MK-200 Weaponized Laser (Repaired) | 1 | 2 kg | The result of a makeshift repair. |
| `Mission_Monitoring_Pylon` | Monitoring Pylon | 1 | 2 kg | A pylon designed for monitoring nearby wildlife. |
| `Mission_Prototype_Printed_Crate` | MXC "Preservation" Crate | 1 | 2 kg | A 3D Printed Crate with an internal battery for keeping contents preserved. |
| `Raw_Wood_Sign_Trunk_A` | Natural Rustic Sign | 20 | 0.5 kg | A charming sign to display information on. |
| `Mission_Neurotoxic_Aerosol` | Neurotoxic Aerosol | 1 | 1.5 kg | A small canister of an aerosol which will tranquilize any creature in the surrounding area, primed for manual delivery. |
| `Collectable_Clipboard` | Note | 1 | 0.5 kg | A note written by someone. Right click to read. |
| `Collectable_Note` | Note | 1 | 0.5 kg | A note written by someone. Right click to read. |
| `Oil_Can` | Oil Can | 1 | 3 kg | Canister for refined oil storage. |
| `Exotic_Delivery_Interface` | Orbital Exchange Interface | 1 | 10 kg | Allows you to order a Delivery Pod for Exotic Retrieval |
| `Landmine_Poison` | Poison Gas Landmine | 1 | 1 kg | Place to Trigger and Arm. |
| `Poisoned_Bait` | Poisoned Animal Bait | 5 | 0.05 kg | A poison-laced animal lure. |
| `Portable_Beacon` | Portable Beacon | 1 | 10 kg | Displays a map marker when deployed. Prospectors can adjust the map markers icon and colour by interacting with it. |
| `Prebuilt_Spawn_Location` | Prebuilt Spawn Location | 20 | 0 kg | Spawn marker for NPCs created alongside prebuilt structures |
| `Dynamic_Mission_Beacon` | Prototype Portable Beacon | 1 | 10 kg | Displays a map marker when deployed. |
| `Prototype_Boss_Tracker` | Prototype Threat Tracker | 1 | 10 kg | Certain large threats will be displayed on your map with this item if nearby. |
| `Trail_Beacon` | Prototype Trail Beacon | 100 | 0.5 kg | A beacon to assist you in creating a breadcrumb trail to find your way back out of uncharted territory. |
| `Beacon_Tool` | Prototype Trail Beacon Tool | 1 | 1 kg | A tool to drop beacons to assist you in your exploration of Icarus. |
| `Fortification_Stone_Platform` | Refined Wood Platform Fortification | 20 | 3 kg | A wall attachment that allows you to look over the top of your wall safely. |
| `Fortification_Stone_Spikes` | Refined Wood Spikes Fortification | 20 | 3 kg | Attachment for fortification walls that damage creatures who attack. |
| `Fortification_Stone_Walkway` | Refined Wood Walkway Fortification | 20 | 3 kg | A walkway and ramp set for the stone fortification walls. |
| `Animal_Bed_Emperor` | Regent Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `IceMammoth_Trap` | Rimetusk Snap Trap | 1 | 0.1 kg | Snaps shut and pins anything that is ensnared for a few seconds. |
| `Raw_Wood_Sign_Trunk_B` | Round Rustic Sign | 20 | 0.5 kg | A charming sign to display information on. |
| `Animal_Bed_Royal` | Royal Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Chicken_Coop` | Rustic Chicken Coop | 1 | 15 kg | A place that chickens can go to feel safe, and lay eggs. |
| `Food_Trough_Rustic` | Rustic Food Trough | 1 | 3 kg | A Rustic looking feeder that allows multiple creatures to eat from at once |
| `Sandwyrm_Target` | Sandwyrm Queen Target | 1 | 0.25 kg | A training dummy made out of Sandwyrm plating. |
| `Sandwyrm_Throne` | Sandwyrm Queen Throne | 1 | 2 kg | A seat fashioned from mandible plates and vertebrae. A grim trophy for contractors who enjoy a bit of dark comfort. |
| `Scorpion_Hedgehog_Medium` | Scorpion Hedgehog | 20 | 2 kg | A medium sized hedgehog-style defensive structure with poisonous stingers for extra damage. |
| `Scorpion_Trap_Medium` | Scorpion Pincer Trap | 20 | 1.5 kg | Similar to a bear trap, this is one device you do NOT want to stand on. Can be reset after activation. |
| `Seed` | Seed | 400 | 0.01 kg | Can be planted in a Dirt Mound or Crop Plot. |
| `Mission_Communication_Device_T2` | Short Range Radio | 1 | 10 kg | Interact to Receive a Mission From 'SMPL3' - Simplified Mission Prospector Liaison V3 |
| `Beehive_Expansion` | Small Beehive Expansion | 1 | 5 kg | An expansion for your beehive that will increase its inventory space. |
| `Brick_Sign_Small` | Small Clay Brick Sign | 20 | 1 kg | A clay brick sign to display information. |
| `Composite_Sign_Small` | Small Composite Sign | 20 | 1 kg | A composite sign to display information. |
| `Interior_Wood_Crate_Small` | Small Interior Wood Crate | 1 | 2 kg | A small storage unit for items. |
| `Interior_Wood_Cupboard_Small` | Small Interior Wood Cupboard | 1 | 2 kg | A small storage unit for items. |
| `Metal_Crate_Small` | Small Iron Crate | 1 | 3 kg | Strong protective storage for items. |
| `Metal_Cupboard_Small` | Small Iron Cupboard | 1 | 3 kg | Strong protective storage for items. |
| `Iron_Sign_Small` | Small Iron Sign | 20 | 1 kg | An iron sign to display information. |
| `Stone_Sign_Small` | Small Stone Sign | 20 | 1 kg | A stone sign to display information. |
| `Wood_Crate_Small` | Small Wood Crate | 1 | 2 kg | A modest wooden crate for storing small items. |
| `Wood_Cupboard_Small` | Small Wood Cupboard | 1 | 2 kg | A modest wooden cupboard for storing small items. |
| `Wood_Sign_Small` | Small Wood Sign | 20 | 0.5 kg | Places writeable signage. |
| `Snare_Trap` | Snare Trap | 1 | 2.5 kg | A unique device that allows you to bait and capture select wild animals that can slowly be tamed. Craft Baits at the Ranching Station. |
| `Animal_Bed_SnowLeopardSkin` | Snow Leopard Skin Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Stone_Cairn` | Stone Cairn | 1 | 30 kg | A pile of stones, which can mark a significant location for a prospector. |
| `Fortification_Stone_Gate` | Stone Gate Fortification | 20 | 3 kg | A large, strong stone gate fortification which can be opened and closed. |
| `ResourceStack_Stone` | Stone Pile | 1 | 60 kg | A pile of stones. |
| `Fortification_Stone_Wall` | Stone Wall Fortification | 20 | 3 kg | A solid stone wall fortification. |
| `Animal_Bed_Striker` | Striker Terrenus Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Tackle_Box` | Tackle Box | 1 | 5 kg | A place to store your Fishing Lures and latest catch. |
| `Target_DPSDummy` | Target Dummy | 1 | 12.5 kg | Can be used to test out Damage Per Second. |
| `Target_Dummy` | Target Dummy | 1 | 12.5 kg | Can be used to test out Damage Per Second. |
| `Landing_Pad_Prop` | TPS Landing Pad | 1 | 25 kg | Landing Pads used Exclusively by TPS. |
| `TriangulationBeacon` | Triangulation Beacon | 5 | 2 kg | A short range detection device used for triangulating biosignatures. |
| `Mission_Buffer` | Tris-EDTA Buffer | 30 | 1 kg | Industrial Chemicals for Experimentation. |
| `Prop_Dropship` | UDA Dropship | 1 | 1 kg | A certified UDA dropship. |
| `Mission_Explosive` | Unstable Prototype Explosive | 1 | 0.5 kg | An explosive device provided by the UDA for special operations. |
| `Mission_Explosive_Crafted` | Unstable Prototype Explosive | 1 | 0.5 kg | An explosive device crafted on Icarus. |
| `SurveyTransmitter_NoSnap` | Uplink Transmitter | 1 | 2 kg | A wideband, surface-to-orbit communication laser relay system. |
| `Survey_Transmitter` | Uplink Transmitter | 1 | 2 kg | A wideband, surface-to-orbit communication laser relay system. |
| `Vapour_Condenser` | Vapor Condenser | 1 | 5 kg | Can be placed over Enzyme Geysers across Icarus to condense vapor into exotics or condensed enzymes. WARNING: Attracts creatures while active. |
| `Landmine_Shock` | Volt Landmine | 1 | 1 kg | Place to Trigger and Arm. |
| `Water_Trough` | Water Trough | 1 | 3 kg | A simple, fillable trough to provide water for tamed creatures. Use a water container to fill, or let nature do its thing when it rains. |
| `WildSeed_Lily` | Wild Lily Seed | 100 | 0.01 kg | Grow your own. |
| `Animal_Bed_WolfSkin` | Wolfskin Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `Farming_CropPlot_T2_v2` | Wood Crop Plot | 10 | 2 kg | A general-purpose planter bed for your crops. Fully-grown crops left too long will eventually wither and only provide spoiled plants. |
| `Kit_Wood_Cupboard` | Wood Cupboard | 1 | 8 kg | A place to put necessities ... and the rest. |
| `Fortification_Wood_Gate` | Wood Gate Fortification | 20 | 2 kg | A large, strong wood gate fortification which can be opened and closed. |
| `ResourceStack_Wood` | Wood Pile | 1 | 60 kg | Stack and store wood. |
| `Fortification_Wood_Spikes` | Wood Spikes Fortification | 20 | 2 kg | A large collection of spiked defenses which can be mounted to fortification walls. |
| `Fortification_Wood_Walkway` | Wood Walkway Fortification | 20 | 2 kg | A walkway and ramp set for the wood fortification walls. |
| `Fortification_Wood_Wall` | Wood Wall Fortification | 20 | 2 kg | A large, strong wood wall fortification. |
| `Armour_Stand` | Wooden Armor Stand | 1 | 8 kg | A nicely carved stand where armor can be displayed. |
| `Bed_Interior_Wood` | Wooden Bed | 1 | 10 kg | Once placed in shelter, a bed can be set as a respawn location. Can also be used to sleep through the night. |
| `Homestead_Weapon_Rack` | Wooden Weapon Rack (Double) | 5 | 2 kg | A countryside-inspired decor feature that brings character to your home. Can hold up to two weapons. |
| `Homestead_Weapon_Rack_Single` | Wooden Weapon Rack (Single) | 5 | 2 kg | A countryside-inspired decor feature that brings character to your home. |
| `Animal_Bed_Zebra` | Zebra Animal Bed | 1 | 1.5 kg | Juvenile animals can use this as a designated sleeping spot |
| `DecalDeployable` | [DNT] Dev Deployable Decal | 100 | 0 kg | [DNT] Deployable Decals For Dev Bases |
| `Ashlands_Blocker` | [DNT] Man-made Barricade | 1 | 5 kg | [DNT] A large wooden barricade. Break it down if you dare venture into the Ashlands. Expect varied temperatures and a harsh dry atmosphere. |

## Decorations, Trophies & Vestiges

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Desert_Deer_Trophy` | Antelope Trophy | 1 | 2 kg | A mounted Antelope head. |
| `Desert_Deer_Head` | Antelope Vestige | 5 | 2 kg | A preserved memory of a once-great Antelope. |
| `Arctic_Scorpion_Trophy` | Arctic Scorpion Trophy | 1 | 2 kg | A mounted Arctic Scorpion head. |
| `Arctic_Scorpion_Head` | Arctic Scorpion Vestige | 5 | 2 kg | A preserved memory of a once-great Arctic Scorpion. |
| `Orka_Arctic_Trophy` | Arctic Skulk Trophy | 1 | 4 kg | A mounted Arctic Skulk head. |
| `Orka_Arctic_Head` | Arctic Skulk Vestige | 5 | 2 kg | A preserved memory of a great beast. |
| `Arctic_Bat_Trophy` | Arctic Vesper Trophy | 1 | 1 kg | A Trophy of a mutated bat like creature. |
| `Arctic_Bat_Head` | Arctic Vesper Vestige | 5 | 1 kg | What remains of a mutated bat-like creature. |
| `Desert_Striker_Trophy` | Arid Striker Trophy | 1 | 2 kg | A mounted Arid Striker head. |
| `Desert_Striker_Head` | Arid Striker Vestige | 5 | 1 kg | A preserved memory of a once-great Arid Striker. |
| `Gold_Table_10Seater` | Art Deco 10-Seater Table | 1 | 5 kg | A gilded table that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Living_Chair2` | Art Deco 2-Seater Couch | 1 | 5 kg | A gilded couch that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Living_Chair3` | Art Deco 3-Seater Couch | 1 | 5 kg | A gilded couch that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Table_6Seater` | Art Deco 6-Seater Table | 1 | 5 kg | A gilded table that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Bed` | Art Deco Bed | 1 | 10 kg | A gilded bed that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Bookshelf` | Art Deco Bookshelf | 1 | 10 kg | A gilded bookshelf that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Dining_Chair` | Art Deco Dining Chair | 1 | 5 kg | A gilded chair that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Dresser` | Art Deco Dresser | 1 | 5 kg | A gilded dresser that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Fireplace_Cap` | Art Deco Fireplace Cap | 1 | 5 kg | A gilded fireplace cap that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Fireplace_Ext` | Art Deco Fireplace Extension | 1 | 5 kg | A gilded fireplace extension that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Living_Chair` | Art Deco Lounge Chair | 1 | 5 kg | A gilded chair that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Nightstand` | Art Deco Nightstand | 1 | 5 kg | A gilded nightstand that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Partition` | Art Deco Partition | 1 | 5 kg | A gilded partition that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Table_Round` | Art Deco Round Table | 1 | 5 kg | A gilded table that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Rug` | Art Deco Rug | 1 | 5 kg | A gilded rug that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Safe` | Art Deco Safe | 1 | 5 kg | A gilded safe that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Sitting_Bench` | Art Deco Sitting Bench | 1 | 5 kg | A gilded bench that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Vase` | Art Deco Vase | 1 | 5 kg | A gilded vase that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Vault` | Art Deco Vault | 1 | 5 kg | A gilded vault that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Shelf_Wall` | Art Deco Wall Shelf | 1 | 5 kg | A gilded shelf that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Wall_Sign` | Art Deco Wall Sign | 1 | 5 kg | A gilded sign that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Gold_Wardrobe` | Art Deco Wardrobe | 1 | 5 kg | A gilded wardrobe that embodies the sleek, decorative essence of traditional Art Deco design. |
| `Ashen_Drake_Trophy` | Ashen Drake Trophy | 1 | 2 kg | A mounted Ashen Drake head. |
| `Ashen_Drake_Head` | Ashen Drake Vestige | 5 | 1 kg | A preserved memory of a once-great Ashen Drake. |
| `Homestead_BarnDoor` | Barn Door | 20 | 1 kg | A countryside-inspired decor feature that brings character to your home. |
| `Bunker_Base_Sign` | Base Sign | 5 | 5 kg | An old sign for a defunct base. |
| `ResearchEquipment_Centrifuge` | Battered Centrifuge | 5 | 4 kg | A Centrifuge brought from orbit. |
| `ResearchEquipment_LabDesk` | Battered Lab Desk | 1 | 12 kg | A simple Laboratory Desk brought from Orbit. |
| `ResearchEquipment_Microscope` | Battered Microscope | 5 | 3 kg | A Microscope brought from Orbit. |
| `ResearchEquipment_Flasks` | Battered Shaker | 5 | 2.5 kg | A Shaker brought from Orbit. |
| `Lab_Stool` | Battered Stool | 1 | 1.5 kg | A basic metal stool, a little worse for wear. |
| `ResearchEquipment_TestTubes` | Battered Test Tubes | 10 | 1 kg | Test Tubes brought from Orbit. |
| `Rug_Bear` | Bear Rug | 1 | 1 kg | A decorative bear skin. |
| `Bear_Trophy` | Bear Trophy | 1 | 4 kg | A mounted grizzly head. |
| `Bear_Head` | Bear Vestige | 5 | 2 kg | A preserved memory of a once-great Bear. |
| `Gas_Fireplace_Cap` | Biofuel Chimney Cap | 1 | 2 kg | Vents and extractor fans help clear up any smoke from your shoddily cooked meals. |
| `Gas_Fireplace_Ext` | Biofuel Chimney Extension | 1 | 6.5 kg | Wide metal tubing helps the smoke escape the hearth. |
| `Birdhouse` | Birdhouse | 1 | 1 kg | A small wooden nesting box designed as a decorative prop for enclosures and homesteads. |
| `Cat_Trophy_A3` | Black Cat Trophy | 1 | 2.5 kg | A preserved memory of your feline friend. |
| `Cat_Head_A3` | Black Cat Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Chicken_Trophy_A2` | Black Chicken Trophy | 1 | 1 kg | A expertly mounted Chicken. |
| `Chicken_Head_A2` | Black Chicken Vestige | 5 | 0.5 kg | A preserved memory of a feathered friend. |
| `Horse_Trophy_A2` | Black Horse Trophy | 1 | 2.5 kg | A heroically mounted Horse. |
| `Horse_Head_A2` | Black Horse Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Jaguar_Black_Trophy` | Black Jaguar Trophy | 1 | 2 kg | A mounted jaguar head. |
| `Jaguar_Black_Head` | Black Jaguar Vestige | 5 | 1 kg | A preserved memory of a once-great Black Jaguar. |
| `Bunny_Trophy_A2` | Black Long-Haired Bunny Trophy | 1 | 2.5 kg | A Mounted Bunny Head. |
| `Bunny_Head_A2` | Black Long-Haired Bunny Vestige | 5 | 1 kg | A preserved memory of a Bunny. |
| `Rug_AlphaWolf` | Black Wolf Rug | 1 | 1 kg | A decorative alpha wolf skin. |
| `Alphawolf_Trophy` | Black Wolf Trophy | 1 | 2 kg | A mounted alpha wolf head. |
| `Alphawolf_Head` | Black Wolf Vestige | 5 | 1 kg | A preserved memory of a once-great Alpha Wolf. |
| `Lizard_Trophy_A2` | Blue Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A2` | Blue Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Blueback_Trophy` | Blueback Trophy | 1 | 2 kg | A mounted Blueback head. |
| `Blueback_Head` | Blueback Vestige | 5 | 2 kg | A preserved memory of a once-great Blueback. |
| `Prop_Boardgame` | Boardgame | 20 | 1 kg | Something to pass the time on Icarus. |
| `Prop_Book` | Book | 20 | 0.5 kg | Something to pass the time on Icarus. |
| `Prop_Bookstack` | Bookstack | 20 | 1 kg | A collection of books. |
| `AlienFossil_Pottery` | Broken Pottery | 10 | 1 kg | An oddly-marked clay vessel, that has been damaged by something. |
| `Alpha_Sandworm_Statue_Bronze` | Bronze Alpha Sandworm Statue | 1 | 1 kg | A Sandworm in all its bronzed glory. |
| `Bear_Statue_Bronze` | Bronze Bear Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Cougar_Statue_Bronze` | Bronze Cougar Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Elephant_Statue_Bronze` | Bronze Elephant Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Hyena_Statue_Bronze` | Bronze Hyena Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Jaguar_Statue_Bronze` | Bronze Jaguar Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `PolarBear_Statue_Bronze` | Bronze Polar Bear Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Scorpion_Statue_Bronze` | Bronze Scorpion Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `SnowLeopard_Statue_Bronze` | Bronze Snow Leopard Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Fox_Trophy_A3` | Brown Fox Trophy | 1 | 2.5 kg | A mounted Fox Head. |
| `Fox_Head_A3` | Brown Fox Vestige | 5 | 1 kg | A preserved memory of a Fox. |
| `Horse_Trophy_A1` | Brown Horse Trophy | 1 | 2.5 kg | A heroically mounted Horse. |
| `Horse_Head_A1` | Brown Horse Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Dog_Trophy_D2_2` | Brown Laika Jumpsuit Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Trophy_D2_1` | Brown Laika Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_D2` | Brown Laika Vestige | 5 | 0.5 kg | A preserved memory of a once loyal companion. |
| `Tortoise_Trophy_A1` | Brown Tortoise Trophy | 1 | 2.5 kg | A Mounted Tortoise Head. |
| `Tortoise_Head_A1` | Brown Tortoise Vestige | 5 | 1 kg | A preserved memory of a Tortoise. |
| `Brutalist_Dining_Table_10` | Brutalist 10-Seater Table | 1 | 15 kg | A robust table crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Living_Couch_2` | Brutalist 2-Seater Couch | 1 | 10 kg | A robust couch crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Living_Couch_3` | Brutalist 3-Seater Couch | 1 | 12 kg | A robust couch crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Dining_Table_6` | Brutalist 6-Seater Table | 1 | 10 kg | A robust table crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Bed` | Brutalist Bed | 1 | 10 kg | A robust bed crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Bookshelf` | Brutalist Bookshelf | 1 | 15 kg | A robust bookshelf crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_CoffeeTable` | Brutalist Coffee Table | 1 | 5 kg | A robust table crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Dining_Chair` | Brutalist Dining Chair | 1 | 7 kg | A robust chair crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Cabinet` | Brutalist Display Cabinet | 1 | 10 kg | A robust cabinet crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Dresser` | Brutalist Dresser | 1 | 10 kg | A robust dresser crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Living_Chair` | Brutalist Lounge Chair | 1 | 7 kg | A robust chair crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Nightstand` | Brutalist Nightstand | 1 | 7 kg | A robust nightstand crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Dining_Table_Round` | Brutalist Octagonal Table | 1 | 10 kg | A robust table crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Bench_Sitting` | Brutalist Sitting Bench | 1 | 8 kg | A robust bench crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Stool` | Brutalist Stool | 1 | 5 kg | A robust stool crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Shelf_Wall` | Brutalist Wall Shelf | 1 | 5 kg | A robust shelf crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Brutalist_Wardrobe` | Brutalist Wardrobe | 1 | 15 kg | A robust wardrobe crafted from a base of coarse concrete embodying the raw, minimalist essence of brutalist design. |
| `Rug_Buffalo` | Buffalo Rug | 1 | 1 kg | A decorative buffalo skin. |
| `Buffalo_Trophy` | Buffalo Trophy | 1 | 2 kg | A mounted buffalo head. |
| `Buffalo_Head` | Buffalo Vestige | 5 | 1.5 kg | A preserved memory of a once-great Buffalo. |
| `Bull_Trophy` | Bull Trophy | 1 | 2 kg | A mounted Bull head. |
| `Bull_Head` | Bull Vestige | 5 | 1.5 kg | The remains of a mighty bull. |
| `Bunker_BunkBed` | Bunk Bed | 1 | 10 kg | Good for saving space and providing an adequate sleep environment. |
| `Prop_Burlap_Sack` | Burlap Sack | 20 | 1 kg | A Simple Burlap Sack. Anything could be inside. |
| `Butterfly_Hutch` | Butterfly Hutch | 1 | 1 kg | A decorative enclosure designed to house fluttering insects inside animal pens or gardens. |
| `Terrarium_B` | Cactus Terrarium | 1 | 0.5 kg | A decorative terrarium for your home. |
| `Calf_Trophy` | Calf Trophy | 1 | 2 kg | A mounted Calf head. |
| `Calf_Head` | Calf Vestige | 5 | 1.5 kg | What is left of a small friend. |
| `Prop_Cards` | Cards | 20 | 0.25 kg | Something to pass the time on Icarus. |
| `Carved_Chair_Living_2Seater` | Carved Wood 2-Seater Couch | 1 | 1 kg | A finely crafted couch for two people. |
| `Carved_Chair_Living_3Seater` | Carved Wood 3-Seater Couch | 1 | 1 kg | A finely crafted couch for three people. |
| `Carved_Chair_Living` | Carved Wood Armchair | 1 | 1 kg | A finely crafted armchair. |
| `Carved_Bed` | Carved Wood Bed | 1 | 10 kg | A finely crafted bed. |
| `Carved_Bookshelf` | Carved Wood Bookshelf | 1 | 1 kg | A finely crafted bookshelf. |
| `Carved_Display_Cabinet` | Carved Wood Cabinet | 1 | 1 kg | A finely crafted display cabinet. |
| `Carved_Chair_Dining` | Carved Wood Chair | 1 | 1 kg | A finely crafted chair. |
| `Carved_Coffee_Table` | Carved Wood Coffee Table | 1 | 1 kg | A finely crafted coffee table. |
| `Carved_Dresser` | Carved Wood Dresser | 1 | 1 kg | A finely crafted dresser. |
| `Carved_Table_10Seater` | Carved Wood Large Table | 1 | 1 kg | A finely crafted long table. |
| `Carved_Narrow_Wardrobe` | Carved Wood Narrow Wardrobe | 1 | 1 kg | A finely crafted narrow wardrobe. |
| `Carved_Nightstand` | Carved Wood Nightstand | 1 | 1 kg | A finely crafted nightstand. |
| `Carved_Table_Round` | Carved Wood Round Table | 1 | 1 kg | A finely crafted round table. |
| `Carved_Sitting_Bench` | Carved Wood Sitting Bench | 1 | 1 kg | A finely crafted bench. |
| `Carved_Stool` | Carved Wood Stool | 1 | 1 kg | A finely crafted stool. |
| `Carved_Table_6Seater` | Carved Wood Table | 1 | 1 kg | A finely crafted table. |
| `Carved_Wall_Shelf` | Carved Wood Wall Shelf | 1 | 1 kg | A finely crafted shelf. |
| `Carved_Wardrobe` | Carved Wood Wardrobe | 1 | 1 kg | A finely crafted wardrobe. |
| `Cave_Bat_Trophy` | Cave Vesper Trophy | 1 | 1 kg | A Trophy of a mutated bat like creature. |
| `Cave_Bat_Head` | Cave Vesper Vestige | 5 | 1 kg | What remains of a mutated bat-like creature. |
| `Caveworm_Trophy` | Caveworm Trophy | 1 | 2 kg | A mounted Caveworm head. |
| `Caveworm_Head` | Caveworm Vestige | 5 | 1 kg | A preserved memory of a once-great Caveworm. |
| `Prop_Centrifuge` | Centrifuge | 10 | 2 kg | A device that spins samples at high speeds to separate substances based on their density |
| `Chala_Trophy` | Chala Trophy | 1 | 2 kg | A mounted Chala head. |
| `Chala_Head` | Chala Vestige | 5 | 1 kg | A preserved memory of a once-great Chala. |
| `Chamios_Trophy` | Chamois Trophy | 1 | 2 kg | A mounted Chamois head. |
| `Chamios_Head` | Chamois Vestige | 5 | 1 kg | A preserved memory of a once-great Chamois. |
| `Painting_Dark` | Charcoal Framed Painting | 1 | 2 kg | A portrait painting on canvas with a charcoal frame. |
| `Checkered_Flag` | Checkered Flag | 1 | 5 kg | A Flag Pole with flag, made to withstand harsh conditions. |
| `Prop_Chemicals` | Chemicals | 30 | 1 kg | Industrial Chemicals for Experimentation. |
| `Chick_Trophy` | Chick Trophy | 1 | 2 kg | A mounted Chick. |
| `Chick_Head` | Chick Vestige | 5 | 0.5 kg | Once a little fuzz ball. |
| `Fireplace_Chimney_Cap` | Chimney Cap | 1 | 2 kg | The final step in a fireplace. |
| `Fireplace_Chimney_Cap_Half` | Chimney Cap Half | 1 | 2 kg | The final half-sized step in a fireplace. |
| `Fireplace_Chimney_Ext` | Chimney Extension | 1 | 6.5 kg | Send the smoke skyward. |
| `Dog_Trophy_A2` | Chocolate Labrador Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_A2` | Chocolate Labrador Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Prop_CleaningSupplies` | Cleaning Supplies | 10 | 1 kg | Industrial Strength Cleaning Supplies which can clean almost anything. |
| `Giant_Roach_Trophy` | Clicker Trophy | 1 | 4 kg | The mounted remains of a Clicker. |
| `Giant_Roach_Head` | Clicker Vestige | 5 | 1 kg | A preserved memory of a walking jellyfish. |
| `Prop_Clipboard` | Clipboard | 20 | 0.5 kg | Contains notes on Experiments and Observations. |
| `Desert_Mammoth_Trophy` | Columbian Mammoth Trophy | 1 | 2 kg | A mounted Columbian Mammoth head. |
| `Desert_Mammoth_Head` | Columbian Mammoth Vestige | 5 | 2 kg | A preserved memory of a once-great Columbian Mammoth. |
| `Prop_Container` | Container | 1 | 0.5 kg | A basic container for storing fluids. |
| `Geode_Lamp_Burst_Copper` | Copper Cluster Lamp | 1 | 1.5 kg | A gorgeous cluster geode lamp for your home. |
| `Geode_Lamp_Cut_Copper` | Copper Geode Lamp | 1 | 1.5 kg | A gorgeous raw geode lamp for your home. |
| `Geode_Lamp_Monolith_Copper` | Copper Monolith Lamp | 1 | 1.5 kg | A gorgeous monolith geode lamp for your home. |
| `Prop_Eden_Corkboard` | Corkboard | 20 | 1.5 kg | Contains notes and detailed diagrams of various things. |
| `Rug_Cougar` | Cougar Rug | 1 | 1 kg | A decorative cougar skin. |
| `Cougar_Trophy` | Cougar Trophy | 1 | 2 kg | A mounted cougar head. |
| `Cougar_Head` | Cougar Vestige | 5 | 1 kg | A preserved memory of a once-great Cougar. |
| `Cow_Trophy` | Cow Trophy | 1 | 2 kg | A mounted Cow head. |
| `Cow_Head` | Cow Vestige | 5 | 1.5 kg | What is left of a large friend. |
| `Crocodile_Trophy` | Crocodile Trophy | 1 | 2 kg | A mounted Crocodile head. |
| `Crocodile_Head` | Crocodile Vestige | 5 | 2 kg | A preserved memory of a once-great Crocodile. |
| `Prop_Cryogenic_Sample_Storage` | Cryogenic Sample Storage | 20 | 0.25 kg | Research canisters super cooled and filled with research samples. |
| `Bunker_Aircon` | Damaged Air Conditioning Unit | 1 | 5 kg | An old Air conditioning unit that is past its prime. |
| `Bunker_Antenna` | Damaged Communication Antenna | 1 | 5 kg | A non-functional antenna which was previously used in a communications network. |
| `Bunker_Prop` | Damaged Electrical Equipment | 5 | 5 kg | Equipment that was once used for something important. |
| `Bunker_SolarPanel` | Damaged Solar Panel | 1 | 5 kg | Once a fully functioning solar panel. |
| `Prop_Pipe2` | Dark Wall Pipes | 10 | 2 kg | Pipes that carry all sorts of wires and electrical elements. |
| `AlienFossil_Conch` | Decorative shell | 5 | 1 kg | A decorated conch shell etched with strange markings. |
| `Rug_Deer` | Deer Rug | 1 | 1 kg | A decorative deer skin. |
| `Deer_Trophy` | Deer Trophy | 1 | 2 kg | A mounted stag head. |
| `Deer_Head` | Deer Vestige | 5 | 1 kg | A preserved memory of a once-great Deer. |
| `Prop_Dissected_Roach` | Dissected Creature | 5 | 2 kg | The remains of a dissected creature. |
| `Prop_NPC_File` | Dossier | 10 | 0.5 kg | Information detailing specifics about various Eris Inquisition members. |
| `Drac_Trophy` | Drac Trophy | 1 | 2 kg | A mounted Drac head. |
| `Drac_Head` | Drac Vestige | 5 | 1 kg | A preserved memory of a once-great Drac. |
| `Chew_Trophy` | Draven Trophy | 1 | 4 kg | The mounted remains of a Draven. |
| `Chew_Head` | Draven Vestige | 5 | 1 kg | A preserved memory of a mighty camel. |
| `Dreadwing_Trophy` | Dreadwing Trophy | 1 | 2 kg | A mounted Dreadwing head. |
| `Dreadwing_Head` | Dreadwing Vestige | 5 | 0.5 kg | A preserved memory of a once-great Dreadwing. |
| `Mini_Hippo_Trophy` | Dribbo Trophy | 1 | 1 kg | Three mounted Dribbos, mounted for all to see. |
| `Mini_Hippo_Head` | Dribbo Vestige | 5 | 1 kg | A preserved memory of a unique creature. |
| `Tundra_Deer_Trophy` | Drosik Trophy | 1 | 4 kg | The mounted remains of a Drosik. |
| `Tundra_Deer_Head` | Drosik Vestige | 5 | 1 kg | A preserved memory of a kind deer. |
| `Raptor_Desert_Trophy` | Dune Raptor Trophy | 1 | 4 kg | A mounted Dune Raptor head. |
| `Raptor_Desert_Head` | Dune Raptor Vestige | 5 | 1 kg | A preserved memory of a ferocious beast. |
| `Electric_Fireplace_Cap` | Electric Chimney Cap | 1 | 2 kg | Vents and extractor fans help clear up any smoke from your shoddily cooked meals. |
| `Electric_Fireplace_Ext` | Electric Chimney Extension | 1 | 6.5 kg | Wide metal tubing helps the smoke escape the hearth. |
| `Elephant_Trophy` | Elephant Trophy | 1 | 2 kg | A mounted Elephant head. |
| `Elephant_Head` | Elephant Vestige | 5 | 2 kg | A preserved memory of a once-great Elephant. |
| `Prop_Magazine_Eden` | Elysium Magazine | 20 | 0.2 kg | Something to pass the time on Icarus. |
| `Prop_Enzyme_Vat` | Enzyme Vat | 10 | 5 kg | A huge vat filled with terraforming enzymes. |
| `Prop_Enzyme_Vat_Empty` | Enzyme Vat (Empty) | 10 | 5 kg | A huge vat previously filled with terraforming enzymes. |
| `Bunker_Locker` | Equipment Locker | 1 | 3 kg | A thin locker perfect for storing gear. |
| `Equix_Trophy` | Equix Trophy | 1 | 2 kg | A mounted Equix head. |
| `Equix_Head` | Equix Vestige | 5 | 1 kg | A preserved memory of a once-great Equix. |
| `Prop_Eye_Wash_Station` | Eye Wash Station | 10 | 5 kg | A quick station for when experiments go wrong. |
| `Faux_Rock_Arctic` | Faux Arctic Boulder | 5 | 5 kg | A lightweight, hollow rock replica crafted to provide natural-looking cover and enrichment inside animal enclosures. |
| `Faux_Rock_Desert` | Faux Desert Boulder | 5 | 5 kg | A lightweight, hollow rock replica crafted to provide natural-looking cover and enrichment inside animal enclosures. |
| `Faux_Rock_Forest` | Faux Forest Boulder | 5 | 5 kg | A lightweight, hollow rock replica crafted to provide natural-looking cover and enrichment inside animal enclosures. |
| `Faux_Log` | Faux Log | 5 | 5 kg | A sculpted synthetic log designed as a decorative shelter and enrichment prop for tamed animals. |
| `Faux_Rock_Mossy` | Faux Swamp Boulder | 5 | 5 kg | A lightweight, hollow rock replica crafted to provide natural-looking cover and enrichment inside animal enclosures. |
| `Faux_Rock_Volcanic` | Faux Volcanic Boulder | 5 | 5 kg | A lightweight, hollow rock replica crafted to provide natural-looking cover and enrichment inside animal enclosures. |
| `Prop_Filing_Cabinet` | Filing Cabinet | 5 | 10 kg | A metal cabinet full of old files. |
| `Bunker_ExtinguisherWallMount` | Fire Extinguisher Wall Mount | 1 | 1 kg | A wall mount for your fire extinguisher |
| `Prop_Poster_Fishing` | Fish Poster | 20 | 0.25 kg | Displays some of the Fish of Icarus |
| `Fish_Wall_Mount` | Fish Trophy Mount | 1 | 1 kg | You may display your favorite catch here for all to see. |
| `National_Flag` | Flag Pole | 1 | 5 kg | A Flag Pole with flag, made to withstand harsh conditions. |
| `Prop_Flask` | Flasks | 20 | 0.5 kg | Can store all manner of chemicals for experiments. |
| `Homestead_Flower_Pot_A` | Flower Pot Classic | 1 | 1.5 kg | Can be filled with flowers to help decorate. |
| `Homestead_Flower_Pot_E` | Flower Pot Round | 1 | 1.5 kg | Can be filled with flowers to help decorate. |
| `Homestead_Flower_Pot_C` | Flower Pot Round Large | 1 | 1.5 kg | Can be filled with flowers to help decorate. |
| `Homestead_Flower_Pot_B` | Flower Pot Short | 1 | 1.5 kg | Can be filled with flowers to help decorate. |
| `Homestead_Flower_Pot_D` | Flower Pot Tall | 1 | 1.5 kg | Can be filled with flowers to help decorate. |
| `Yeti_Trophy` | Frostfoot Trophy | 1 | 4 kg | A mounted Frostfoot head. |
| `Yeti_Head` | Frostfoot Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Sandworm_Trophy` | Full Sandworm Trophy | 1 | 5 kg | A complete sandworm, suspended for all to see. |
| `Ape_Fishing_Trap` | Garganutan Fishing Trap | 5 | 1 kg | A fishing trap crafted from the spoils of victory against a Garganutan. |
| `Ape_Trophy` | Garganutan Prime Trophy | 1 | 1 kg | A preserved specimen from a Garganutan that once lived on Icarus. |
| `Ape_Head` | Garganutan Prime Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Ape_Rug` | Garganutan Rug | 5 | 1 kg | A rug crafted from the spoils of victory against a Garganutan. |
| `Juvenile_Ape_Trophy` | Garganutan Trophy | 1 | 4 kg | A mounted Garganutan head. |
| `Juvenile_Ape_Head` | Garganutan Vestige | 5 | 1 kg | A preserved memory of a beast. |
| `Geothermal_Spider_Trophy` | Geothermal Spider Trophy | 1 | 4 kg | A mounted Geothermal Spider. |
| `Geothermal_Spider_Head` | Geothermal Spider Vestige | 5 | 1 kg | A preserved memory of a many legged creature. |
| `Dog_Trophy_B1` | German Shepherd Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_B1` | German Shepherd Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Lizard_Trophy_A9` | Ghost Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A9` | Ghost Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Scorpion_Boss_Trophy` | Giant Scorpion Trophy | 1 | 2 kg | A mounted Giant Scorpion head. |
| `Scorpion_Boss_Head` | Giant Scorpion Vestige | 5 | 5 kg | A preserved memory of a once-great Giant Scorpion. |
| `Painting_Gold_Wood` | Gilded Framed Painting | 1 | 2 kg | A portrait painting on canvas with a gold leaf frame. |
| `Snow_Slug_Trophy` | Glaci Trophy | 1 | 2 kg | A mounted genetically spliced Viscid head. |
| `Snow_Slug_Head` | Glaci Vestige | 5 | 1 kg | A preserved memory of a genetically spliced creature. |
| `Prop_Glass_Display_Cabinet` | Glass Display Cabinet | 5 | 10 kg | A Glass Cabinet for Displaying items. |
| `Geode_Lamp_Burst_Gold` | Gold Cluster Lamp | 1 | 1.5 kg | A gorgeous cluster geode lamp for your home. |
| `Geode_Lamp_Cut_Gold` | Gold Geode Lamp | 1 | 1.5 kg | A gorgeous raw geode lamp for your home. |
| `Geode_Lamp_Monolith_Gold` | Gold Monolith Lamp | 1 | 1.5 kg | A gorgeous monolith geode lamp for your home. |
| `Painting_Gold` | Golden Framed Painting | 1 | 2 kg | A large painting on canvas with a golden frame. |
| `Dog_Trophy_A1` | Golden Labrador Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_A1` | Golden Labrador Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Lizard_Trophy_A3` | Green Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A3` | Green Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Tortoise_Trophy_A4` | Green Tortoise Trophy | 1 | 2.5 kg | A Mounted Tortoise Head. |
| `Tortoise_Head_A4` | Green Tortoise Vestige | 5 | 1 kg | A preserved memory of a Tortoise. |
| `Lizard_Trophy_A4` | Grey Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A4` | Grey Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Cat_Trophy_A1` | Grey Tabby Cat Trophy | 1 | 2.5 kg | A preserved memory of your feline friend. |
| `Cat_Head_A1` | Grey Tabby Cat Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Tundra_Monkey_Trophy` | Gribbler Trophy | 1 | 3.5 kg | A mounted Gribbler head. |
| `Tundra_Monkey_Head` | Gribbler Vestige | 5 | 1 kg | A preserved memory of a Gribbler. |
| `Prop_UDA_Sign` | Group 15 Sign | 20 | 2 kg | A sign for Group 15 employees to adhere to. |
| `Prop_UDA_Sign_Defaced` | Group 15 Sign (Defaced) | 20 | 2 kg | A rudely defaced sign. |
| `Slug_Trophy_Coil` | Hammerhead Trophy Coil | 1 | 0.5 kg | A preserved specimen from a Hammerhead that once lived on Icarus. |
| `Slug_Trophy_Habitat` | Hammerhead Trophy Habitat | 1 | 0.5 kg | A preserved specimen from a Hammerhead that once lived on Icarus. |
| `Slug_Head` | Hammerhead Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Slug_Trophy_Vial` | Hammerhead Vial Trophy | 1 | 0.5 kg | A preserved specimen from a Hammerhead that once lived on Icarus. |
| `Scorpion_Boss_Trophy_Hanging` | Hanging Scorpion Trophy | 1 | 2 kg | A preserved Scorpion, that once lived on Icarus. |
| `Hay_Bale` | Hay Bale | 10 | 0.5 kg | A bundle of hay perfect for decorating. |
| `Prop_Propaganda_Sign` | Helpful UDA Sign | 20 | 2 kg | A helpful sign - brought to you by the UDA. |
| `Homestead_Cheese` | Homestead Aged Cheese | 10 | 0.2 kg | Who doesn't love cheese? |
| `Homestead_Butter_Churn` | Homestead Barrel Butter Churn | 10 | 2 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_BirdFeeder` | Homestead Bird Feeder | 5 | 5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Cabinet` | Homestead Cabinet | 1 | 10 kg | A simple cabinet, suitable for any cozy home. |
| `Homestead_Coffee_Grinder` | Homestead Coffee Grinder | 10 | 2 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Copper_Pot` | Homestead Copper Pot | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Cuckcoo_Clock` | Homestead Cuckcoo Clock | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Butter_Churn_Large` | Homestead Dash Butter Churn | 10 | 2 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Rocking_Chair_Double` | Homestead Double Rocking Chair | 1 | 10 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Fireplace_Bellows` | Homestead Fireplace Bellows | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Fireplace_Cap` | Homestead Fireplace Cap | 1 | 5 kg | A delightfully rustic fireplace cap, perfect for your cozy homestead. |
| `Homestead_Fireplace_Ext` | Homestead Fireplace Extension | 1 | 5 kg | A delightfully rustic fireplace extension, perfect for your cozy homestead. |
| `Homestead_Fireplace_Screen` | Homestead Fireplace Screen | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Fireplace_Tools` | Homestead Fireplace Tools | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_BirdBath_Gold` | Homestead Gold Bird Bath | 5 | 1.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Hanging_Meat` | Homestead Hanging Meat | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Cushion_B` | Homestead Hard Cushion | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Honey_Pot` | Homestead Honey Pot | 25 | 1 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_BirdBath_Iron` | Homestead Iron Bird Bath | 5 | 1.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Kitchen_Corner` | Homestead Kitchen Corner Bench | 1 | 1 kg | Can be used to make unique kitchen designs. |
| `Homestead_Kitchen_Storage` | Homestead Kitchen Storage Block | 1 | 10 kg | A compact module for all your kitchen storage needs. |
| `Homestead_Knitting_Decor` | Homestead Knitting Decor | 20 | 0.25 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Picnic_Table` | Homestead Picnic Table | 1 | 10 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Quilted_Bed` | Homestead Quilted Bed | 1 | 30 kg | A comfy quilted bed, made of perfectly stained wood. |
| `Homestead_Rocking_Chair_Single` | Homestead Rocking Chair | 1 | 5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Food_Silo` | Homestead Silo | 1 | 50 kg | Great storage place for large quantities of plants and food. |
| `Homestead_Soft_Sofa_Single` | Homestead Soft Armchair | 1 | 20 kg | A soft armchair which can be used to relax. |
| `Homestead_Cushion_A` | Homestead Soft Cushion | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Soft_Sofa_Double` | Homestead Soft Sofa | 1 | 40 kg | A soft sofa which can be used to relax. |
| `Homestead_Spinning_Wheel` | Homestead Spinning Wheel | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Swing_Chair` | Homestead Swing Chair | 1 | 20 kg | A Cosy Chair perfect for Decorating. |
| `Homestead_Vintage_Jar` | Homestead Vintage Jar | 25 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Homestead_Weather_Vane` | Homestead Weather Vane | 10 | 0.5 kg | A delightfully rustic piece of decor, perfect for your cozy homestead. |
| `Hopping_Creature_Trophy` | Hopper Trophy | 1 | 4 kg | The mounted remains of a Hopper. |
| `Hopping_Creature_Head` | Hopper Vestige | 5 | 1 kg | A preserved memory of a froglike creature. |
| `Black_Wolf_Trophy_Howl` | Howling Black Wolf Trophy | 1 | 5 kg | A preserved Black Wolf, that once lived on Icarus. |
| `Rug_Desert_Wolf` | Hyena Rug | 1 | 1 kg | A decorative hyena skin. |
| `DesertWolf_Trophy` | Hyena Trophy | 1 | 2 kg | A mounted hyena head. |
| `DesertWolf_Head` | Hyena Vestige | 5 | 1 kg | A preserved memory of a once-great Hyena. |
| `Lava_Viscid_Trophy` | Ignari Trophy | 1 | 2 kg | A mounted Ignari head. |
| `Lava_Viscid_Head` | Ignari Vestige | 5 | 1 kg | A preserved memory of a once-great Ignari. |
| `Metal_Chair_Living_2Seater` | Industrial 2-Seater Couch | 1 | 10 kg | A sleek and minimalist metal two seater couch. |
| `Metal_Bed` | Industrial Bed | 1 | 10 kg | A sleek and minimalist metal bed. |
| `Metal_Bookshelf` | Industrial Bookshelf | 1 | 10 kg | A sleek and minimalist metal bookshelf. |
| `Metal_Chair_Living` | Industrial Chair | 1 | 10 kg | A sleek and minimalist metal chair. |
| `Metal_Coffeetable` | Industrial Coffee Table | 1 | 10 kg | A sleek and minimalist metal coffee table. |
| `Metal_Chair_Dining` | Industrial Dining Chair | 1 | 10 kg | A sleek and minimalist metal dining chair. |
| `Metal_Display_Cabinet` | Industrial Display Cabinet | 1 | 10 kg | A sleek and minimalist metal display cabinet. |
| `Metal_Dresser` | Industrial Dresser | 1 | 10 kg | A sleek and minimalist metal dresser. |
| `Metal_Table_Dining10` | Industrial Large Table | 1 | 10 kg | A sleek and minimalist metal dining table. |
| `Metal_Nightstand` | Industrial Nightstand | 1 | 10 kg | A sleek and minimalist metal nightstand. |
| `Metal_Table_Round` | Industrial Round Table | 1 | 10 kg | A sleek and minimalist round metal table. |
| `Prop_Industrial_Sign_Diamond` | Industrial Sign - Diamond | 20 | 2 kg | A sign used in industrial sites and lab for conveying information. |
| `Prop_Industrial_Sign_Square` | Industrial Sign - Square | 20 | 2 kg | A sign used in industrial sites and lab for conveying information. |
| `Prop_Industrial_Sign_Triangle` | Industrial Sign - Triangle | 20 | 2 kg | A sign used in industrial sites and lab for conveying information. |
| `Metal_Chair_Sitting` | Industrial Sitting Bench | 1 | 10 kg | A sleek and minimalist metal bench. |
| `Metal_Stool` | Industrial Stool | 1 | 10 kg | A sleek and minimalist metal stool. |
| `Metal_Table_Dining6` | Industrial Table | 1 | 10 kg | A sleek and minimalist metal table. |
| `Metal_Shelf_Wall` | Industrial Wall Shelf | 1 | 10 kg | A sleek and minimalist metal wall shelf. |
| `Metal_Wardrobe` | Industrial Wardrobe | 1 | 10 kg | A sleek and minimalist metal wardrobe. |
| `Rug_Jaguar` | Jaguar Rug | 1 | 1 kg | A decorative jaguar skin. |
| `Jaguar_Trophy` | Jaguar Trophy | 1 | 2 kg | A mounted jaguar head. |
| `Jaguar_Head` | Jaguar Vestige | 5 | 1 kg | A preserved memory of a once-great Jaguar. |
| `Kea_Trophy` | Kea Trophy | 1 | 2 kg | A mounted Kea. |
| `Kea_Head` | Kea Vestige | 5 | 0.5 kg | A preserved memory of a once-great Kea. |
| `Prop_Keyboard` | Keyboard | 5 | 1 kg | The primary mechanism for controlling a computer. |
| `Kiwi_Trophy` | Kiwi Trophy | 1 | 2 kg | A preserved flightless bird, that once lived on Icarus. |
| `Kiwi_Head` | Kiwi Vestige | 5 | 1 kg | A preserved memory of a small flightless bird. |
| `Komodo_Trophy` | Komodo Trophy | 1 | 2 kg | A mounted Komodo head. |
| `Komodo_Head` | Komodo Vestige | 5 | 1 kg | A preserved memory of a once-great Komodo. |
| `Bounder_Trophy` | Korrin Trophy | 1 | 4 kg | The mounted remains of a Korrin. |
| `Bounder_Head` | Korrin Vestige | 5 | 1 kg | A preserved memory of a gentle animal. |
| `Prop_Lab_Poster` | Lab Info Poster | 20 | 0.25 kg | Helpful Tips for Lab Procedures. |
| `Prop_Lab_Stand` | Lab Stand | 20 | 0.5 kg | A Stand for Holding flasks for titrations and other experiments. |
| `Prop_Lab_Table` | Lab Table | 20 | 2 kg | A sturdy Lab Table. |
| `Prop_Labcoats` | Labcoats | 10 | 0.5 kg | Wall mounted labcoat hooks. |
| `Lamb_Trophy` | Lamb Trophy | 1 | 2 kg | A mounted Lamb. |
| `Lamb_Head` | Lamb Vestige | 5 | 0.5 kg | Once a little fur ball. |
| `Landshark_Trophy` | Landshark Trophy | 1 | 2 kg | A mounted Landshark head. |
| `Land_Shark_Head` | Landshark Vestige | 5 | 5 kg | A preserved memory of a once-great Landshark. |
| `Prop_Laptop` | Laptop | 20 | 0.5 kg | Someone's personal computer. |
| `Prop_Corkboard_Large` | Large Cork board | 20 | 1.5 kg | Contains notes and detailed diagrams of various things. |
| `Prop_Large_Flask` | Large Flask | 10 | 0.5 kg | A Large Experimental Flask. |
| `Homestead_Cabinet_LRG` | Large Homestead Cabinet | 1 | 15 kg | A simple cabinet, suitable for any cozy home. |
| `Prop_Specimen_Large` | Large Specimen Sample | 10 | 5 kg | A specimen preserved in a large vat. |
| `Lava_Hunter_Broodling_Trophy` | Lava Broodling Trophy | 1 | 2 kg | A mounted Lava Broodling head. |
| `Lava_Broodling_Head` | Lava Broodling Vestige | 5 | 1 kg | A preserved memory of a once-great Lava Broodling. |
| `Lava_Hunter_Feature` | Lava Hunter Display | 1 | 0.5 kg | A preserved specimen from a Lava Hunter that once lived on Icarus. |
| `Lava_Hunter_Chair` | Lava Hunter Throne | 1 | 0.5 kg | A Throne crafted from the spoils of victory against a Lava Hunter. |
| `Lava_Hunter_Trophy` | Lava Hunter Trophy | 1 | 2 kg | A mounted Lava Hunter head. |
| `Lava_Hunter_Head` | Lava Hunter Vestige | 5 | 5 kg | A preserved memory of a once-great Lava Hunter. |
| `Terrarium_A` | Leaf Terrarium | 1 | 0.5 kg | A decorative terrarium for your home. |
| `Prop_Magazine` | Magazine | 20 | 0.2 kg | Something to pass the time on Icarus. |
| `Medic_Cabinet` | Medic Cabinet | 1 | 2 kg | A wall mounted medical cabinet, perfect for storing medicine. |
| `Prop_Medical_Trolly` | Medical Trolley | 5 | 5 kg | Perfect for Storage of Medical Instruments. |
| `Painting_Metal` | Metallic Framed Painting | 1 | 2 kg | A portrait painting on canvas with an iron frame. |
| `Prop_Microscope` | Microscope | 20 | 2 kg | A device that can be used to examine small samples. |
| `Prop_Mining_Cart` | Mining Cart | 5 | 2 kg | An old mining cart which was used to transport ore. |
| `Prop_Mining_Rail` | Mining Cart Rail | 100 | 1 kg | A rail that was used to move mining carts. |
| `Prop_Mining_Equipment` | Mining Machinery | 5 | 50 kg | Strong equipment for use in large scale mining. |
| `Moa_Trophy` | Moa Trophy | 1 | 2 kg | A mounted Moa head. |
| `Moa_Head` | Moa Vestige | 5 | 1 kg | A preserved memory of a once-great Moa. |
| `Prop_Moisture_Analyzer` | Moisture Analyzer | 20 | 2 kg | A machine used to determine the moisture levels in samples. |
| `Prop_Molecule` | Molecules | 20 | 0.25 kg | A model of chemical compounds. |
| `Prop_Monitor` | Monitor | 10 | 1 kg | Used for displaying detailed information. |
| `Lizard_Trophy_A8` | Mottled Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A8` | Mottled Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Prop_Mouse` | Mouse | 5 | 0.5 kg | A handy device that can be used to move a cursor across a computer screen. |
| `Prop_Mug` | Mug | 5 | 1 kg | Perfect for holding coffee or tea. |
| `Needler_Trophy` | Needler Trophy | 1 | 2 kg | A mounted Needler head. |
| `Needler_Head` | Needler Vestige | 5 | 2 kg | A preserved memory of a once-great Needler. |
| `Cat_Trophy_A2` | Orange Tabby Cat Trophy | 1 | 2.5 kg | A preserved memory of your feline friend. |
| `Cat_Head_A2` | Orange Tabby Cat Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Tortoise_Trophy_A3` | Orange Tortoise Trophy | 1 | 2.5 kg | A Mounted Tortoise Head. |
| `Tortoise_Head_A3` | Orange Tortoise Vestige | 5 | 1 kg | A preserved memory of a Tortoise. |
| `Prop_LaserControls` | Orbital Laser Controls | 20 | 10 kg | A control system for the Orbital Laser system. Currently password locked. |
| `Geode_Lamp_Burst_Oxite` | Oxite Cluster Lamp | 1 | 1.5 kg | A gorgeous cluster geode lamp for your home. |
| `Geode_Lamp_Cut_Oxite` | Oxite Geode Lamp | 1 | 1.5 kg | A gorgeous raw geode lamp for your home. |
| `Geode_Lamp_Monolith_Oxite` | Oxite Monolith Lamp | 1 | 1.5 kg | A gorgeous monolith geode lamp for your home. |
| `Paint_Brush` | Paint Brush | 1 | 0.5 kg | A brush used to apply your choice of paint to specific pieces of furniture. |
| `Dog_Trophy_B2` | Panda German Shepherd Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_B2` | Panda German Shepherd Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Prop_PaperTowls` | Paper Towels | 10 | 0.25 kg | A Roll of Paper Towels. |
| `Prop_Photo_Frame_Standing` | Photo Frame | 20 | 0.25 kg | A small standing photo frame. |
| `Pig_Trophy` | Pig Trophy | 5 | 0.5 kg | The mounted remains for a creature preserved forever. |
| `Pig_Head` | Pig Vestige | 5 | 0.5 kg | A preserved memory of a snouted friend. |
| `Piglet_Trophy` | Piglet Trophy | 5 | 0.5 kg | The mounted remains for a creature preserved forever. |
| `Piglet_Head` | Piglet Vestige | 5 | 0.5 kg | A preserved memory of a little pig. |
| `Prop_Plastic_Crate` | Plastic Crate | 10 | 1.5 kg | A simple cheap storage device. |
| `Rug_PolarBear` | Polar Bear Rug | 1 | 1 kg | A decorative polar bear skin. |
| `PolarBear_Trophy` | Polar Bear Trophy | 1 | 4 kg | A mounted polar bear head. |
| `PolarBear_Head` | Polar Bear Vestige | 5 | 2 kg | A preserved memory of a once-great Polar Bear. |
| `Bunker_Poster` | Posters | 5 | 5 kg | A collection of posters with information on Icarus. |
| `Pronghorn_Trophy` | Pronghorn Trophy | 1 | 2 kg | A mounted Pronghorn head. |
| `Pronghorn_Head` | Pronghorn Vestige | 5 | 1 kg | A preserved memory of a once-great Pronghorn. |
| `Dog_Trophy_C1` | Pug Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_C1` | Pug Vestige | 5 | 0.5 kg | A preserved memory of a once loyal companion. |
| `Pygmy_Lop_Trophy` | Pygmy Lop Trophy | 1 | 2 kg | A mounted Pygmy Lop. |
| `Rabbit_Varient_Head` | Pygmy Lop Vestige | 5 | 0.5 kg | A preserved memory of a once-great Pygmy Lop. |
| `Rock_Golem_Trophy_Lamp` | Quarrite Lamp | 1 | 1 kg | A monument to a great creature, which emits a small red light. Has 3 variations. |
| `Rock_Golem_Chair` | Quarrite Throne | 1 | 0.1 kg | Evidence that a Quarrite was bested. |
| `Rock_Golem_Trophy` | Quarrite Throne Trophy | 1 | 1 kg | A preserved specimen from a Quarrite that once lived on Icarus. |
| `Juvenile_Rock_Golem_Trophy` | Quarrite Trophy | 1 | 4 kg | A mounted Young Quarrite head. |
| `Rock_Golem_Juvenile_Head` | Quarrite Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Rabbit_Trophy` | Rabbit Trophy | 1 | 2 kg | A mounted Rabbit. |
| `Rabbit_Head` | Rabbit Vestige | 5 | 0.5 kg | A preserved memory of a once-great Rabbit. |
| `Prop_Radio` | Radio | 10 | 1 kg | A device that transmits and receives audio signals through electromagnetic waves for real-time communication or broadcasting. |
| `Ram_Trophy` | Ram Trophy | 1 | 2 kg | A mounted Ram. |
| `Ram_Head` | Ram Vestige | 5 | 1.5 kg | The remains of a majestic Ram. |
| `Homestead_Ranch_Gate_Sign` | Ranch Gate Sign | 1 | 20 kg | A countryside-inspired decor feature that brings character to your home. |
| `Homestead_Ranch_Sign` | Ranch Sign | 1 | 20 kg | A countryside-inspired decor feature that brings character to your home. |
| `Raptor_Trophy` | Raptor Trophy | 1 | 4 kg | A mounted Raptor head. |
| `Raptor_Head` | Raptor Vestige | 5 | 1 kg | A preserved memory of a ferocious beast. |
| `Flying_Tank_Trophy` | Ravager Trophy | 1 | 4 kg | The mounted remains of a Ravager. |
| `Flying_Tank_Head` | Ravager Vestige | 5 | 1 kg | A preserved memory of a huge beast. |
| `Geode_Lamp_Rock_Copper` | Raw Copper Lamp | 1 | 1.5 kg | A gorgeous rough geode lamp for your home. |
| `Geode_Lamp_Rock_Gold` | Raw Gold Lamp | 1 | 1.5 kg | A gorgeous rough geode lamp for your home. |
| `Geode_Lamp_Rock_Oxite` | Raw Oxite Lamp | 1 | 1.5 kg | A gorgeous rough geode lamp for your home. |
| `Reaver_Trophy` | Reaver Trophy | 1 | 4 kg | A mounted Reaver head. |
| `Reaver_Head` | Reaver Vestige | 5 | 2 kg | A preserved memory of a once-great Reaver. |
| `Prop_Record_Player` | Record Player | 10 | 2.5 kg | A device that spins vinyl records and uses a needle to convert their grooves into audible music. |
| `Chicken_Trophy` | Red Chicken Trophy | 1 | 1 kg | A expertly mounted Chicken. |
| `Chicken_Head` | Red Chicken Vestige | 5 | 0.5 kg | A preserved memory of a feathered friend. |
| `Fox_Trophy_A1` | Red Fox Trophy | 1 | 2.5 kg | A mounted Fox Head. |
| `Fox_Head_A1` | Red Fox Vestige | 5 | 1 kg | A preserved memory of a Fox. |
| `Lizard_Trophy_A5` | Red Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A5` | Red Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Redback_Trophy` | Redback Trophy | 1 | 2 kg | A mounted Redback head. |
| `Redback_Head` | Redback Vestige | 5 | 2 kg | A preserved memory of a once-great Redback. |
| `IceMammoth_Trophy_Chandelier` | Rimetusk Chandelier | 1 | 2 kg | A preserved specimen from a Rimetusk that once lived on Icarus. |
| `IceMammoth_Trophy_Feature` | Rimetusk Display Trophy | 1 | 2 kg | A preserved specimen from a Rimetusk that once lived on Icarus. |
| `IceMammoth_Trophy_Head` | Rimetusk Head Trophy | 1 | 2 kg | A preserved specimen from a Rimetusk that once lived on Icarus. |
| `IceMammoth_Head` | Rimetusk Matriarch Vestige | 5 | 2 kg | A preserved memory of a great beast. |
| `Snow_Mammoth_Trophy` | Rimetusk Trophy | 1 | 2 kg | A mounted genetically spliced Mammoth head. |
| `Snow_Mammoth_Head` | Rimetusk Vestige | 5 | 1 kg | A preserved memory of a genetically spliced creature. |
| `Prop_Cone` | Road Cone | 100 | 0.05 kg | A bright, portable marker used to guide or redirect traffic and signal hazards in temporary work or restricted areas. |
| `Roat_Trophy` | Roat Trophy | 1 | 2 kg | A mounted Roat. |
| `Roat_Head` | Roat Vestige | 5 | 0.5 kg | A preserved memory of a once-great Roat. |
| `Terrarium_C` | Rock Terrarium | 1 | 0.5 kg | A decorative terrarium for your home. |
| `Rooster_Trophy` | Rooster Trophy | 1 | 2 kg | A mounted Rooster. |
| `Rooster_Head` | Rooster Vestige | 5 | 1.5 kg | What remains of a feathered friend. |
| `Bunker_Sign` | Ruaumoko Base Sign | 5 | 5 kg | An old sign for the Ruaumoko Base in the Ashlands |
| `Black_Wolf_Trophy` | Running Black Wolf Trophy | 1 | 5 kg | A preserved Black Wolf, that once lived on Icarus. |
| `Prop_Bear_Trap` | Rusted Bear Trap | 10 | 3 kg | A Rusted Iron Bear Trap - no longer functional. |
| `Rustic_CouchMedium` | Rustic 2-Seater Couch | 1 | 15 kg | A lovingly crafted loveseat. |
| `Rustic_CouchLarge` | Rustic 3-Seater Couch | 1 | 20 kg | A large and cozy couch to share. |
| `Rustic_LivingChair` | Rustic Armchair | 1 | 5 kg | A comfortable armchair to relax in. |
| `Rustic_Bed` | Rustic Bed | 1 | 10 kg | An extra sturdy and comfortable bed. |
| `Rustic_Bookshelf` | Rustic Bookshelf | 1 | 15 kg | A handmade bookshelf for more storage in your home. |
| `Rustic_Cabinet` | Rustic Cabinet | 1 | 15 kg | A simple cabinet for all of your collections. |
| `Rustic_CoffeeTable` | Rustic Coffee Table | 1 | 10 kg | A simple coffee table for your home. |
| `Rustic_DiningChair` | Rustic Dining Chair | 1 | 5 kg | A basic dining chair for your home. |
| `Rustic_Dresser` | Rustic Dresser | 1 | 20 kg | A simple dresser for all your bedroom needs. |
| `Rustic_Statue` | Rustic Icarus Statue | 1 | 0.5 kg | A statue commemorating the discovery of Icarus with two variations. |
| `Rustic_TableLarge` | Rustic Large Table | 1 | 15 kg | A long homemade dining table. |
| `Rustic_WardrobeNarrow` | Rustic Narrow Wardrobe | 1 | 10 kg | A narrower wardrobe for smaller homes, with two variations. |
| `Rustic_NightStand` | Rustic Nightstand | 1 | 5 kg | A basic nightstand to accompany your bed. |
| `Rustic_Pot` | Rustic Pot | 1 | 0.5 kg | A simple pot to decorate your home. |
| `Rustic_TableRound` | Rustic Round Table | 1 | 10 kg | A homemade round wooden table. |
| `Rustic_Bench` | Rustic Sitting Bench | 1 | 20 kg | A rudimentary bench from which to watch the world go by. |
| `Rustic_Stool` | Rustic Stool | 1 | 1 kg | A humble handmade stool. |
| `Rustic_Table` | Rustic Table | 1 | 10 kg | A simple dining table. |
| `Rustic_Wood_Shelf` | Rustic Wall Shelf | 1 | 1 kg | A rustic shelf. |
| `Rustic_Wardrobe` | Rustic Wardrobe | 1 | 15 kg | An expansive wardrobe with three variations. |
| `Prop_Saddle_Bag` | Saddle Bag | 20 | 0.5 kg | A small saddle bag that can store small objects. |
| `Prop_Goggles` | Safety Goggles | 30 | 0.5 kg | Face Protection for dangerous Experiments. |
| `Prop_Poster` | Safety Poster | 20 | 0.25 kg | UDA approved workplace safety posters. |
| `Flightless_Tank_Trophy` | Sandhorn Trophy | 1 | 4 kg | The mounted remains of a Sandhorn. |
| `Flightless_Tank_Head` | Sandhorn Vestige | 5 | 1 kg | A preserved memory of a horned beast. |
| `Prop_Sandworm_Poster` | Sandworm Lifecycle Poster | 10 | 0.5 kg | Detailed description of the sandworm lifecycle. |
| `Sandworm_Trophy_Head` | Sandworm Trophy | 1 | 5 kg | An expertly mounted Sandworm head. |
| `Sandworm_Head` | Sandworm Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Sandwyrm_Queen_Head` | Sandwyrm Queen Vestige | 5 | 2 kg | A preserved memory of a great beast. |
| `Prop_Scales` | Scales | 20 | 1 kg | A device that can be used to measure weight. |
| `Prop_Science_Tray` | Science Tray | 10 | 0.5 kg | A tray containing different bits of equipment used in science experiments. |
| `Scorpion_Boss_Trophy_Chair` | Scorpion Seat | 1 | 2 kg | A preserved Scorpion that's been skillfully molded into a chair. |
| `Scorpion_Boss_Trophy_Tail` | Scorpion Tail Trophy | 1 | 2 kg | A preserved Scorpion tail from a fine specimen. |
| `Scorpion_Trophy` | Scorpion Trophy | 1 | 2 kg | A mounted Scorpion head. |
| `Scorpion_Head` | Scorpion Vestige | 5 | 2 kg | A preserved memory of a once-great Scorpion. |
| `Painting_Scroll` | Scroll Painting | 1 | 2 kg | A portrait painting on canvas held in a scroll. |
| `Sandscuttle_Trophy` | Scuttler Trophy | 1 | 3.5 kg | The mounted remains of a Scuttler. |
| `Sandscuttle_Head` | Scuttler Vestige | 5 | 1 kg | What remains of a roach-like creature. |
| `Prop_Camera` | Security Camera | 5 | 1 kg | Used for surveilling an area. |
| `Wooly_Zebra_Trophy` | Shaggy Zebra Trophy | 1 | 2 kg | A mounted Shaggy Zebra head. |
| `Wooly_Zebra_Head` | Shaggy Zebra Vestige | 5 | 2 kg | A preserved memory of a once-great Shaggy Zebra. |
| `Sheep_Trophy` | Sheep Trophy | 1 | 2.5 kg | A majestically mounted Sheep. |
| `Sheep_Head` | Sheep Vestige | 5 | 1 kg | A preserved memory of a wooly friend. |
| `Black_Wolf_Trophy_Sit` | Sitting Black Wolf Trophy | 1 | 5 kg | A preserved Black Wolf, that once lived on Icarus. |
| `Prop_Skeleton` | Skeleton Stand | 10 | 5 kg | A fully anatomically correct skeleton stand. |
| `Mange_Wolf_Alpha_Trophy` | Skulmutt Prime Trophy | 1 | 3.5 kg | The mounted remains of a Skulmutt Prime. |
| `Mange_Wolf_Alpha_Head` | Skulmutt Prime Vestige | 5 | 1 kg | A preserved memory of a radioactive beast. |
| `Mange_Wolf_Trophy` | Skulmutt Trophy | 1 | 3.5 kg | The mounted remains of a Skulmutt. |
| `Mange_Wolf_Head` | Skulmutt Vestige | 5 | 1 kg | A preserved memory of a radioactive beast. |
| `Prop_Sled` | Sled | 1 | 20 kg | An old Sled, it could almost be functional if it wasn't so worn out. |
| `Slinker_Trophy` | Slinker Trophy | 1 | 4 kg | The mounted remains of a Slinker. |
| `Slinker_Head` | Slinker Vestige | 5 | 1 kg | A preserved memory of a great feline. |
| `Prop_Corkboard_Small` | Small Cork board | 20 | 1 kg | Contains notes and detailed diagrams of various things. |
| `Prop_Specimen_Small` | Small Specimen Sample | 10 | 0.5 kg | A specimen preserved in a small vat. |
| `Rug_SnowLeopard` | Snow Leopard Rug | 1 | 1 kg | A decorative snow leopard skin. |
| `SnowLeopard_Trophy` | Snow Leopard Trophy | 1 | 2 kg | A mounted snow leopard head. |
| `SnowLeopard_Head` | Snow Leopard Vestige | 5 | 1 kg | A preserved memory of a once-great Snow Leopard. |
| `Rabbit_Variant_Snow_Trophy` | Snow Pygmy Lop Trophy | 1 | 4 kg | The mounted remains of a Snow Pygmy Lop. |
| `Rabbit_Variant_Snow_Head` | Snow Pygmy Lop Vestige | 5 | 1 kg | A preserved memory of a cute bunny. |
| `Arctic_Rabbit_Trophy` | Snow Rabbit Trophy | 1 | 2 kg | A mounted Arctic Rabbit. |
| `Snow_Rabbit_Head` | Snow Rabbit Vestige | 5 | 0.5 kg | A preserved memory of a once-great Snow Rabbit. |
| `Snow_Stalker_Trophy` | Snow Stalker Trophy | 1 | 2 kg | A mounted Snow Stalker head. |
| `Snow_Stalker_Head` | Snow Stalker Vestige | 5 | 1 kg | A preserved memory of a once-great Snow Stalker. |
| `Rug_Snow_Wolf` | Snow Wolf Rug | 1 | 1 kg | A decorative snow wolf skin. |
| `SnowWolf_Trophy` | Snow Wolf Trophy | 1 | 2 kg | A mounted snow wolf head. |
| `SnowWolf_Head` | Snow Wolf Vestige | 5 | 1 kg | A preserved memory of a once-great Snow Wolf. |
| `Prop_Soap` | Soap Dispensers | 10 | 2 kg | A device which releases soap from the base when pushed. |
| `Prop_Specimen` | Specimen Sample | 10 | 0.5 kg | A specimen preserved in a small vat. |
| `Spider_Trophy` | Spider Trophy | 1 | 4 kg | A mounted Spider. |
| `Spider_Head` | Spider Vestige | 5 | 1 kg | A preserved memory of a many legged creature. |
| `Bunny_Trophy_B1` | Spotted Bunny Trophy | 1 | 2.5 kg | A Mounted Bunny. |
| `Bunny_Head_B1` | Spotted Bunny Vestige | 5 | 1 kg | A preserved memory of a Bunny. |
| `Lizard_Trophy_A1` | Spotted Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A1` | Spotted Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Tortoise_Trophy_A2` | Spotted Tortoise Trophy | 1 | 2.5 kg | A Mounted Tortoise Head. |
| `Tortoise_Head_A2` | Spotted Tortoise Vestige | 5 | 1 kg | A preserved memory of a Tortoise. |
| `Stationeers_Bobblehead` | Stationeers BobbleHead | 1 | 1 kg | A cute trophy showing off your love for Stationeers. |
| `Prop_Stirrer` | Stirrer | 20 | 1 kg | A device used to thoroughly mix compounds via stirring. |
| `Stomper_Matriarch_Trophy` | Stomper Matriarch Trophy | 1 | 4 kg | The mounted remains of a Stomper Matriarch. |
| `Stomper_Matriarch_Head` | Stomper Matriarch Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `Stomper_Trophy` | Stomper Trophy | 1 | 4 kg | The mounted remains of a Stomper. |
| `Stomper_Head` | Stomper Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `StoneBrick_Fireplace_Cap` | Stone Brick Fireplace Cap | 1 | 5 kg | Vents the smoke so it doesn't fill your room. |
| `StoneBrick_Fireplace_Ext` | Stone Brick Fireplace Extension | 1 | 5 kg | An Extension for the Stone Brick Fireplace. |
| `Buffalo_Statue_Stone` | Stone Buffalo Statue | 1 | 1 kg | A stone monument praising the mighty Buffalo. |
| `Caveworm_Statue_Stone` | Stone Caveworm Statue | 1 | 1 kg | A stone carving of a caveworm, minus the poison spit. |
| `Deer_Statue_Stone` | Stone Deer Statue | 1 | 1 kg | A graceful deer etched in stone. |
| `Elephant_Statue_Stone` | Stone Elephant Statue | 1 | 1 kg | A beautiful stone Elephant. |
| `Komodo_Statue_Stone` | Stone Komodo Statue | 1 | 1 kg | A fearsome foe made of stone. |
| `Piranha_Statue_Stone` | Stone Piranha Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Rabbit_Statue_Stone` | Stone Rabbit Statue | 1 | 1 kg | Some rough stone carved into the shape of one of Icarus' smallest creatures. |
| `Stonejaw_Trophy` | Stonejaw Trophy | 1 | 2 kg | A mounted Stonejaw head. |
| `Stonejaw_Head` | Stonejaw Vestige | 5 | 2 kg | A preserved memory of a once-great Stonejaw. |
| `Prop_Stool` | Stool | 10 | 2 kg | A sturdy lab stool. |
| `Storca_Trophy` | Storca Trophy | 1 | 2.5 kg | A mounted Storca head. |
| `Storca_Head` | Storca Vestige | 5 | 1 kg | A preserved memory of a cute creature. |
| `Lizard_Trophy_A6` | Striped Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A6` | Striped Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Stryder_Trophy` | Stryder Trophy | 1 | 2 kg | A mounted Stryder head. |
| `Stryder_Head` | Stryder Vestige | 5 | 1 kg | A preserved memory of a once-great Stryder. |
| `Geothermal_Bat_Trophy` | Sulfur Vesper Trophy | 1 | 1 kg | A Trophy of a mutated bat like creature. |
| `Geothermal_Bat_Head` | Sulfur Vesper Vestige | 5 | 1 kg | What remains of a mutated bat-like creature. |
| `SulfurWorm_Trophy` | Sulfur Worm Trophy | 1 | 2 kg | A mounted Sulfur Worm head. |
| `SulfurWorm_Head` | Sulfur Worm Vestige | 5 | 1 kg | A preserved memory of a giant sulfur worm. |
| `Prop_Surgical_Equipment` | Surgical Equipment | 20 | 1 kg | A set of sterilized surgical equipment used for operations or experimentation. |
| `Prop_Surgical_Masks` | Surgical Masks | 20 | 0.5 kg | A box of surgical masks that can be used to filter contaminates in and out of your mouth. |
| `Hopping_Creature_Swamp_Trophy` | Swamp Hopper Trophy | 1 | 4 kg | The mounted remains of a Swamp Hopper. |
| `Hopping_Creature_Swamp_Head` | Swamp Hopper Vestige | 5 | 1 kg | A preserved memory of a froglike creature. |
| `Dog_Trophy_D1_2` | Tan Laika Jumpsuit Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Trophy_D1_1` | Tan Laika Trophy | 1 | 2.5 kg | A preserved memory of your Good Dog. |
| `Dog_Head_D1` | Tan Laika Vestige | 5 | 0.5 kg | A preserved memory of a once loyal companion. |
| `Teddy_Bear` | Teddy Bear | 20 | 0.5 kg | A roughly made, well-loved teddy bear. |
| `Teenage_Caveworm_Trophy` | Teenage Caveworm Trophy | 1 | 2 kg | A mounted Teenage Caveworm head. |
| `Teenage_Caveworm_Head` | Teenage Caveworm Vestige | 5 | 2 kg | A preserved memory of a once-great Teenage Caveworm. |
| `Terrenus_Trophy` | Terrenus Trophy | 1 | 2 kg | A mounted Terrenus head. |
| `Terrenus_Head` | Terrenus Vestige | 5 | 2 kg | A preserved memory of a once-great Terrenus. |
| `Prop_Test_Tube_Rack` | Test Tubes | 20 | 0.5 kg | A handy device for holding and storing test tubes. |
| `Rug_Weave_Thick` | Thick Woven Rug | 1 | 1 kg | A plainly woven, thick pile fiber mat. |
| `Rug_Weave_Thin` | Thin Woven Rug | 1 | 1 kg | A plainly woven fiber mat. |
| `Toilet` | Toilet | 5 | 10 kg | An old toilet - rendered useless by the envirosuits. |
| `Bunker_BunkBed_TopBunk` | Top Bunk | 1 | 0 kg | Reign supreme over your bottom bunk compatriot. |
| `Ghost_Crocodile_Trophy` | Trapjaw Trophy | 1 | 3.5 kg | The mounted remains of a Trapjaw. |
| `Ghost_Crocodile_Head` | Trapjaw Vestige | 5 | 1 kg | A preserved memory of a giant lizard. |
| `Tusker_Trophy` | Tusker Trophy | 1 | 2 kg | A mounted Tusker head. |
| `Tusker_Head` | Tusker Vestige | 5 | 2 kg | A preserved memory of a once-great Tusker. |
| `Ubis_Trophy` | Ubis Trophy | 1 | 2 kg | A mounted Ubis head. |
| `Ubis_Head` | Ubis Vestige | 5 | 1 kg | A preserved memory of a once-great Ubis. |
| `Rock_Golem_Head` | Unstable Quarrite Vestige | 5 | 1 kg | A preserved memory of a great beast. |
| `DragonFly_Trophy` | Venomfly Trophy | 1 | 2 kg | The mounted remains of a Venomfly. |
| `DragonFly_Head` | Venomfly Vestige | 5 | 1 kg | A preserved memory of a swamp insect. |
| `Prop_Record` | Vinyl Record | 25 | 0.5 kg | Fine grooves carved into a disk that can be used in a player to produce sounds. |
| `Viscid_Trophy` | Viscid Trophy | 1 | 2 kg | A mounted Viscid head. |
| `Swamp_Viscid_Head` | Viscid Vestige | 5 | 1 kg | A preserved memory of a once-great Viscid. |
| `Prop_Pipe1` | Wall Pipes | 10 | 2 kg | Pipes that carry all sorts of wires and electrical elements. |
| `Bunker_Whiteboard` | White Board | 1 | 5 kg | Contains a lot of formulas and something related to exotics. |
| `Prop_Eden_Whiteboard` | White Board (Subspecies 1341) | 1 | 5 kg | Contains a lot of notes related to the evolution and experimentation on Subspecies 1341. |
| `Chicken_Trophy_A3` | White Chicken Trophy | 1 | 1 kg | A expertly mounted Chicken. |
| `Chicken_Head_A3` | White Chicken Vestige | 5 | 0.5 kg | A preserved memory of a feathered friend. |
| `Fox_Trophy_A2` | White Fox Trophy | 1 | 2.5 kg | A mounted Fox Head. |
| `Fox_Head_A2` | White Fox Vestige | 5 | 1 kg | A preserved memory of a Fox. |
| `Horse_Trophy_A3` | White Horse Trophy | 1 | 2.5 kg | A heroically mounted Horse. |
| `Horse_Head_A3` | White Horse Vestige | 5 | 1 kg | A preserved memory of a once loyal companion. |
| `Bunny_Trophy_A1` | White Long-Haired Bunny Trophy | 1 | 2.5 kg | A Mounted Bunny. |
| `Bunny_Head_A1` | White Long-Haired Bunny Vestige | 5 | 1 kg | A preserved memory of a Bunny. |
| `Wild_Boar_Trophy` | Wild Boar Trophy | 1 | 2 kg | A mounted Wild Boar head. |
| `WildBoar_Head` | Wild Boar Vestige | 5 | 2 kg | A preserved memory of a once-great Wild Boar. |
| `Homestead_Wildflower_Bluebell` | Wildflower (Bluebell) | 50 | 0.01 kg | A wild flower that can be placed in pots to be used as decoration. |
| `Homestead_Wildflower_Daisy` | Wildflower (Daisy) | 50 | 0.01 kg | A wild flower that can be placed in pots to be used as decoration. |
| `Homestead_Wildflower_Lavender` | Wildflower (Lavender) | 50 | 0.01 kg | A wild flower that can be placed in pots to be used as decoration. |
| `Homestead_Wildflower_Poppy` | Wildflower (Poppy) | 50 | 0.01 kg | A wild flower that can be placed in pots to be used as decoration. |
| `Homestead_Wildflower_Strawflower` | Wildflower (Strawflower) | 50 | 0.01 kg | A wild flower that can be placed in pots to be used as decoration. |
| `Rug_Conifer_Wolf` | Wolf Rug | 1 | 1 kg | A decorative wolf skin. |
| `ConiferWolf_Trophy` | Wolf Trophy | 1 | 2 kg | A mounted wolf head. |
| `ConiferWolf_Head` | Wolf Vestige | 5 | 1 kg | A preserved memory of a once-great Wolf. |
| `Bed_Wood` | Wood Bed | 1 | 10 kg | Once placed in shelter, a bed can be set as a respawn location. Can also be used to sleep through the night. |
| `Buffalo_Statue_Wood` | Wood Buffalo Statue | 1 | 1 kg | A wooden Buffalo sculpture, portable. |
| `Deer_Statue_Wood` | Wood Deer Statue | 1 | 1 kg | A trophy worthy of celebration. |
| `Painting_Wood` | Wood Painting | 1 | 2 kg | A portrait painting on canvas with a wooden frame. |
| `Piranha_Statue_Wood` | Wood Piranha Statue | 1 | 1 kg | One of the fish of Icarus carved out of wood. |
| `Rabbit_Statue_Wood` | Wood Rabbit Statue | 1 | 1 kg | A very rough carving of a rabbit. |
| `Wood_Table` | Wood Table | 1 | 2 kg | A wooden table, like so many before it. |
| `Wood_Chair` | Wooden Chair | 1 | 0.5 kg | A robust, rustic wooden seat. |
| `Mammoth_Trophy` | Woolly Mammoth Trophy | 1 | 2 kg | A mounted Woolly Mammoth head. |
| `Mammoth_Head` | Woolly Mammoth Vestige | 5 | 2 kg | A preserved memory of a once-great Woolly Mammoth. |
| `Lizard_Trophy_A7` | Yellow Lizard Trophy | 1 | 2.5 kg | A Mounted Lizard Head. |
| `Lizard_Head_A7` | Yellow Lizard Vestige | 5 | 1 kg | A preserved memory of a Lizard. |
| `Zebra_Trophy` | Zebra Trophy | 1 | 2 kg | A mounted Zebra head. |
| `Zebra_Head` | Zebra Vestige | 5 | 2 kg | A preserved memory of a once-great Zebra. |

## Mounts, Creatures & Fish

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Fish_10_Var2` | Azure Danio | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_14_Var3` | Banded Discus | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_11` | Banded Dory | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_02_Var2` | Banded Jack | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_08_Var4` | Banded Tetra | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_14` | Black Diamond Discus | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_20` | Blinky | 1 | — | A mutated fish found in radioactive areas. |
| `Fish_18_Var3` | Cobalt Puffer | 1 | — | An uncommon, saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_10_Var3` | Coral Danio | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_05_Var4` | Coral Darter | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_13_Var2` | Coral Dorado | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_04` | Coral Ripjaw | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_15_Var2` | Coral Tang | 1 | — | An extremely rare specimen found only in the Styx Region. Native to Icarus. Can be filleted at a Fishing Bench. |
| `Fish_05_Var2` | Crimson Darter | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_11_Var3` | Crimson Dory | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_03_Var2` | Crimson Piranha | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_01_Var3` | Crimson Snapper | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_19` | Crimson Springfield | 1 | — | A common, freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_06_Var2` | Crimson Triggerfish | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_12` | Crimson Wrasse | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_14_Var4` | Crystal Discus | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_03_Var3` | Crystal Piranha | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_18_Var4` | Crystal Puffer | 1 | — | An uncommon, saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_12_Var2` | Crystal Wrasse | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_16` | Electric Wraith | 1 | — | An extremely rare specimen found only in the Olympus Region. Native to Icarus. Can be filleted at a Fishing Bench. |
| `Fish_13_Var4` | Ember Dorado | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_17` | Ember Gar | 1 | — | Unique to the Prometheus region, these fish can only be found in the Sulfur Pools of Volcanic areas. |
| `Fish_02_Var4` | Ember Jack | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_07_Var4` | Ember Perch | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_01_Var2` | Ember Snapper | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_09_Var3` | Ember Trout | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_12_Var4` | Ember Wrasse | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_10` | Emerald Danio | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_13` | Emerald Dorado | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_02_Var3` | Emerald Jack | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_01_Var4` | Emerald Snapper | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_16_Var2` | Emerald Wraith | 1 | — | An extremely rare specimen found only in the Olympus Region. Native to Icarus. Can be filleted at a Fishing Bench. |
| `Fish_18` | Ghostly Puffer | 1 | — | An uncommon, saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_15` | Ghostly Tang | 1 | — | An extremely rare specimen found only in the Styx Region. Native to Icarus. Can be filleted at a Fishing Bench. |
| `CreatureBait_Tundra_Monkey` | Gribbler Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Gribblers. Only effective in Tundra biomes. |
| `CreatureBait_Hyena` | Hyena Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Hyenas. Only effective in Desert or Volcanic biomes. |
| `CreatureBait_Kiwi` | Kiwi Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Kiwis. Only effective in Forest, Grassland, or Arctic biomes. |
| `Fish_13_Var3` | Neon Dorado | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_11_Var2` | Neon Dory | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_18_Var2` | Neon Puffer | 1 | — | An uncommon, saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_08` | Neon Tetra | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_03` | Oceanic Piranha | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_14_Var2` | Opal Discus | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_04_Var3` | Opal Ripjaw | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_09_Var2` | Opal Trout | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_10_Var4` | Pearl Danio | 1 | — | A rare freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_07` | Pearl Perch | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Scorpion_Pincer` | Scorpion Pincer | 10 | 1 kg | A pincer taken from the body of a slain Scorpion |
| `Scorpion_Tail` | Scorpion Tail | 10 | 1 kg | A dangerous prize taken from a deadly foe |
| `Fish_05` | Sea Darter | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `CreatureBait_Orka` | Skulk Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Skulks. Only effective in Tundra or Arctic biomes. |
| `Fish_17_Var2` | Spotted Gar | 1 | — | Unique to the Prometheus region, these fish can only be found in the Sulfur Pools of Volcanic areas. |
| `Fish_07_Var2` | Spotted Perch | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_01` | Spotted Snapper | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_08_Var2` | Spotted Tetra | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_12_Var3` | Spotted Wrasse | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `CreatureBait_Storca` | Storca Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Storca. Only effective in Tundra or Arctic biomes. |
| `Fish_19_Var2` | Striped Springfield | 1 | — | A common, freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_05_Var3` | Sunset Darter | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_02` | Sunset Jack | 1 | — | A common freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_07_Var3` | Sunset Perch | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_04_Var4` | Sunset Ripjaw | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_19_Var3` | Sunset Springfield | 1 | — | A common, freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_08_Var3` | Sunset Tetra | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_06_Var3` | Sunset Triggerfish | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_09` | Sunset Trout | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_11_Var4` | Titan Dory | 1 | — | A rare saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_03_Var4` | Titan Piranha | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_04_Var2` | Titan Ripjaw | 1 | — | A common saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_06` | Titan Triggerfish | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_19_Var4` | Void Springfield | 1 | — | A common, freshwater fish. Can be filleted at a Fishing Bench. |
| `Fish_06_Var4` | Void Triggerfish | 1 | — | An uncommon saltwater fish. Can be filleted at a Fishing Bench. |
| `Fish_09_Var4` | Void Trout | 1 | — | An uncommon freshwater fish. Can be filleted at a Fishing Bench. |
| `CreatureBait_Boar` | Wild Boar Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Boars. Only effective in Forest or Grassland biomes. |
| `CreatureBait_Wolf` | Wolf Bait | 10 | 0.2 kg | Can be used in a Snare Trap to attract and capture wild Wolves. Only effective in Forest, Grassland, or Arctic biomes. |

## Quest & Mission Items

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Mission_AudioLog_Prometheus_3` | Abandoned Audio Log | 1 | 0.5 kg | An audio log left behind by someone. |
| `Mission_STYX_D_Research2_Abyssal_Oxite` | Abyssal Oxite | 50 | 0.4 kg | A unstable form of Oxite found deep underground |
| `Bio_Needle` | Bio-Warhead | 1 | 1 kg | Terraforming tool or catastrophic bio-weapon, you decide. |
| `Mission_Biochip_A` | Biochip (Experiment 002) | 1 | 0.2 kg | A small device which monitors biometrics of the creature it is implanted into. |
| `Mission_Biochip_B` | Biochip (Experiment 003) | 1 | 0.2 kg | A small device which monitors biometrics of the creature it is implanted into. |
| `Mission_Biochip_C` | Biochip (Experiment 004) | 1 | 0.2 kg | A small device which monitors biometrics of the creature it is implanted into. |
| `Mission_Power_Source` | Biological Containment Power Source | 1 | 1 kg | A state of the art Power Cell for a Biological Containment Unit. |
| `Mission_Biotag` | Biotag | 50 | 0.2 kg | A small device which monitors biometrics of the creature it is implanted into. |
| `Mission_Broken_Prototype_Laser` | Broken MK-200 Laser Parts | 1 | 2 kg | Broken prototype laser, it could be repaired at a crafting bench. |
| `Mission_Broken_Solar_Panel` | Broken Solar Panel | 1 | 2 kg | Could be repaired with a bit of patience |
| `Mission_CaveWormEgg` | Caveworm Egg | 1 | 0.1 kg | An egg snatched from a caveworm nest. |
| `Mission_STYX_D_Research2_Containment` | Containment Unit | 1 | 1 kg | A generic containment unit. |
| `Mission_AudioLog_Prometheus_1` | Damaged Audio Log | 1 | 0.5 kg | A Strange Audio log taken from a prospectors suit. |
| `Mission_AudioLog_Prometheus_2` | Damaged Audio Log | 1 | 0.5 kg | A Strange Audio log taken from a prospectors suit. |
| `Mission_Damaged_Bioweapon_Sample` | Damaged Bio-weapon Sample | 100 | 0.25 kg | A damaged bio-weapon, it seems to be leaking. |
| `Mission_Ship_Navigation_Part` | Damaged Guidance System Part | 1 | 0.01 kg | A few electrical parts with frayed wires. |
| `Mission_Ship_Gyro_Broken` | Damaged Gyroscope | 1 | 0.01 kg | This instrument has been damaged almost beyond repair. |
| `Mission_Ship_Thruster_Part` | Damaged Thruster Part | 1 | 0.01 kg | The remains of what was a Ship Thruster. |
| `FactionMission_Tech1` | Device Component | 1 | 1 kg | Element from an experimental Larkwell Martinez device. |
| `FactionMission_Tech2` | Device Component | 1 | 1 kg | Element from an experimental Larkwell Martinez device. |
| `FactionMission_Tech3` | Device Component | 1 | 1 kg | Element from an experimental Larkwell Martinez device. |
| `Mission_Digested_Biomatter_Sample` | Digested Biomatter Sample | 100 | 0.25 kg | A sample taken from a contaminated bear. |
| `Mission_Empty_Enzyme_Container` | Empty Enzyme Containment Unit | 1 | 1 kg | A container which used to hold stable Enzymes |
| `Mission_Enzyme_Virus` | Enzyme Virus | 100 | 0.2 kg | Modified Synthetic Enzymes for Experimentaiton. |
| `ExperimentalGoop` | Experimental Goop | 10 | 2.5 kg | The result of a simple experiment. |
| `Mission_Flora_Biomatter_Sample` | Flora Biomatter Sample | 100 | 0.25 kg | A sample taken from a poisonous plant |
| `Faction_Mission_Frozen_Mammoth_Sample` | Frozen Mammoth Sample | 100 | 0.25 kg | A sample from a thawed out Mammoth |
| `Mission_Full_Enzyme_Container` | Full Enzyme Containment Unit | 1 | 5 kg | A container full of partially digested Enzymes. |
| `Mission_Kiwi_Egg` | Geneticially Modified Kiwi Egg | 1 | 0.5 kg | A Kiwi egg that has been genetically modified to withstand the harsh Icarus environment. |
| `Mission_Delivery_Crystal` | Geo-Crystal | 100 | 0.4 kg | Atmospheric sensitive geological crystal formation |
| `Mission_Laser_Part_2` | Heating Device Arm | 1 | 1 kg | The arm for a high-powered heating device |
| `Mission_Laser_Part_1` | Heating Device Base | 1 | 1 kg | The base for a high-powered heating device |
| `Mission_Laser_Part_3` | Heating Device Laser | 1 | 1 kg | The laser for a high-powered heating device |
| `Mission_Drone_Rotor` | Heavy Rotor Assembly | 1 | 10 kg | A sturdy rotor which helps generate lift for a heavy duty transport drone. |
| `Mission_Liquid_Deployment` | Liquid Solution | 1 | 0.25 kg | A liquid solution, simple to deploy, just dump on the ground. |
| `Mission_MammothBioSample` | Mammoth Bio-Sample | 1 | 5 kg | A collection of biomatter from a Mammoth experiment. |
| `Faction_Mission_Mammoth_Sample` | Mammoth Sample | 100 | 0.25 kg | A standard research sample |
| `Mission_STYX_D_Research2_Scanner` | Monitoring Device | 1 | 1 kg | A device designed to monitor the effects of Abyssal Oxite on organic life. |
| `Mission_STYX_D_Research2_BombParts` | Monitoring Station Components | 1 | 1 kg | A control system for an environmental monitoring device. |
| `Mission_Ship_Gyro` | MXC Gyroscope MK-IV (Repaired) | 1 | 0.01 kg | A passably repaired navigational instrument. |
| `Mission_Ship_Navigation` | MXC Navigation MK-I (Repaired) | 1 | 0.01 kg | A Navigation Module for a Ship held together with materials found on planet. |
| `Mission_Ship_Thruster` | MXC Thruster MK-I (Repaired) | 1 | 0.01 kg | A quickly repaired basic thruster made from on materials found on planet. |
| `Mission_Ship_Thruster_Salvaged` | MXC Thruster MK-I (Salvaged) | 1 | 0.01 kg | A salvaged basic thruster found in some debris. |
| `Digested_Enzymes` | Partially Digested Enzymes | 20 | 0.2 kg | Partially Digested Enzymes taken from the Stomach of Icarus Wildlife. |
| `Mission_AudioLog_Prometheus_4` | Partially Frozen Audio Log | 1 | 0.5 kg | An audio log left behind by someone. |
| `Mission_Poison_Lair_Sample` | Poison Lair Sample | 1 | 0.01 kg | A Sample of the Poison that was being secreted from a Garganutan Lair. |
| `Mission_Prototype_Battery` | Prototype Battery | 1 | 10 kg | An experimental battery unit |
| `Mission_Communication_Blueprint_T2` | Prototype UDA Communication Upgrade | 1 | 0.25 kg | A USB drive with the plans for an Upgraded Communication Device |
| `Mission_Shackles` | Shackles | 10 | 2 kg | Rusted and Worn Shackles, these have been used before. |
| `Mission_STYX_D_Research2_Catalyst` | Stabilization Catalyst | 1 | 1 kg | A catalyst to stabilize volatile materials. |
| `Mission_Stasis_Bag` | Stasis Bag | 5 | 1 kg | A bag inlaid with technology that puts the user into a chemical stasis for later treatment. |
| `Mission_Ship_Cargo` | Strange Device | 1 | 0.01 kg | The ACS seem to want this pretty badly. |
| `MiniHippo_Egg` | Strange Egg? | 1 | 2 kg | A strange egg with movement inside, it must be close to hatching. |
| `Delivery_Object` | Terraforming Flechette | 100 | 0.25 kg | A fragile flechette flask containing temperature-sensitive terraforming enzyme payload. |
| `Mission_HighTech_1` | Unknown component | 1 | 0.01 kg | A small, minutely detailed object, extremely light to hold. |
| `Mission_HighTech_2` | Unknown component | 1 | 0.01 kg | A clearly functional item, with no clear function. |
| `Mission_HighTech_3` | Unknown component | 1 | 0.01 kg | An ornately manufactured device of uncertain materials. |
| `Mission_HighTech_Assembled` | Unknown Device | 1 | 0.05 kg | A device of uncertain age, properties and origin. |
| `Delivery_Object_Temperature` | Unstable Terraforming Flechette | 1 | 0.25 kg | Very unstable, matches prospectors temperature. |

## Workshop / Orbital Meta Items

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Ammo_Shell_Workshop` | 12-Gauge CHAC Shell | 100 | 0.01 kg | A CHAC branded 12 gauge "00" buckshot. |
| `Ammo_Shell_Workshop_Bundle` | 12-Gauge CHAC Shell Box | 1 | 0.25 kg | A Box of 25 CHAC 12-Gauge Shells. 'CONSUME' to open box. |
| `Ammo_Sniper_Round_Workshop_Bundle` | 12.7mm CHAC Ammo Box | 1 | 0.25 kg | A Box of 25 CHAC 12.7mm Ammo. 'CONSUME' to open box. |
| `Ammo_Sniper_Round_Incendiary_Workshop_Bundle` | 12.7mm CHAC Incendiary Ammo Box | 1 | 0.25 kg | A Box of 25 CHAC 12.7mm Ammo. 'CONSUME' to open box. |
| `Ammo_Sniper_Round_Incendiary` | 12.7mm CHAC Incendiary Round | 50 | 0.02 kg | Incendiary Anti-Materiel Rifle Round |
| `Ammo_Sniper_Round` | 12.7mm CHAC Round | 50 | 0.02 kg | Standard Anti-Materiel Rifle Round |
| `Ammo_AssaultRifle_Round_Workshop_Bundle` | 5.56mm CHAC Ammo Box | 1 | 0.25 kg | A Box of 25 CHAC 5.56mm Ammo. 'CONSUME' to open box. |
| `Ammo_AssaultRifle_Round_Workshop` | 5.56mm CHAC Round | 100 | 0.01 kg | Standard NATO 5.56mm ammunition made by CHAC. |
| `Ammo_Rifle_Round_Workshop_Bundle` | 7.62mm CHAC Ammo Box | 1 | 0.25 kg | A Box of 25 CHAC 7.62mm Ammo. 'CONSUME' to open box. |
| `Ammo_Rifle_Round_Workshop` | 7.62mm CHAC Round | 100 | 0.01 kg | Standard NATO 7.62mm ammunition made by CHAC. |
| `Ammo_Pistol_Round_Workshop` | 9mm CHAC Ammo | 100 | 0.01 kg | Reliable CHAC branded 9mm ammunition. |
| `Ammo_Pistol_Round_Workshop_Bundle` | 9mm CHAC Ammo Box | 1 | 0.25 kg | A Box of 25 CHAC 9mm Ammo. 'CONSUME' to open box. |
| `Meta_Module_Carry_Weight` | AdLift Module | 1 | 0.1 kg | Electro-active device that 'hijacks' metallic envirosuit fibers to create a 'virtual exoskeleton' that enhances carry capacity. |
| `Meta_Scanner_DeepOre` | Advanced Deep Mining Ore Scanner | 1 | 1 kg | A scanner that can be programmed to locate specific deep ore deposits within the surrounding area |
| `Farming_CropPlot_Workshop` | Aeroponic Crop Plot | 1 | 2 kg | Currently the best option for a farmer on Icarus. It uses a mix of nutrient dense mist and rich soil to promote growth and yield. |
| `Meta_Agave_Seed` | Agave Farming Packet | 1 | 0.1 kg | Right click to open a packet of Agave Seeds that have been stabilised for off-world farming |
| `Meta_Module_Animal_Healthbar` | Animal Healthbar Module | 1 | 0.1 kg | A fast way to view the health of your prey, or your enemies |
| `Meta_Module_Animal_Highlighting` | Animal Highlighting Module | 1 | 0.1 kg | A quicker way to track your prey |
| `LegendaryWeapon_Sniper` | Anti-materiel Rifle | 1 | 10 kg | A Prototype Upgradeable Sniper created via studying of the Garganutan. |
| `Meta_Antiparasitic_Vaccine_Alpha` | Anti-parasitic Vaccine I | 1 | 0 kg | Temporary, heavyweight prevention against festering wounds, dysentry and other parasites. |
| `Meta_Antiparasitic_Vaccine_Beta` | Anti-parasitic Vaccine II | 1 | 0 kg | Temporary, heavyweight prevention against festering wounds, dysentry and other parasites. |
| `Meta_Antiparasitic_Vaccine_Charlie` | Anti-parasitic Vaccine III | 1 | 0 kg | Extended heavyweight prevention against festering wounds, dysentry and other parasites. |
| `Meta_Antipoison_Vaccine_Alpha` | Anti-poison Vaccine I | 1 | 0 kg | Temporarily protects againsty various Icarusian poisons. |
| `Meta_Antipoison_Vaccine_Beta` | Anti-poison Vaccine II | 1 | 0 kg | Temporary protection againsty various Icarusian poisons. |
| `Meta_Antipoison_Vaccine_Charlie` | Anti-poison Vaccine III | 1 | 0 kg | Extended protection againsty various Icarusian poisons. |
| `AntiRadiation_Injection` | Anti-Radiation Injection | 1 | 0.25 kg | Instantly removes a large amount of Radiation Exposure. |
| `Meta_Antibiotic_Vaccine_Alpha` | Antibiotic Vaccine I | 1 | 0 kg | Provides temporary immunity to a range of infections commonly encountered on Icarus, including cave sickness and infected wounds. |
| `Meta_Antibiotic_Vaccine_Beta` | Antibiotic Vaccine II | 1 | 0 kg | Provides temporary immunity to a range of infections commonly encountered on Icarus, including cave sickness and infected wounds. |
| `Meta_Antibiotic_Vaccine_Charlie` | Antibiotic Vaccine III | 1 | 0 kg | Provides extended immunity to a range of infections commonly encountered on Icarus, including cave sickness and infected wounds. |
| `Basic_Quiver` | Archer's Backpack | 1 | 0.5 kg | Dedicated arrow storage, allowing faster reloading, swifter aiming and higher arrow speeds. |
| `Meta_Avocado_Seed` | Avocado Farming Packet | 1 | 0.1 kg | Right click to open a packet of Avocado Seeds that have been stabilised for off-world farming |
| `Meta_Banana_Seed` | Banana Farming Packet | 1 | 0.1 kg | Right click to open a packet of Banana Seeds that have been stabilised for off-world farming |
| `Meta_Bean_Seed` | Bean Farming Packet | 1 | 0.1 kg | Right click to open a packet of Bean Seeds that have been stabilised for off-world farming |
| `Meta_Creature_Scanner` | BEAST | 1 | 1 kg | Bio-Entity Analysis and Scanning Technology. A handheld device that scans nearby creatures for analysis and locates weaknesses. |
| `Larkwell_Armor_Black_Arms` | Beastmaster Arm Armor | 1 | 1 kg | Part of an armor set designed for fighting alongside your creature companions. |
| `Larkwell_Armor_Black_Chest` | Beastmaster Chest Armor | 1 | 1 kg | Part of an armor set designed for fighting alongside your creature companions. |
| `Larkwell_Armor_Black_Feet` | Beastmaster Feet Armor | 1 | 1 kg | Part of an armor set designed for fighting alongside your creature companions. |
| `Larkwell_Armor_Black_Head` | Beastmaster Head Armor | 1 | 1 kg | Part of an armor set designed for fighting alongside your creature companions. |
| `Larkwell_Armor_Black_Legs` | Beastmaster Leg Armor | 1 | 1 kg | Part of an armor set designed for fighting alongside your creature companions. |
| `Workshop_Beehive_Starter_Kit` | Beehive Starter Kit | 1 | 0.25 kg | A basic kit which allows the starting up of a beehive, including Queen Bees, Bees and Honeycomb. |
| `Meta_Berry_Seed` | Berry Farming Packet | 1 | 0.1 kg | Right click to open a packet of Berry Seeds that have been stabilised for off-world farming |
| `Medic_Backpack` | Biomore Backpack | 1 | 0.5 kg | A handy backpack to cover all your medical needs. |
| `LegendaryWeapon_Ape_Club` | Biotech Maul | 1 | 12 kg | A Prototype Upgradeable Club created via studying of the Garganutan. |
| `AlphaWolf_Attachment_Melee` | Black Wolf Wounding Attachment | 1 | 1 kg | An attachment that has a chance to inflict Wound and Deep Wound on hit creatures. |
| `Meta_Blood_Thinning_Vaccine_Alpha` | Blood Thinning Vaccine I | 1 | 0 kg | A cocktail of anti-inflammatories, steroids and stimulants that temporarily protect against the effects of contusions and concussions. |
| `Meta_Blood_Thinning_Vaccine_Beta` | Blood Thinning Vaccine II | 1 | 0 kg | A cocktail of anti-inflammatories, steroids and stimulants that temporarily protect against the effects of contusions and concussions. |
| `Meta_Blood_Thinning_Vaccine_Charlie` | Blood Thinning Vaccine III | 1 | 0 kg | A cocktail of anti-inflammatories, steroids and stimulants that temporarily protect against the effects of contusions and concussions. |
| `Meta_Bramble_Seed` | Bramble Farming Packet | 1 | 0.1 kg | Right click to open a packet of Bramble Seeds that have been stabilised for off-world farming |
| `Mission_Burner` | Burner | 1 | 2 kg | A simple tool for heating solutions. |
| `Saddle_Carrier` | Carrier Saddle | 1 | 1.5 kg | An exclusive saddle for the Buffalo, Tusker, Terrenus and Horse. |
| `Meta_Carrot_Seed` | Carrot Farming Packet | 1 | 0.1 kg | Right click to open a packet of Carrot Seeds that have been stabilised for off-world farming |
| `Meta_Biolab_Inhaler_RockGolem` | Cave Survival Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist your body with cave tolerance, and grants additional stone |
| `Shotgun_CHAC` | CHAC "Boomstick" Shotgun | 1 | 3.5 kg | A heavy hitting shotgun, built for creature suppression. |
| `Pistol_CHAC` | CHAC "Sentinel" Pistol | 1 | 1 kg | A modern pistol made in the classic 3D printed CHAC style. |
| `Rifle_CHAC` | CHAC "Sovereign" Rifle | 1 | 3 kg | A modern hunting rifle with fairly quick reloads that deals a decent amount of damage. |
| `Basic_Bandolier` | Chou Bandolier | 1 | 0.5 kg | A wearable ammo store, reducing firearms weight and reload speed. |
| `Meta_Cocao_Seed` | Cocoa Farming Packet | 1 | 0.1 kg | Right click to open a packet of Cocoa Seeds that have been stabilised for off-world farming. |
| `Meta_Coconut_Seed` | Coconut Farming Packet | 1 | 0.1 kg | Right click to open a packet of Coconut Seeds that have been stabilised for off-world farming |
| `Meta_Coffee_Seed` | Coffee Farming Packet | 1 | 0.1 kg | Right click to open a packet of Coffee Seeds that have been stabilised for off-world farming |
| `Meta_Module_ColdResist` | Cold Resist Module | 1 | 0.1 kg | A Module for greatly increasing cold resistance. |
| `Meta_Biolab_Inhaler_IceMammoth` | Cold Survival Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist your body with temperature regulation. |
| `Meta_Coal` | Comet Coal | 100 | 0.6 kg | A high density petrochemical material refined from cometary hydrocarbons. |
| `Meta_Corn_Seed` | Corn Farming Packet | 1 | 0.1 kg | Right click to open a packet of Corn Seeds that have been stabilised for off-world farming |
| `Workshop_Cat_A3` | Cryogenically Frozen Black Cat | 1 | 3 kg | A Cat preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Horse_A2` | Cryogenically Frozen Black Horse | 1 | 10 kg | A Horse preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Bunny_A2` | Cryogenically Frozen Black Long-Haired Bunny | 1 | 5 kg | A bunny rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A2` | Cryogenically Frozen Blue Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Dog_E` | Cryogenically Frozen Border Collie | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Fox_A3` | Cryogenically Frozen Brown Fox | 1 | 5 kg | A fox rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Horse_A1` | Cryogenically Frozen Brown Horse | 1 | 10 kg | A Horse preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Dog_D2` | Cryogenically Frozen Brown Laika | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Tortoise_A1` | Cryogenically Frozen Brown Tortoise | 1 | 5 kg | A Tortoise rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Calf` | Cryogenically Frozen Calf (Female) | 1 | 10 kg | A Calf preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Calf_Male` | Cryogenically Frozen Calf (Male) | 1 | 1 kg | A Calf preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Chick_Female` | Cryogenically Frozen Chick (Female) | 1 | 1 kg | A Chick preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Chick_Male` | Cryogenically Frozen Chick (Male) | 1 | 1 kg | A Chick preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Chicken` | Cryogenically Frozen Chicken | 1 | 1 kg | A Chicken preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Dog_A2` | Cryogenically Frozen Chocolate Labrador | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Dog_C2` | Cryogenically Frozen French Bulldog | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Dog_B1` | Cryogenically Frozen German Shepherd | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Lizard_A9` | Cryogenically Frozen Ghost Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Dog_A1` | Cryogenically Frozen Golden Labrador | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Lizard_A3` | Cryogenically Frozen Green Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Tortoise_A4` | Cryogenically Frozen Green Tortoise | 1 | 5 kg | A Tortoise rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A4` | Cryogenically Frozen Grey Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Cat_A1` | Cryogenically Frozen Grey Tabby Cat | 1 | 3 kg | A Cat preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Cat_B` | Cryogenically Frozen Himalayan Seal Point Cat | 1 | 5 kg | A Cat preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Frozen_Kiwi` | Cryogenically Frozen Kiwi | 1 | 0.01 kg | A Kiwi preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Lamb_Female` | Cryogenically Frozen Lamb (Female) | 1 | 1 kg | A Lamb preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Lamb_Male` | Cryogenically Frozen Lamb (Male) | 1 | 1 kg | A Lamb preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Lizard_A8` | Cryogenically Frozen Mottled Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Cat_A2` | Cryogenically Frozen Orange Tabby Cat | 1 | 3 kg | A Cat preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Tortoise_A3` | Cryogenically Frozen Orange Tortoise | 1 | 5 kg | A Tortoise rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Dog_B2` | Cryogenically Frozen Panda German Shepherd | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Piglet_Female` | Cryogenically Frozen Piglet (Female) | 1 | 1 kg | A Piglet preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Piglet_Male` | Cryogenically Frozen Piglet (Male) | 1 | 1 kg | A Piglet preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Dog_C1` | Cryogenically Frozen Pug | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Fox_A1` | Cryogenically Frozen Red Fox | 1 | 5 kg | A fox rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A5` | Cryogenically Frozen Red Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Sheep` | Cryogenically Frozen Sheep | 1 | 5 kg | A Sheep preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Bunny_B1` | Cryogenically Frozen Spotted Bunny | 1 | 5 kg | A bunny rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A1` | Cryogenically Frozen Spotted Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Tortoise_A2` | Cryogenically Frozen Spotted Tortoise | 1 | 5 kg | A Tortoise rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A6` | Cryogenically Frozen Striped Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Dog_D1` | Cryogenically Frozen Tan Laika | 1 | 5 kg | A Dog preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Cat_C` | Cryogenically Frozen Tortoise Shell Ragdoll Cat | 1 | 5 kg | A Cat preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Fox_A2` | Cryogenically Frozen White Fox | 1 | 5 kg | A fox rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Horse_A3` | Cryogenically Frozen White Horse | 1 | 10 kg | A Horse preserved in a cryogenic stasis that can be deployed and defrosted on planet. |
| `Workshop_Bunny_A1` | Cryogenically Frozen White Long-Haired Bunny | 1 | 5 kg | A bunny rescued from an orbital lab, frozen and waiting for its new owner. |
| `Workshop_Lizard_A7` | Cryogenically Frozen Yellow Lizard | 1 | 5 kg | A lizard rescued from an orbital lab, frozen and waiting for its new owner. |
| `Chefs_Backpack` | Culinex Backpack | 1 | 0.5 kg | A handy backpack to cover all your cooking needs. |
| `Farmers_Backpack` | Cultivar Backpack | 1 | 0.5 kg | A handy backpack to cover all your farming needs. |
| `Meta_Carbon_Arms_Beta` | CX-400 Arms Armor | 1 | 0.5 kg | The latest technology designed to assist with mining and felling. |
| `Meta_Carbon_Chest_Beta` | CX-400 Chest Armor | 1 | 1.5 kg | The latest technology designed to assist with mining and felling. |
| `Meta_Carbon_Feet_Beta` | CX-400 Feet Armor | 1 | 0.5 kg | The latest technology designed to assist with mining and felling. |
| `Meta_Carbon_Head_Beta` | CX-400 Head Armor | 1 | 1 kg | The latest technology, designed to assist with mining and felling. |
| `Meta_Carbon_Legs_Beta` | CX-400 Legs Armor | 1 | 1.5 kg | The latest technology designed to assist with mining and felling. |
| `Larkwell_Armor_White_Arms` | Deepground Arm Armor | 1 | 1 kg | Part of an armor set designed with the comforts of cave living in mind. |
| `Larkwell_Armor_White_Chest` | Deepground Chest Armor | 1 | 1 kg | Part of an armor set designed with the comforts of cave living in mind. |
| `Larkwell_Armor_White_Feet` | Deepground Feet Armor | 1 | 1 kg | Part of an armor set designed with the comforts of cave living in mind. |
| `Larkwell_Armor_White_Head` | Deepground Head Armor | 1 | 1 kg | Part of an armor set designed with the comforts of cave living in mind. |
| `Larkwell_Armor_White_Legs` | Deepground Leg Armor | 1 | 1 kg | Part of an armor set designed with the comforts of cave living in mind. |
| `Meta_Biolab_Inhaler_Scorpion` | Defensive Combat Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist with surviving a wildlife attack. |
| `Meta_Module_Poison_Resistance` | Detoxifier Module | 1 | 0.1 kg | Releases a steady micro dose of antivenom, enhancing poison resistance. |
| `Meta_Module_Consumption` | DoseUp Module | 1 | 0.1 kg | Micro-doses the user with a high-potency enzyme supplement to reduce food, water and oxygen consumption. |
| `Meta_Stamina_Gel` | Endurogel | 1 | 0.25 kg | A blend of natural ingredients and highly synthetic stimulants that temporarily slows stamina loss. |
| `Mission_Knife_Lion` | Exotic Infused Knife | 1 | 0.5 kg | Exotic infused blade, good for gathering rare meat |
| `MetaResource` | Exotics | 20 | 0.5 kg | Exotic matter, an impossibility in your hands. Use an Orbital Exchange Interface to send to orbit. |
| `Explorers_Backpack` | Explorer Backpack | 1 | 0.5 kg | A handy backpack to help you on your travels. |
| `Meta_Module_ExposureResist` | Exposure Resist Module | 1 | 0.1 kg | A Module for greatly increasing exposure resistance. |
| `Meta_Fiber_Seed` | Fiber Farming Packet | 1 | 0.1 kg | Right click to open a packet of Fiber Seeds that have been stabilised for off-world farming |
| `Envirosuit_Deluxe` | First Cohort Envirosuit | 1 | 0.1 kg | A rare, early-model First Cohort envirosuit, issued exclusively to pioneer prospectors on the planet. |
| `Meta_Fishfinder` | FISH | 1 | 1 kg | Fish Identification and Scanning Hardware. A handheld device that scans the waterbodies at the present location for fish like creatures. |
| `Meta_Module_Fishing` | Fisher's Module | 1 | 0.1 kg | A handy module that assists your envirosuit in locating a greater variety of aquatic life in the waterways of Icarus. |
| `Meta_Module_Food` | Food Consumption Module | 1 | 0.1 kg | A Module for greatly reducing food consumption. |
| `LegendaryWeapon_Black_Wolf_Revolver` | Frontier Revolver | 1 | 2.5 kg | A Prototype Upgradeable Revolver created via studying of the Black Wolf. |
| `LegendaryWeapon_IceMammoth_Sledgehammer` | Frostbreaker | 1 | 10 kg | A Prototype Upgradeable Sledgehammer created via studying of the Rimetusk mutated mammoth. |
| `Ape_Attachment` | Garganutan Force Attachment | 1 | 0.5 kg | An attachment which increases melee damage and has a blunt force trauma chance. |
| `Meta_Garlic_Seed` | Garlic Farming Packet | 1 | 0.1 kg | Right click to open a packet of Garlic Seeds that have been stabilised for off-world farming |
| `Mining_Backpack` | Gatherer's Backpack | 1 | 0.5 kg | A reinforced backpack that greatly reduces the weight of ore and wood carried. |
| `Scorpion_Attachment_Armor` | Giant Scorpion Thorns Attachment | 1 | 1 kg | An attachment that grants a chance to return damage to the attacker. |
| `Meta_Soda` | Go | 1 | 0.25 kg | Xigo's flagship lifestyle beverage. |
| `Meta_WildTea_Seed` | Gorse Farming Packet | 1 | 0.1 kg | Right click to open a packet of Gorse Seeds that have been stabilised for off-world farming |
| `Slug_Attachment` | Hammerhead Slime Attachment | 1 | 0.5 kg | An attachment that imbues your attacks with slowing effects and increases your resistance to slows. |
| `Meta_Module_Beta` | Healing Boost Module | 1 | 0.5 kg | Enables prospectors near you to heal from afflictions faster. Buff does not apply to the wearer. |
| `Meta_Module_HeatResist` | Heat Resist Module | 1 | 0.1 kg | A Module for greatly increasing heat resistance. |
| `Meta_Biolab_Inhaler_Sandworm` | Heat Survival Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist your body with temperature regulation. |
| `LegendaryWeapon_LavaHunter_FlameThrower` | Heavy Flamethrower | 1 | 10 kg | A Prototype Upgradeable Flamethrower created via studying of the Lava Hunter. |
| `Extractor_Meta` | IC-001 Extractor | 1 | 2 kg | A portable mining unit powered by the IC-001 Power Source, used to extract resources from Exotics deposits. |
| `Meta_Power_Source` | IC-001 Prototype Power Source | 1 | 0.5 kg | Used to power the IC-001 Extractor. Single use. Cannot be returned to Station. |
| `Radar_Meta` | IC-001 Radar | 1 | 2 kg | Portable Exotics detection unit, uses an internal power system that attracts a large amount of wildlife when active. Approximate directional arc shown on your map. |
| `LegendaryWeapon_IceMammoth_Sledgehammer_Ammo` | Ice | 100 | 0.02 kg | Frozen water, can be melted for drinking. |
| `Meta_Spear_Inaris_Bravo` | Inaris "Agua" Spear | 1 | 1 kg | A sturdily built spear with excellent grip |
| `Meta_Arrow_Inaris_Alpha` | Inaris "Aruda" Arrow | 100 | 0.02 kg | Good value arrows, nothing less |
| `Meta_Arrow_Set_Inaris_Alpha` | Inaris "Aruda" Arrow Bundle | 1 | 0.02 kg | 25 good value arrows, nothing less. 'CONSUME' to open bundle. |
| `Meta_Arrow_Inaris_Charlie` | Inaris "Biana" Arrow | 100 | 0.02 kg | Not your typical 3D printed arrow |
| `Meta_Arrow_Inaris_Set_Charlie` | Inaris "Biana" Arrow Bundle | 1 | 0.5 kg | A set of 25 well engineered, lightweight arrows. 'CONSUME' to open bundle. |
| `Meta_Knife_Inaris_Delta` | Inaris "Cerulean" Knife | 1 | 0.5 kg | The perfect knife to hone your skills with |
| `Meta_Pickaxe_Inaris_Delta` | Inaris "Claret" Pickaxe | 1 | 1 kg | A sturdy pickaxe that gets the job done |
| `Meta_Spear_Inaris_Charlie` | Inaris "Cobalt" Spear | 1 | 1 kg | A well made spear that's also lightweight |
| `Meta_Knife_Inaris_Charlie` | Inaris "Crimson" Knife | 1 | 0.5 kg | A trusty blade to keep by your side |
| `Meta_Axe_Inaris_Delta` | Inaris "Dawn" Axe | 1 | 1 kg | A simple but efficient tool |
| `Meta_Axe_Inaris_Alpha` | Inaris "Dias" Axe | 1 | 1 kg | An axe geared towards felling trees and chopping lumber |
| `Meta_Spear_Inaris_Delta` | Inaris "Dusk" Spear | 1 | 1 kg | A reliable addition to your arsenal |
| `Meta_Axe_Inaris_Charlie` | Inaris "Ersa" Axe | 1 | 1 kg | A solid addition to your belt |
| `Meta_Spear_Inaris_Alpha` | Inaris "Gris" Spear | 1 | 1 kg | Slow your foes with this hunting spear |
| `Meta_Crossbow_Inaris_B` | Inaris "Heavy" Crossbow | 1 | 1.5 kg | The heavy draw on this weapon causes a slower reload, but adds far more damage. |
| `Meta_Sickle_Inaris_03` | Inaris "Icy" Sickle | 1 | 1 kg | A sickle that is kept frosty due to the research into super cooled ice. |
| `Envirosuit_Inaris_Alpha` | Inaris "Lua" Envirosuit | 1 | 0.5 kg | An envirosuit with plenty of slots for upgrades to keep on your person. |
| `Meta_Crossbow_Inaris_C` | Inaris "Lune" Crossbow | 1 | 1 kg | A reliable crossbow to give you an edge in combat. |
| `Meta_Arrow_Inaris_Delta` | Inaris "Netch" Arrow | 100 | 0.02 kg | Well crafted metal polymer arrows |
| `Meta_Arrow_Inaris_Set_Delta` | Inaris "Netch" Arrow Bundle | 1 | 0.5 kg | A set of 25 well engineered, lightweight arrows. 'CONSUME' to open bundle. |
| `Meta_Pickaxe_Inaris_Alpha` | Inaris "Neves" Pickaxe | 1 | 1 kg | A heavy tool to mine with off-world |
| `Meta_Pickaxe_Inaris_Bravo` | Inaris "Night" Pickaxe | 1 | 1 kg | A metal base gives this mining axe great grip |
| `Meta_Crossbow_Inaris_A` | Inaris "Rapid" Crossbow | 1 | 1 kg | A high powered Crossbow that's quick to reload. |
| `Meta_Sickle_Inaris_00` | Inaris "Reaper" Sickle | 1 | 1 kg | A sickle designed for reaping as many seeds as possible. |
| `Meta_Arrow_Inaris_Bravo` | Inaris "Rouge" Arrow | 100 | 0.02 kg | Sturdy arrows that fly mostly true |
| `Meta_Arrow_Inaris_Set_Bravo` | Inaris "Rouge" Arrow Bundle | 1 | 0.5 kg | A set of 25 well engineered, lightweight arrows. 'CONSUME' to open bundle. |
| `Meta_Axe_Inaris_Bravo` | Inaris "Sali" Axe | 1 | 1 kg | Slightly lighter, but less durable |
| `Meta_Sickle_Inaris_02` | Inaris "Scorch" Sickle | 1 | 1 kg | A sickle which emits heat thanks to its obsidian core. |
| `Meta_Knife_Inaris_Bravo` | Inaris "Shade" Knife | 1 | 0.5 kg | A truly keen blade |
| `Meta_Crossbow_Inaris_D` | Inaris "Sole" Crossbow | 1 | 1 kg | One of Inaris' top-selling models. |
| `Meta_Sickle_Inaris_01` | Inaris "Thorn" Sickle | 1 | 1 kg | A sickle infused with distilled miasmic coating to provide bonuses when harvesting. |
| `Meta_Knife_Inaris_Alpha` | Inaris "Ventura" Knife | 1 | 0.5 kg | The perfect knife for hunting and skinning |
| `Meta_Pickaxe_Inaris_Charlie` | Inaris "Viridian" Pickaxe | 1 | 1 kg | A base model that performs well |
| `Meta_Flashlight` | Inaris Flashlight | 1 | 0.35 kg | A long-lasting LED flashlight for navigating in the dark. Can be recharged in a Charging Station or with a Powerbank. |
| `Workshop_Lantern` | Inaris Lantern | 1 | 0.25 kg | An LED Lantern for illuminating dark corners. Can be recharged in a Charging Station. |
| `Meta_Powerbank` | Inaris Powerbank | 1 | 3 kg | Next-gen power solution for recharging devices. Use it on the go by activating it with a device in need of power in your inventory. |
| `Tech_Backpack` | Ion Backpack | 1 | 0.5 kg | A handy backpack to assist your creative endeavours. |
| `Meta_Module_ItemWear` | Item Wear Module | 1 | 0.1 kg | A Module for greatly reducing item wear and tear. |
| `LegendaryWeapon_Sandworm_Crossbow` | Javelin Launcher | 1 | 15 kg | A Prototype Upgradeable Javelin Launcher created via studying of the Sandworm. |
| `Meta_Module_Fall_Damage` | KickFall Module | 1 | 0.1 kg | Drastic movement causes a piezoelectric sensor to deliver an electric charge to a small fragment of exotics, briefly reducing mass and diminishing fall damage. |
| `LegendaryWeapon_Scorpion_Rifle` | Kinetic Rifle | 1 | 5 kg | A Prototype Upgradeable Rifle created via studying of the Giant Scorpion. |
| `Meta_Kiwi_Fruit_Seed` | Kiwi Fruit Farming Packet | 1 | 0.1 kg | Right click to open a packet of Kiwi Fruit Seeds that have been stabilised for off-world farming |
| `Meta_Kumara_Seed` | Kumara Farming Packet | 1 | 0.1 kg | Right click to open a packet of Kumara Seeds that have been stabilised for off-world farming |
| `Envirosuit_Larkwell_Bravo` | Larkwell "Bulwark" Envirosuit | 1 | 0.1 kg | The Larkwell Bulwark is your defense against the elements. Integrated with adaptive climate control technology. |
| `Envirosuit_Larkwell_Alpha` | Larkwell "Haulier" Envirosuit | 1 | 0.1 kg | A highly upgradable Envirosuit with expanded storage. Purpose built for the prospector who wants to carry it all. |
| `Meta_Arrow_Set_Larkwell_Standard` | Larkwell Arrow Bundle | 1 | 0.5 kg | A set of 25 well engineered, lightweight arrows. 'CONSUME' to open bundle. |
| `Meta_Arrow_Set_Larkwell_Ballistic` | Larkwell Ballistic Arrow Bundle | 1 | 0.5 kg | A set of 25 arrows that explode on impact in addition to the damage from the initial hit. 'CONSUME' to open bundle. |
| `Meta_Arrow_Set_Larkwell_Bleed` | Larkwell Bleed Arrow Bundle | 1 | 0.5 kg | A set of 25 barbed arrows that cause bleeding, lasting 30s and dealing 3-7 damage per second. 'CONSUME' to open bundle. |
| `Meta_Bolt_Set_Larkwell_Standard` | Larkwell Bolt Bundle | 1 | 0.5 kg | A set of 25 well engineered, lightweight bolts. 'CONSUME' to open bundle. |
| `Meta_Bolt_Set_Larkwell_Electroshock` | Larkwell Charged Bolt Bundle | 1 | 0.5 kg | A set of 25 well engineered, charged bolts. 'CONSUME' to open bundle. |
| `Meta_Bolt_Set_Larkwell_Explosive` | Larkwell Explosive Bolt Bundle | 1 | 0.5 kg | A set of 25 well engineered, explosive bolts. 'CONSUME' to open bundle. |
| `Meta_Arrow_Larkwell_Standard` | Larkwell Martinez Arrow | 100 | 0.03 kg | A well engineered, lightweight arrow. |
| `Meta_Axe_Larkwell` | Larkwell Martinez Axe | 1 | 1 kg | A well-honed, but less durable axe. |
| `Meta_Arrow_Larkwell_Ballistic` | Larkwell Martinez Ballistic Arrow | 100 | 0.05 kg | An arrow that explodes on impact in addition to the damage from the initial hit. |
| `Meta_Arrow_Larkwell_Bleed` | Larkwell Martinez Bleed Arrow | 100 | 0.03 kg | A barbed arrow that causes bleeding, lasting 30s and dealing 3-7 damage per second. |
| `Meta_Bolt_Larkwell_Standard` | Larkwell Martinez Bolt | 100 | 0.03 kg | A standard bolt from a trusted brand. |
| `Meta_Bolt_Larkwell_Electroshock` | Larkwell Martinez Charged Bolt | 100 | 0.03 kg | A bolt from a trusted brand that delivers a hefty electrical shock on impact. |
| `Meta_Bow_Larkwell` | Larkwell Martinez Compound Bow | 1 | 2 kg | A powerful, military-grade Compound Bow. |
| `Meta_Bolt_Larkwell_Explosive` | Larkwell Martinez Explosive Bolt | 100 | 0.03 kg | A bolt from a trusted brand that explodes on impact. |
| `Meta_Hammer_Larkwell` | Larkwell Martinez Hammer | 1 | 1 kg | A well made, mid-range repair hammer. |
| `Meta_Heated_Canteen_Larkwell` | Larkwell Martinez Heated Canteen | 1 | 1 kg | An advanced canteen that can be used to heat and store water at your desired temperature. |
| `Meta_Knife_Larkwell` | Larkwell Martinez Knife | 1 | 0.5 kg | A keen blade, honed to perfection. |
| `Meta_Backpack_Larkwell_Alpha` | Larkwell Martinez Mercenary Backpack | 1 | 0.5 kg | Provides excellent utilities for those who prefer a shotgun to a bow. |
| `Meta_Oxygen_Tank_Larkwell` | Larkwell Martinez Oxygen Tank | 1 | 0.2 kg | An advanced oxygen tank with brand-new filters to improve vigor and air quality planetside. |
| `Meta_Pickaxe_Larkwell` | Larkwell Martinez Pickaxe | 1 | 1 kg | A miner's best friend. |
| `Meta_Bolt_Larkwell_Piercing` | Larkwell Martinez Piercing Bolt | 100 | 0.03 kg | A bolt from a trusted brand that easily pierces through most materials on impact. |
| `Meta_Sickle_Larkwell` | Larkwell Martinez Sickle | 1 | 1 kg | A mid-range sickle, perfect for gathering. |
| `Meta_Spear_Larkwell` | Larkwell Martinez Spear | 1 | 2 kg | A tough and deadly multi-purpose weapon. |
| `Meta_Backpack_Larkwell_Beta` | Larkwell Martinez Tactical Backpack | 1 | 0.5 kg | Provides a huge boost to your storage capacity. |
| `Meta_Arrow_Larkwell_Tazer` | Larkwell Martinez Tazer Arrow | 100 | 0.05 kg | An arrow that can slow it's target for 4s, dealing 40-120 damage over that time period. The stronger the target, the more likely it is to resist the effects. |
| `Meta_Bolt_Set_Larkwell_Piercing` | Larkwell Piercing Bolt Bundle | 1 | 0.5 kg | A set of 25 well engineered, piercing bolts. 'CONSUME' to open bundle. |
| `Meta_Arrow_Set_Larkwell_Tazer` | Larkwell Tazer Arrow Bundle | 1 | 0.5 kg | A set of 25 arrows that can slow its target for 4s, dealing 40-120 damage over that time period. The stronger the target, the more likely it is to resist the effects. 'CONSUME' to open bundle. |
| `Lava_Hunter_Attachment` | Lava Hunter Scorch Attachment | 1 | 0.5 kg | An attachment that grants fire damage and chance to burn on melee weapons. |
| `Meta_Biolab_Inhaler_LavaHunter` | Lava Survival Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist your body with molten magma. |
| `Biomass` | Legendary Biomass | 30 | 0.75 kg | A biomass carefully extracted from a Legendary Creature. Use an Orbital Exchange Interface to send to orbit. |
| `Licence` | Legendary Licence | 1 | 0.01 kg | A Licence which allows the purchasing of a Legendary Item. |
| `Meta_Lily_Seed` | Lily Farming Packet | 1 | 0.1 kg | Right click to open a packet of Lily Seeds that have been stabilised for off-world farming |
| `Meta_Module_Fire_Resistance` | Lowburn Module | 1 | 0.1 kg | Improves fire resistance by harnessing exotics' quasi-negative mass to create a nonlinear energy sink. |
| `Meta_Module_Movement` | Mass Dampener Module | 1 | 0.1 kg | Experimental, exotics-assisted movement enhancement unit. |
| `Meta_Module_Melee` | Melee Module | 1 | 0.1 kg | A Module for greatly increasing melee damage, and reducing melee damage taken |
| `Meta_Ration` | MicroMeal | 1 | 0.25 kg | Agrizero's finest synthetic food product |
| `Meta_Module_Caving` | Miner's Module | 1 | 0.1 kg | A handy module that assists your envirosuit in protecting you from threats found in the cave systems of Icarus. |
| `LegendaryWeapon_GolemGauntlet` | Mining Armature | 1 | 8 kg | A Prototype Upgradeable Gauntlet created via studying of the Quarrite. Primarily used for mining. |
| `Meta_Mushroom_Seed` | Mushroom Farming Packet | 1 | 0.1 kg | Right click to open a packet of Mushroom Seeds that have been stabilised for off-world farming |
| `Meta_Axe_Printed` | MXC Axe | 1 | 0.1 kg | A low grade 3D-printed metal axe. |
| `Meta_Campfire_Printed` | MXC Campfire | 1 | 5 kg | A simple, prefabricated campfire for heat, light and cooking, designed to remain lit under all conditions. |
| `Workshop_Cooker` | MXC Camping Cooker | 1 | 3.5 kg | A convenient cooking solution for a prospector on the go. |
| `Workshop_Heater` | MXC Camping Heater | 1 | 5 kg | A convenient heating solution for a prospector on the go. |
| `Meta_Cot_Printed` | MXC Cot | 1 | 7.5 kg | Once placed in shelter, a bed can be set as a respawn location. Can also be used to sleep through the night. |
| `Meta_Crate_Printed` | MXC Crate | 1 | 2 kg | A premade crate to store your supplies |
| `Workshop_Dehumidifier` | MXC Dehumidifier | 1 | 20 kg | A handy piece of equipment that runs off of a Hydrazine canister. Supports extended cave habitation by providing protection against cavern-dwelling parasites. |
| `Meta_Firewhacker_Printed` | MXC Fire Whacker | 1 | 0.1 kg | A 3D printed fire fighting device. |
| `Meta_Arrow_Printed_Charlie` | MXC Flange Arrow | 100 | 0.02 kg | Metallic 3D printed arrows with a micro-barbed head designed for inflicting lethal wounds. |
| `Meta_Arrow_Set_Printed_Charlie` | MXC Flange Arrow Bundle | 1 | 0.1 kg | Five swiftly printed metal polymer arrows with micro-barbed heads, designed to inflict more lethal wounds. 'CONSUME' to open bundle. |
| `Biofuel_Can_Meta` | MXC Fuel Canister | 1 | 1 kg | A makeshift fuel canister, that can hold biofuel, comes prefilled. |
| `Meta_Furnace_Printed` | MXC Furnace | 1 | 5 kg | A premade furnace for all of your basic smelting needs |
| `Meta_Hammer_Printed` | MXC Hammer | 1 | 1 kg | A 3D printed repair hammer. |
| `Workshop_Hydrazine_Container` | MXC Hydrazine Canister | 1 | 2 kg | A canister to power your applicable MXC equipment. |
| `Meta_Knife_Printed` | MXC Knife | 1 | 0.1 kg | A 3D printed metal hunting knife of no great quality. |
| `Meta_Arrow_Printed_Beta` | MXC Nerve Arrow | 100 | 0.02 kg | 3D printed arrows tipped with a fast-acting nerve agent that slows targets. |
| `Meta_Arrow_Set_Printed_Beta` | MXC Nerve Arrow Bundle | 1 | 0.1 kg | Five arrows tipped with a rapid-action nerve agent that slows targets. 'CONSUME' to open bundle. |
| `Meta_Oxite_Dissolver_Printed` | MXC Oxite Dissolver | 1 | 5 kg | A lightweight dissolver to fill a container with Oxygen. |
| `Meta_Pickaxe_Printed` | MXC Pickaxe | 1 | 0.1 kg | An entry-level 3D printed metal pickaxe. |
| `Oil_Can_Meta` | MXC Refined Oil Canister | 1 | 1 kg | A makeshift oil canister, that can hold Refined Oil, comes pre-filled. |
| `Meta_Sickle_Printed` | MXC Sickle | 1 | 1 kg | A metallic polymer blade, increasing harvesting yield. |
| `Meta_Spear_Printed` | MXC Spear | 1 | 1 kg | A low quality, but perfectly serviceable 3D printed spear. |
| `Meta_Arrow_Printed_Alpha` | MXC Venom Arrow | 100 | 0.02 kg | A box of low-cost metallic 3D printed arrows, spiked with poison refined from Icarus marine life. |
| `Meta_Arrow_Set_Printed_Alpha` | MXC Venom Arrow Bundle | 1 | 0.1 kg | Five low-cost, metallic 3D printed arrows, spiked with poison refined from Icarus marine life. 'CONSUME' to open bundle. |
| `Carbon_Arms` | Naneo Arms Armor | 1 | 0.5 kg | High strength, lightweight graphene nano-lattice armor from Norex. |
| `Carbon_Chest` | Naneo Chest Armor | 1 | 1.5 kg | High strength, lightweight graphene nano-lattice armor from Norex. |
| `Carbon_Feet` | Naneo Feet Armor | 1 | 0.5 kg | High strength, lightweight graphene nano-lattice armor from Norex. |
| `Carbon_Head` | Naneo Head Armor | 1 | 1 kg | High strength, lightweight graphene nano-lattice armor from Norex. |
| `Carbon_Legs` | Naneo Legs Armor | 1 | 1.5 kg | High strength, lightweight graphene nano-lattice armor from Norex. |
| `Meta_Module_Night` | Night Module | 1 | 0.1 kg | A Module for greatly increasing night movement speed and reducing food consumption at night |
| `Meta_Biolab_Inhaler_SwampApe` | Noxious Logging Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist gathering infected bark. |
| `Meta_Biolab_Inhaler_Hammerhead` | Noxious Mining Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals, assists with gathering ore. |
| `Meta_Onion_Seed` | Onion Farming Packet | 1 | 0.1 kg | Right click to open a packet of Onion Seeds that have been stabilised for off-world farming |
| `Saddle_Overrider` | Overrider Saddle | 1 | 1.5 kg | An exclusive saddle for the Moa and Ubis. |
| `Meta_Oxygen_Gel` | Oxygel | 1 | 0.25 kg | Agrizero's patented gel supplement lowers the heart rate, reducing oxygen consumption. |
| `Meta_Module_Oxygen` | Oxygen Consumption Module | 1 | 0.1 kg | A Module for greatly reducing oxygen consumption. |
| `Meta_Module_Inventory_Slots` | Patcher I Module | 1 | 0.1 kg | Provides three extra inventory slots. |
| `Meta_Module_Inventory_Slots_2` | Patcher II Module | 1 | 0.1 kg | Provides six extra inventory slots. |
| `Meta_Module_Taming` | Pheromone Module | 1 | 0.1 kg | A handy module that assists your envirosuit with pheromones to encourage the best from your tamed creatures. |
| `Meta_Module_PlayerTracker` | Player Tracker Module | 1 | 0.1 kg | Provides realtime location data on team members. |
| `Module_Player_Tracker` | Player Tracker Module | 1 | 0.1 kg | Provides realtime location data on team members. |
| `Meta_Potato_Seed` | Potato Farming Packet | 1 | 0.1 kg | Right click to open a packet of Potato Seeds that have been stabilised for off-world farming |
| `Meta_PricklyPear_Seed` | Prickly Pear Farming Packet | 1 | 0.1 kg | Right click to open a packet of Prickly Pear Seeds that have been stabilised for off-world farming |
| `Meta_Module_Highlight` | Projectile Highlight Module | 1 | 0.1 kg | A Module for highlighting any projectile |
| `Meta_Module_Wounds` | Protection Module | 1 | 0.1 kg | A handy module that assists your envirosuit with extra layers of protection against flesh wounds. |
| `Meta_Pumpkin_Seed` | Pumpkin Farming Packet | 1 | 0.1 kg | Right click to open a packet of Pumpkin Seeds that have been stabilised for off-world farming |
| `Saddle_QuickTamer` | Quick Tamer Saddle | 1 | 2 kg | Drastically increases the taming speed of nearby creatures. |
| `Meta_Module_Radiation` | Radiation Protection Module | 1 | 0.1 kg | Provides some basic Radiation Protection to your Envirosuit. |
| `Meta_Reed_Seed` | Reed Farming Packet | 1 | 0.1 kg | Right click to open a packet of Reed Seeds that have been stabilised for off-world farming |
| `Meta_Biolab_Inhaler_AlphaWolf` | Regenerative Combat Inhaler | 1 | 0.1 kg | An inhaler that delivers a concentrated dose of UDA-approved chemicals which may assist your body with health and stamina regulation. |
| `Ren` | Ren | 1000 | 0.01 kg | The main currency used by the UDA. Prospectors take on contracts to Earn this so they can purchase and upgrade gear. Use an Orbital Exchange Interface to send to orbit. |
| `Meta_Rhubarb_Seed` | Rhubarb Farming Packet | 1 | 0.1 kg | Right click to open a packet of Rhubarb Seeds that have been stabilised for off-world farming |
| `IceMammoth_Attachment_Melee` | Rimetusk Frost Attachment | 1 | 1 kg | An attachment that has a chance to inflict Freeze on hit creatures. |
| `Sandworm_Attachment_Armor` | Sandworm Plating Attachment | 1 | 1 kg | An attachment that improves physical resistance but lowers fire resistance. |
| `Workshop_Sawblade_Bundle` | Sawblade Workshop Bundle | 1 | 0.25 kg | A Stack of 20 Sawblades for the Timber Extraction Unit. 'CONSUME' to open box. |
| `Envirosuit_Larkwell_White` | Scouts Arctic Envirosuit | 1 | 0.1 kg | A specialised envirosuit designed for the Eden Scouts. |
| `Meta_Hammer_Shengong_Beta` | Shengong "Akira" Hammer | 1 | 1.5 kg | A highly economic and affordable design, like so many Shengong products. |
| `Envirosuit_Shengong` | Shengong "Bihu" Envirosuit | 1 | 0.1 kg | Enhanced heat resistance with extended resource and module capacity. |
| `Meta_Knife_Shengong_Beta` | Shengong "Daokou" Knife | 1 | 0.1 kg | Resilient, if unremarkable. |
| `Meta_Spear_Shengong_Charlie` | Shengong "Dida" Spear | 1 | 1 kg | A decent spear that knows exactly what it is. |
| `Meta_Pickaxe_Shengong_Beta` | Shengong "Dong" Pickaxe | 1 | 0.1 kg | A robust and hard-bladed alloy steel mining axe. |
| `Envirosuit_Shengong_2` | Shengong "Dongtian" Envirosuit | 1 | 0.1 kg | Offers reinforced insulation for cold-weather environments with extended resource and module capacity. |
| `Meta_Spear_Shengong_Beta` | Shengong "Gong Bu" Spear | 1 | 1 kg | Doesn't need to last a lifetime, to save one. |
| `Meta_Axe_Shengong_Alpha` | Shengong "Heike" Axe | 1 | 0.1 kg | A single-bit axe with 3D-printed handle and metallic head. |
| `Meta_Canteen_Shengong` | Shengong "Hulu" Canteen | 1 | 1 kg | A durable and economic water container. |
| `Meta_Bow_Shengong_Beta` | Shengong "Ji" Bow | 1 | 0.1 kg | A powerful, if not especially durable recurve design. |
| `Meta_Bow_Shengong_Alpha` | Shengong "Jijing" Bow | 1 | 0.1 kg | An affordable, reliable and efficient bow with acceptable performance. |
| `Meta_Spear_Shengong_Delta` | Shengong "Jiju" Spear | 1 | 1 kg | A minor miracle of low cost production. |
| `Meta_Pickaxe_Shengong_Delta` | Shengong "Jushi" Pickaxe | 1 | 0.1 kg | A basic pickaxe, robust if mass-produced. |
| `Meta_Pickaxe_Shengong_Alpha` | Shengong "Kuang" Pickaxe | 1 | 0.1 kg | A high yield, heavy mining tool from an industrial giant. |
| `Meta_Axe_Shengong_Charlie` | Shengong "Lie" Axe | 1 | 0.1 kg | A basic, but respectable felling tool. |
| `Meta_Oxygen_Tank_Shengong` | Shengong "Liwei" O2 Tank | 1 | 0.1 kg | A cheap, reliable air system. |
| `Meta_Knife_Shengong_Alpha` | Shengong "Qie" Knife | 1 | 0.1 kg | A heavy, powerful blade, but takes extra energy to use effectively. |
| `Meta_Axe_Shengong_Beta` | Shengong "Sen" Axe | 1 | 0.1 kg | An efficient, if less than durable harvesting implement. |
| `Meta_Knife_Shengong_Charlie` | Shengong "Shui" Knife | 1 | 0.1 kg | A strong, if weighty close quarters weapon. |
| `Meta_Knife_Shengong_Delta` | Shengong "Sichou" Knife | 1 | 0.1 kg | A basic but brutal straight-back skinning knife. |
| `Meta_Pickaxe_Shengong_Charlie` | Shengong "Sui Shi" Pickaxe | 1 | 0.1 kg | A serviceable pickaxe, with an edge for fine metal. |
| `Meta_Hammer_Shengong_Alpha` | Shengong "Tetsuo" Hammer | 1 | 1.5 kg | A highly economic and affordable repair hammer, like so many Shengong products. |
| `Meta_Arrow_Shengong` | Shengong "Wenhe" Arrow | 100 | 0.02 kg | Arrows of decent quality, if unremarkable performance. |
| `Meta_Arrow_Set_Shengong` | Shengong "Wenhe" Arrow Bundle | 1 | 0.5 kg | 25 arrows of decent quality, if unremarkable performance. 'CONSUME' to open bundle. |
| `Meta_Spear_Shengong_Alpha` | Shengong "Xingxing" Spear | 1 | 1 kg | The Xingxing may not excel in any area, but represents unalloyed adequacy. |
| `Meta_Bandage_Shengong` | Shengong "Yeying" Bandage | 1 | 0.1 kg | Antimicrobial impregnated gauze bandages. |
| `Meta_Bow_Shengong_Charlie` | Shengong "Zhang Hu" Bow | 1 | 0.1 kg | Decently accurate, modestly priced. |
| `Meta_Axe_Shengong_Echo` | Shengong CY7 Axe | 1 | 0.1 kg | A brand new take on the classic Prospector's Axe. The next generation of tools on Icarus. |
| `Meta_Bow_Shengong_Echo` | Shengong CZ4 Bow | 1 | 0.1 kg | A brand new take on the classic Prospector's Bow. The next generation of tools on Icarus. |
| `Meta_Knife_Shengong_Echo` | Shengong DL7 Knife | 1 | 0.1 kg | A brand new take on the classic Prospector's Knife. The next generation of tools on Icarus. |
| `Meta_Bow_Shengong_Delta` | Shengong HS2 Bow | 1 | 0.1 kg | A brand new take on the classic Prospector's Bow. The next generation of tools on Icarus. |
| `Meta_Spear_Shengong_Echo` | Shengong PF1 Spear | 1 | 0.1 kg | A brand new take on the classic Prospector's Spear. The next generation of tools on Icarus. |
| `Meta_Pickaxe_Shengong_Echo` | Shengong UT5 Pickaxe | 1 | 0.1 kg | A brand new take on the classic Prospector's Pickaxe. The next generation of tools on Icarus. |
| `Dropship_Grenade_Workshop` | Sinotai Dropship Recall Beacon | 1 | 0.5 kg | Once thrown if the landing area is determined to be valid, will call your dropship to your current location. |
| `Solar_Backpack` | Solar Backpack | 1 | 1 kg | While in sunny environments can charge any battery powered items contained within the inventory. |
| `Meta_Squash_Seed` | Squash Farming Packet | 1 | 0.1 kg | Right click to open a packet of Squash Seeds that have been stabilised for off-world farming |
| `Meta_Carbon_Arms_Alpha` | ST-700 Arms Armor | 1 | 0.5 kg | A lightweight piece of armor designed with stealth and movement in mind. |
| `Meta_Carbon_Chest_Alpha` | ST-700 Chest Armor | 1 | 1.5 kg | A lightweight piece of armor designed with stealth and movement in mind. |
| `Meta_Carbon_Feet_Alpha` | ST-700 Feet Armor | 1 | 0.5 kg | A lightweight piece of armor designed with stealth and movement in mind. |
| `Meta_Carbon_Head_Alpha` | ST-700 Head Armor | 1 | 1 kg | A lightweight piece of armor designed with stealth and movement in mind. |
| `Meta_Carbon_Legs_Alpha` | ST-700 Legs Armor | 1 | 1.5 kg | A lightweight piece of armor designed with stealth and movement in mind. |
| `Bulky_Armor_Arms` | Stabilization Arm Armor | 1 | 2 kg | Uses advanced medical technology to provide chemicals directly into the bloodstream to promote recovery. |
| `Bulky_Armor_Chest` | Stabilization Chest Armor | 1 | 2 kg | Uses advanced medical technology to provide chemicals directly into the bloodstream to promote recovery. |
| `Bulky_Armor_Feet` | Stabilization Feet Armor | 1 | 2 kg | Uses advanced medical technology to provide chemicals directly into the bloodstream to promote recovery. |
| `Bulky_Armor_Head` | Stabilization Head Armor | 1 | 2 kg | Uses advanced medical technology to provide chemicals directly into the bloodstream to promote recovery. |
| `Bulky_Armor_Legs` | Stabilization Leg Armor | 1 | 2 kg | Uses advanced medical technology to provide chemicals directly into the bloodstream to promote recovery. |
| `Exotic_Red` | Stabilized Exotic | 20 | 2 kg | Exotic matter, an impossibility in your hands. Use an Orbital Exchange Interface to send to orbit. |
| `Meta_Module_StaminaRegen` | Stamina Regen Module | 1 | 0.1 kg | A Module for greatly increasing stamina regeneration. |
| `Meta_Strawberry_Seed` | Strawberry Farming Packet | 1 | 0.1 kg | Right click to open a packet of Strawberry Seeds that have been stabilised for off-world farming |
| `Meta_Module_Alpha` | Strength Boost Module | 1 | 0.5 kg | Enables prospectors near you to carry more weight. Buff does not apply to the wearer. |
| `Meta_SugarCane_Seed` | Sugar Cane Farming Packet | 1 | 0.1 kg | Right click to open a packet of Sugar Cane Seeds that have been stabilised for off-world farming |
| `Meta_Module_Temperature` | Suit Conditioning Module | 1 | 0.1 kg | A handy module that assists your envirosuit in regulating minor temperature fluctuations. |
| `Survival_Backpack` | Survival Backpack | 1 | 0.5 kg | A backpack geared to help you survive in the wilderness |
| `Meta_Module_Extremes` | Survival Module | 1 | 0.1 kg | A handy module that assists your envirosuit in regulating your temperature in extreme environments. |
| `Larkwell_Armor_Alpha_Arms` | Tachyon Arm Armor | 1 | 1 kg | This tactical armor provides an increase to sprint speed and stamina. |
| `Larkwell_Armor_Alpha_Chest` | Tachyon Chest Armor | 1 | 1 kg | This tactical armor provides an increase to sprint speed and stamina. |
| `Larkwell_Armor_Alpha_Feet` | Tachyon Feet Armor | 1 | 1 kg | This tactical armor provides an increase to sprint speed and stamina. |
| `Larkwell_Armor_Alpha_Head` | Tachyon Head Armor | 1 | 1 kg | This tactical armor provides an increase to sprint speed and stamina. |
| `Larkwell_Armor_Alpha_Legs` | Tachyon Legs Armor | 1 | 1 kg | This tactical armor provides an increase to sprint speed and stamina. |
| `LegendaryWeapon_Bow` | Tactical Bow | 1 | 3 kg | A Prototype Upgradeable Bow created via studying of the Rimetusk mutated mammoth. |
| `Meta_Module_TamedDamage` | Tame Damage Module | 1 | 0.1 kg | A Module for greatly increasing tamed creature damage |
| `Meta_GreenTea_Seed` | Tea Farming Packet | 1 | 0.1 kg | Right click to open a packet of Tea Seeds that have been stabilised for off-world farming |
| `Workshop_Shovel` | The Excavator | 1 | 0.5 kg | Can be used to dig dirt mounds on dirt or grass, or shovel snow off your roof. Provides heavy storm resistance to your crops and causes them not to wither after they are fully grown. |
| `LegendaryWeapon_Sandwyrm_Chainsaw` | Timber Extraction Unit | 1 | 12 kg | A Prototype Upgradeable Saw created via studying of the Sandwyrm Queen. Requires Sawblades to operate. |
| `Meta_Tomato_Seed` | Tomato Farming Packet | 1 | 0.1 kg | Right click to open a packet of Tomato Seeds that have been stabilised for off-world farming |
| `Meta_Truffle_Seed` | Truffle Farming Packet | 1 | 0.1 kg | Right click to open a packet of Truffle Seeds that have been stabilised for off-world farming |
| `Meta_Resource_Pack_Aluminium` | UDA Aluminium Ore Resource Supply | 1 | 10 kg | A collection of 100 Aluminium Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Clay` | UDA Clay Resource Supply | 1 | 10 kg | A collection of 100 Clay collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Coal_Set` | UDA Comet Coal Resource Supply | 1 | 10 kg | A collection of 100 Coal collected from Space. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Copper` | UDA Copper Ore Resource Supply | 1 | 10 kg | A collection of 100 Copper Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Ruby` | UDA Crystallized Ruby Resource Supply | 1 | 10 kg | A collection of 50 Crystallized Ruby collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Dirt` | UDA Dirt Resource Supply | 1 | 10 kg | A collection of 50 Dirt collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Gold` | UDA Gold Ore Resource Supply | 1 | 10 kg | A collection of 100 Gold Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Iron` | UDA Iron Ore Resource Supply | 1 | 10 kg | A collection of 100 Iron Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Limestone` | UDA Limestone Resource Supply | 1 | 10 kg | A collection of 100 Limestone collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Lithium` | UDA Lithium Ore Resource Supply | 1 | 10 kg | A collection of 100 Lithium Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Obsidian` | UDA Obsidian Resource Supply | 1 | 10 kg | A collection of 100 Obsidian collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Oxite` | UDA Oxite Resource Supply | 1 | 10 kg | A collection of 100 Oxite collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Platinum` | UDA Platinum Ore Resource Supply | 1 | 10 kg | A collection of 100 Platinum Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Ren` | UDA Ren Resource Supply | 1 | 10 kg | A collection of 100 Ren collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Scoria` | UDA Scoria Resource Supply | 1 | 10 kg | A collection of 100 Scoria collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Silica` | UDA Silica Ore Resource Supply | 1 | 10 kg | A collection of 100 Silica Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Stone` | UDA Stone Resource Supply | 1 | 10 kg | A collection of 250 Stone collected by another prospector for you. |
| `Meta_Resource_Pack_Sulfur` | UDA Sulfur Resource Supply | 1 | 10 kg | A collection of 100 Sulfur collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Synthetic_Enzymes` | UDA Synthetic Enzymes Resource Supply | 1 | 10 kg | A collection of 100 Synthetic Enzymes collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Titanium` | UDA Titanium Ore Resource Supply | 1 | 10 kg | A collection of 100 Titanium Ore collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Resource_Pack_Wood` | UDA Wood Resource Supply | 1 | 10 kg | A collection of 250 Wood collected by another prospector for you. 'CONSUME' to open bundle. |
| `Meta_Super_Ration` | UltraMeal | 1 | 0.25 kg | Protein- and energy- boosted high-density food product. |
| `Uranium_Rod` | Uranium Rod | 20 | 0.5 kg | Refined Radioactive Uranium, will cause radiation poisoning if not stored correctly. Use an Orbital Exchange Interface to send to orbit. |
| `Meta_Module_Water` | Water Consumption Module | 1 | 0.1 kg | A Module for greatly reducing water consumption. |
| `Meta_Watermelon_Seed` | Watermelon Farming Packet | 1 | 0.1 kg | Right click to open a packet of Watermelon Seeds that have been stabilised for off-world farming |
| `Meta_Wheat_Seed` | Wheat Farming Packet | 1 | 0.1 kg | Right click to open a packet of Wheat Seeds that have been stabilised for off-world farming |
| `Meta_Repair_Item` | Workshop Repair Kit | 10 | 0.5 kg | A kit that can repair most workshop items at a Repair Bench. |
| `Meta_Repair_Item_Pack` | Workshop Repair Kit Bundle | 1 | 0.5 kg | Use to collect 5x Workshop Repair Kits that can repair most Workshop Items at a Repair Bench. |
| `Meta_Module_WorldBoss` | World Boss Module | 1 | 0.1 kg | Provides realtime location data on World Bosses |
| `Hunters_Backpack` | Xenon Backpack | 1 | 0.5 kg | A handy backpack to cover all your hunting needs. |
| `Envirosuit_Tier5` | Xigo "Duo" S5 Envirosuit | 1 | 0.1 kg | A lightweight HDPE S5 Envirosuit providing expanded upgrade slots, light armor and respectable storage. |
| `Envirosuit_Tier7` | Xigo "Fermi" S5 Envirosuit | 1 | 0.1 kg | A broad spectrum, armored S5 envirosuit with dual module slots and decent resource capacity. |
| `Envirosuit_Tier4` | Xigo "Gustav" S5 Envirosuit | 1 | 0.1 kg | An upgraded S5-II suit with expanded resource storage. |
| `Envirosuit_Tier6` | Xigo "Hark" S5 Envirosuit | 1 | 0.1 kg | A lightly armored, double-module S5 suit with micro-texturing to reduce reflectivity. |
| `Meta_Pickaxe` | Xigo "Hertz" Pickaxe | 1 | 0.5 kg | A fancy name for a fairly ordinary mining device. |
| `Meta_Axe` | Xigo "Jack" Axe | 1 | 0.5 kg | A mass-produced, but unremarkable hewing tool. |
| `Meta_Knife` | Xigo "Shimmer" Knife | 1 | 0.5 kg | A low grade, serviceable knife from 'the Purveyor of Everything' |
| `Envirosuit` | Xigo Envirosuit | 1 | 0.1 kg | An entry-level S5 life support system from Xigo, Earth's largest employer. |
| `Workshop_Purification_Tablet` | Xigo Puri-tab | 1 | 0.01 kg | Will convert any Water into Treated Water. Removes any flavour effects. To use, Craft the 'Cool Water' recipe on your character with this tablet and a non-pure water source in your inventory. |
| `Workshop_Dressing_Bundle` | Xigo Quick-Fix Bundle | 1 | 8 kg | Provides the best healing Xigo can offer, treating most wounds, poisons', bacterial and parasitic infections instantly. Consume for a pack of 5 Xigo Quick-Fix Kits |
| `Workshop_Dressing_Kit` | Xigo Quick-Fix Kit | 5 | 1.6 kg | Provides the best healing Xigo can offer, treating most wounds, poisons', bacterial and parasitic infections instantly. |
| `Envirosuit_Sand` | Xigo S5 Envirosuit | 1 | 0.1 kg | An entry-level S5 life support system from Xigo, Earth's largest employer. |
| `Envirosuit_Tier2` | Xigo S5-II Envirosuit | 1 | 0.1 kg | A general issue S5 envirosuit with extended life support systems. |
| `Envirosuit_Tier3` | Xigo S5-X Envirosuit | 1 | 0.1 kg | An enhanced and lightly armored S5 envirosuit offering more functionality and life support systems than the S5-II. |
| `Splint_Workshop` | Xigo SplintX | 10 | 1 kg | Heals a broken leg and provides resistance to falling for a period. |
| `Splint_Workshop_Bundle` | Xigo SplintX Bundle | 1 | 1 kg | A pack of Splints which heal broken legs and provides resistance to falling for a period. |
| `Meta_Yeast_Seed` | Yeast Farming Packet | 1 | 0.1 kg | Right click to open a packet of Yeast Seeds that have been stabilised for off-world farming |
| `Ammo_Sniper_Round_Illumination` | [DNT] 12.7mm CHAC Illumination Round | 50 | 0.02 kg | — |

## Other Inventory Items

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `Unknown_Ore` | "Unknown Ore" | 1 | 0 kg | — |
| `Mission_Cub_Cage` | Bear Cub Cage | 1 | 5 kg | Can contain small creatures such as Bear Cubs. |
| `Mission_Cub_Cage_Pickles` | Bear Cub Cage (Pickles) | 1 | 10 kg | A Bear Cub that was re-captured, ready to return home. |
| `Mission_Cub_Cage_Teddy` | Bear Cub Cage (Teddy) | 1 | 10 kg | A Bear Cub that was re-captured, ready to return home. |
| `FieldGuide_Biofuel` | Biofuel | 1 | 0.1 kg | Biofuel is used in a variety of equipment. |
| `Jerrycan` | Biofuel Can | 1 | 3 kg | Canister for biofuel storage, which can be filled at a composter. |
| `DEV_Bug_Tool` | Bug Tool | 1 | 0.01 kg | Left click to get create a new Jira Bug for the current object selected |
| `Mission_Radio` | C0NT4CT Radio | 1 | 1 kg | Contacts a nearby C0NT4CT Device to kick off Operations on the go. Will not work if there is no C0NT4CT device placed on the map. |
| `Scanner_Cave` | Cave Scanner | 1 | 1 kg | A scanner that can locate caves within the surrounding area. Right click to toggle audible beeping. |
| `FlavoredDrinkIcon_Coffee` | Coffee | 1 | 0 kg | — |
| `FlavoredDrinkIcon_CoffeeCream` | Coffee With Cream | 1 | 0 kg | — |
| `FieldGuide_CrudeOil` | Crude Oil | 1 | 0.1 kg | Crude Oil is gathered from Oil Geysers. |
| `Player_Gravestone_DBNO` | Dead Prospector | 1 | 0.1 kg | The body is all that remains. |
| `Scanner_DeepOre` | Deep Mining Ore Scanner | 1 | 1 kg | A scanner that can locate various deep ore deposits within the surrounding area |
| `AnimalCarcass_SpeederBike` | Destroyed Hoverframe | 1 | 10 kg | An expensive pile of scrap metal and components |
| `DropShip` | Drop Ship | 1 | 0 kg | Dropship |
| `Recovery_Beacon_Tracker` | ECHO Device | 1 | 1 kg | Emergency Coordination for High-value Objects. Will detect and scan for emergency beacons in the nearby area. |
| `FieldGuide_Electricity` | Electricity | 1 | 0.1 kg | Electricity is used for advanced machinery. |
| `Seed_Pouch_T2` | Farmers Satchel | 1 | 0.5 kg | A convenient 24 slot satchel for seeds and fertilizer. |
| `Player_Fist` | Fists | 1 | 0.01 kg | Throw hands. |
| `FlavoredDrinkIcon_Smoothie` | Fruit Smoothie | 1 | 0 kg | — |
| `FlavoredDrinkIcon_GreenTea` | Green Tea | 1 | 0 kg | — |
| `Mission_Medical_Device` | HEAL Device | 1 | 1 kg | Health Examination & Analysis Lens. Hold to scan prospectors and see their ailments. |
| `Hitching_Rope` | Hitching Rope | 10 | 0.15 kg | Allows you to lead animals. |
| `FlavoredDrinkIcon_Honey` | Honey Tea | 1 | 0 kg | — |
| `FlavoredDrinkIcon_Cocoa` | Hot Cocoa | 1 | 0 kg | — |
| `FlavoredDrinkIcon_Ice` | Ice Water | 1 | 0 kg | — |
| `Item_Medicine_Bag` | Medical Satchel | 1 | 2 kg | A sturdy satchel which can carry all sorts of medical supplies. Allows instant use of medicine inside the bag. |
| `FieldGuide_Milk` | Milk | 1 | 0.1 kg | Milk is gathered from cattle. |
| `Great_Hunt_Device` | NOREX Boss Tracker Upgrade | 1 | 10 kg | A Communications Device Provided by Norex to Track down Apex Creatures in the World. |
| `Collectable_Note_NoDeploy` | Note | 1 | 0.5 kg | A note written by someone. Right click to read. |
| `FieldGuide_PyriticCrust` | Noxious Crust (Various Ores) | 50 | 0.25 kg | A heavily scarred stone with traces of metal and minerals. Use the Organic Residue Cleanser to gain various ores based on source. Toxic to humans, this will damage you when carried. |
| `FieldGuide_Oxygen` | Oxygen | 1 | 0.1 kg | Oxygen is required for survival. |
| `Powerbank` | Powerbank | 1 | 3 kg | For Portable Electrical Storage and charging of handheld devices. Can be used to charge items in your inventory with a right click. |
| `ProspectorID` | Prospector Identification | 1 | 0.3 kg | The Standard ID of a Prospector Issued by the UDA |
| `FlavoredDrinkIcon_PurificationPill` | Purified Water | 1 | 0 kg | — |
| `FlavoredDrinkIcon_XigoPuri` | Purified Water | 1 | 0 kg | — |
| `DEV_Pyromancy_Flame` | Pyromancy Flame | 1 | 0.01 kg | Flame medium used by Great Swamp pyromancers. Pyromancers arouse this flame to produce various fire arts. Equip pyromancer flame to produce pyromancy |
| `FieldGuide_RefinedOil` | Refined Oil | 1 | 0.1 kg | Refined Oil can be converted from Biofuel or Crude Oil. |
| `Kit_Road` | Road Kit | 100 | 0.01 kg | Used to place roads. |
| `Rocket_Part_Bot_Mk1` | Rocket Part Bottom | 1 | 1 kg | — |
| `Rocket_Part_Mid_Mk1` | Rocket Part Mid | 1 | 1 kg | — |
| `Rocket_Part_Mid_RespawnPod` | Rocket Part Mid | 1 | 1 kg | — |
| `Rocket_Part_Top_Mk1` | Rocket Part Top | 1 | 1 kg | — |
| `Seed_Pouch` | Seed Pouch | 1 | 0.5 kg | A convenient 12 slot pouch for your seeds. |
| `Player_Gravestone_MIA` | Sleeping Prospector | 1 | 0.1 kg | Merely sleeping. |
| `Pouch_Generic_Blue` | Small Blue Pouch | 1 | 0.5 kg | A convenient 6 slot pouch for general use. |
| `Pouch_Generic_Green` | Small Green Pouch | 1 | 0.5 kg | A convenient 6 slot pouch for general use. |
| `Pouch_Generic` | Small Pouch | 1 | 0.5 kg | A convenient 6 slot pouch for general use. |
| `Pouch_Generic_Red` | Small Red Pouch | 1 | 0.5 kg | A convenient 6 slot pouch for general use. |
| `Plant_Extract` | Tainted Plant DNA | 200 | 0.01 kg | Plant DNA that has been tainted by the terraformed atmosphere of Icarus. |
| `Radiation_Tracker` | Uranium Locator | 1 | 1 kg | A device which can track down active uranium nodes for collection. |
| `FieldGuide_Water` | Water | 1 | 0.1 kg | Water is used for basic survival and advanced machinery. |
| `FlavoredDrinkIcon_Water` | Water | 1 | 0 kg | — |
| `Any_Water_Container` | Water Container | 1 | 0 kg | Water containers come in a variety of shapes and sizes. |
| `FlavoredDrinkIcon_Gorse` | Wild Tea | 1 | 0 kg | — |

## Internal / Non-Inventory Entities

> These rows have no `Itemable` trait (internal projectiles, test/dev entries, dropships, or structural placeholders without standard inventory UI).

| Row ID | Display Name | Max Stack | Weight | Description |
| --- | --- | ---: | ---: | --- |
| `CaveWorm_Spit` | — | — | — | — |
| `Caveworm_Spit_Large` | — | — | — | — |
| `Dropship_Grenade_Flare` | — | — | — | — |
| `Flamethrower_Fireball` | — | — | — | — |
| `GasFlyer_Projectile` | — | — | — | — |
| `GreatApe_Log_Projectile` | — | — | — | — |
| `GreatApe_Rock_Projectile` | — | — | — | — |
| `GreatApe_Rock_Projectile_Fast` | — | — | — | — |
| `HammerheadSlug_Spit` | — | — | — | — |
| `IceMammoth_Fractured_Ice` | — | — | — | — |
| `IceMammoth_Ice_Projectile` | — | — | — | — |
| `Landshark_Spit` | — | — | — | — |
| `Landshark_Spit_Large` | — | — | — | — |
| `Laser_Pistol_Ammo` | — | — | — | — |
| `LavaHunter_Spit` | — | — | — | — |
| `Needler_Spike` | — | — | — | — |
| `PlantMinion_Ranged_Needles` | — | — | — | — |
| `PlantMinion_Spore_Spores` | — | — | — | — |
| `Rockdog_Spit` | — | — | — | — |
| `RockGolem_Ceiling_Rock` | — | — | — | — |
| `RockGolem_Gauntlet_Projectile` | — | — | — | — |
| `SandWorm_Spit` | — | — | — | — |
| `SandWorm_Spit_Large` | — | — | — | — |
| `SandWorm_Spit_Multi` | — | — | — | — |
| `Skin_Head_Female_01` | — | — | — | — |
| `Skin_Head_Female_02` | — | — | — | — |
| `Skin_Head_Female_03` | — | — | — | — |
| `Skin_Head_Female_04` | — | — | — | — |
| `Skin_Head_Female_05` | — | — | — | — |
| `Skin_Head_Female_06` | — | — | — | — |
| `Skin_Head_Male_01` | — | — | — | — |
| `Skin_Head_Male_02` | — | — | — | — |
| `Skin_Head_Male_03` | — | — | — | — |
| `Skin_Head_Male_04` | — | — | — | — |
| `Skin_Head_Male_05` | — | — | — | — |
| `Skin_Head_Male_06` | — | — | — | — |
| `SlugLauncher_Ammo` | — | — | — | — |
| `Slug_Spit` | — | — | — | — |
| `Spacesuit_Cap_Female` | — | — | — | — |
| `Spacesuit_Cap_Female_01` | — | — | — | — |
| `Spacesuit_Cap_Female_02` | — | — | — | — |
| `Spacesuit_Cap_Female_03` | — | — | — | — |
| `Spacesuit_Cap_Male` | — | — | — | — |
| `Spacesuit_Cap_Male_01` | — | — | — | — |
| `Spacesuit_Cap_Male_02` | — | — | — | — |
| `Spacesuit_Cap_Male_03` | — | — | — | — |
| `Spacesuit_Female` | — | — | — | — |
| `Spacesuit_Male` | — | — | — | — |
| `Spider_Web` | — | — | — | — |
| `SulfurWorm_Spit` | — | — | — | — |
| `TeenageCaveWorm_Spit` | — | — | — | — |
| `Wyrm_Queen_Spit` | — | — | — | — |
| `Wyrm_Queen_Spit_FlyBy` | — | — | — | — |
| `Yeti_Rock_Projectile` | — | — | — | — |

