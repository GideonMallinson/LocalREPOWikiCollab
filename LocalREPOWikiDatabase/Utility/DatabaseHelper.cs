using LocalREPOWikiDatabase.Models;
using LocalREPOWikiDatabase.Data;
using LocalREPOWikiDatabase.Views;

namespace LocalREPOWikiDatabase.Utility
{
    public static class DatabaseHelper
    {

        public static List<LocationView> GetLocations()
        {
            return new List<LocationView>
            {
                new LocationView {
                    image = "headman_manor.png",
                    name = "Headman Manor",
                    encountering_type = "Normal Location"
                },
                new LocationView {
                    image = "museum_of_human_art.png",
                    name = "Museum of Human Art",
                    encountering_type = "Normal Location"
                },
                new LocationView {
                    image = "disposal_arena.png",
                    name = "Disposal Arena",
                    encountering_type = "After Everyone Dies"
                }
            };
        }

        public static List<ShopItemView> GetShopItems(List<string> types)
        {
            return GetShopItems().Where(i => types.Contains(i.type)).ToList();
        }

        public static List<ShopItemView> GetShopItems(string type)
        {
            return GetShopItems().Where(i => i.type == type).ToList();
        }

        public static List<DroneView> GetDrones()
        {
            return GetShopItems("Drone").Cast<DroneView>().ToList();
        }

        public static List<ExplosiveView> GetExplosives()
        {
            return GetShopItems("Explosive").Cast<ExplosiveView>().ToList();
        }

        public static List<WeaponView> GetWeapons()
        {
            return GetShopItems(new List<string> { "Ranged Weapon", "Melee Weapon" }).Cast<WeaponView>().ToList();
        }

        public static List<ShopItemView> GetShopItems()
        {
            return new List<ShopItemView> {
                new ShopItemView {
                    image = "strength_upgrade.png",
                    name = "Strength Upgrade",
                    type = "Upgrade",
                    description = "The Strength Upgrade increases the strength of the Semibot's grabber by 20%. This makes the task of carrying, moving, and throwing Valuables much easier and can allow them to pick up Monsters with certain strength amounts.",
                    effect = "Increases the strength of a grabber by [20%].",
                    min_cost = 5000,
                    max_cost = 8000,
                    max_in_shop = 2
                },
                new ShopItemView {
                    image = "stamina_upgrade.png",
                    name = "Stamina Upgrade",
                    type = "Upgrade",
                    description = "The Stamina Upgrade will increase the Semibot's stamina by 10 points. This will allow them to run for longer periods of time without exhausting their stamina.",
                    effect = "Increases the strength of a grabber by [20%].",
                    min_cost = 2000,
                    max_cost = 2000,
                    max_in_shop = 4
                },
                new ShopItemView {
                    image = "small_health_pack.png",
                    name = "Small Health Pack",
                    type = "Health Pack",
                    description = "The Health Packs are useful items which can be used to recover health.",
                    effect = "Adds 25 HP when used.",
                    min_cost = 3000,
                    max_cost = 6000,
                    max_in_shop = 3
                },
                new WeaponView {
                    image = "baseball_bat.png",
                    name = "Baseball Bat",
                    type = "Melee Weapon",
                    description = "The Baseball Bat is mainly used to attack Monsters. Its initial hit deals 20 damage and can stun any monster. It also causes a large amount of knockback which results in 25-50 physics damage per impact. It is advisable to attack in an area with the most surfaces available for an enemy to impact off of to allow for more damage dealt or on a room with a large pit that the enemy could falls into.",
                    effect = "Causes a brief stun and a heavy knockback.",
                    min_cost = 38000,
                    max_cost = 48000,
                    max_in_shop = 1,
                    durability = 8,
                    player_damage = -1, // -1 means unknown
                    monster_damage = 20
                },
                new WeaponView {
                    image = "inflatable_hammer.png",
                    name = "Inflatable Hammer",
                    type = "Melee Weapon",
                    description = "The Inflatable Hammer can be used to fight all Monsters, damage Valuables, and hurt your fellow Semibots with rather lackluster power but a secret ability. It deals 5 damage each hit with no stun or knockback at all, but every hit rolls a 1 in 19 chance to create an explosion at the head of the hammer. This explosion has great knockback and deal 250 damage. This weapon isn't great with such a low chance to actually do anything and it is mostly considered a joke weapon, however, if you have multiple people, it could be useful for someone not being focused on.",
                    effect = "5.26%~ chance to explode",
                    min_cost = 8000,
                    max_cost = 12000,
                    max_in_shop = 1,
                    durability = 34,
                    player_damage = 250,
                    monster_damage = 250
                },
                new WeaponView {
                    image = "gun.png",
                    name = "Gun",
                    type = "Ranged Weapon",
                    description = "The Gun is a ranged weapon which can be purchased from the Service Station. When shot, it will release an instant shot that deals medium damage with a fast cooldown.",
                    effect = "Damage",
                    min_cost = 18000,
                    max_cost = 20000,
                    max_in_shop = 1,
                    durability = 15,
                    player_damage = 100,
                    monster_damage = 80
                },
                new WeaponView {
                    image = "photon_blaster.png",
                    name = "Photon Blaster",
                    type = "Ranged Weapon",
                    description = "The Photon Blaster is a purchasable item from the Service Station. It is a ranged high tech gun that can fire a beam which deals damage in ticks, totalling 6 ticks and 270 damage.",
                    effect = "Beam",
                    min_cost = 39000,
                    max_cost = 48000,
                    max_in_shop = 1,
                    durability = 5,
                    player_damage = 100,
                    monster_damage = 270
                },
                new ExplosiveView {
                    image = "grenade.png",
                    name = "Grenade",
                    type = "Explosive",
                    description = "Upon activating the grenade, it will make a clicking noise for a few seconds before exploding. If an enemy is hit by the blast, it will either kill or stun the enemy. They will always cost $3k, no matter which level you are on. A maximum of 3 grenades can be in the shop at the same time.",
                    effect = "Creates an explosion that damages players and monsters.",
                    min_cost = 3000,
                    max_cost = 3000,
                    max_in_shop = 3,
                    player_damage = 75,
                    monster_damages = new ItemMonsterDamageView { min_damage = 160, max_damage = 160 },
                    range = 10
                },
                new ExplosiveView {
                    image = "rubber_duck.png",
                    name = "Rubber Duck",
                    type = "Explosive",
                    description = "When the Rubber Duck is thrown, it will bounce off of the floor, ceiling, and walls. Each time it comes in contact with something, it will have a 10% chance to explode. The explosion can deal 250 damage to enemies within a 10 unit radius.",
                    effect = "Has a chance to explode and deal damage to enemies.",
                    min_cost = 16000,
                    max_cost = 20000,
                    max_in_shop = 1,
                    player_damage = 0,
                    monster_damages = new ItemMonsterDamageView { min_damage = 50, max_damage = 250 },
                    range = 10
                },
                new DroneView {
                    image = "recharge_drone.png",
                    name = "Recharge Drone",
                    type = "Drone",
                    description = "When attached to a shop item, the Recharge Drone will recharge the shop item at the expense of the drone. Once the drone's battery is fully depleted, it will not be usable until it is recharged at the Truck. the drone itself has enough energy to fully charge one item.",
                    effect = "Can recharge a shop item when attached to one.",
                    min_cost = 15000,
                    max_cost = 18000,
                    max_in_shop = 1,
                    durability = 12
                },
                new ShopItemView {
                    image = "pocket_cart.png",
                    name = "Pocket C.A.R.T.",
                    type = "C.A.R.T.",
                    description = "A Pocket C.A.R.T. is a smaller version of the C.A.R.T, and is used to carry around items in R.E.P.O. It is specifically meant for a single person to use, allowing that player to wander off on their own.",
                    effect = "A smaller version of the C.A.R.T. which can be stored in the player's inventory.",
                    min_cost = 15000,
                    max_cost = 18000,
                    max_in_shop = 1
                },
                new ShopItemView {
                    image = "valuable_tracker.png",
                    name = "Valuable Tracker",
                    type = "Trackers",
                    description = "When it is activated, it will track and point at the closest non-discovered Valuable. There has a small screen on the front of it that will display a number in yellow. This number correlates with how much distance there is between the tracker and a valuable, and is displayed in units (The measurement system R.E.P.O. mainly uses). If there is only 2 yellow lines on the screen, that means there is no valuables around the area. Keep in mind that even if unable to find new valuables, the tracker will still drain its battery life if not turned off and/or placed in one's inventory.",
                    effect = "A detector which tracks valuables and points towards the nearest one while turned on.",
                    min_cost = 5000,
                    max_cost = 8000,
                    max_in_shop = 1
                },
                new ShopItemView {
                    image = "energy_crystal.png",
                    name = "Energy Crystal",
                    type = "Other",
                    description = "Energy Crystals, also known as just Crystals, are objects used for recharging other shop items. Each Energy Crystal recharges 4 Bars in the Truck and can recharge 1 item to full no matter how many or little charges said item has.",
                    effect = "Recharges reusable items (e.g. weapons, utility, etc).",
                    min_cost = 5000,
                    max_cost = 13000,
                    max_in_shop = 5
                }
            };
        }

        public static List<ValuableView> GetValuables(string location)
        {
            List<ValuableView> temp = GetValuables();

            return temp.Where(v => v.location == location).ToList();
        }

        public static List<ValuableView> GetValuables()
        {
            return new List<ValuableView>
            {
                new ValuableView {
                    image = "toy_monkey.png",
                    name = "Toy Monkey",
                    description = "It is a toy monkey carrying a pair of cymbals and wearing a red shirt.",
                    size = "Small",
                    durability_type = "Strong",
                    value_type = "Cheap+",
                    min_value = 900,
                    max_value = 1100,
                    mass = 1.0,
                    strength_breakpoint = 0,
                    impact_damage = "0/5/10/15",
                    location = "Headman Manor",
                    trap_description = "When held has a chance to begin banging cymbals while creating noise with a range of 17.5 units.",
                    effect = ""
                },
                new ValuableView {
                    image = "uranium_plate.png",
                    name = "Uranium Plate",
                    description = """
                    While holding it, player's screen slowly gains a light-green vignette and the plate starts making Geiger counter sounds. When broken it releases toxic fumes which linger for about 6 seconds, dealing 5 damage to players and 10 damage to monsters on an interval of about 0.73 seconds. 
                    """,
                    size = "Small",
                    durability_type = "Weak",
                    value_type = "Medium",
                    min_value = 2000,
                    max_value = 3000,
                    mass = 0.5,
                    strength_breakpoint = 0,
                    impact_damage = "0/2/5/8",
                    location = "Headman Manor",
                    trap_description = "",
                    effect = "Creates toxic clouds when broken."
                },
                new ValuableView {
                    image = "gumball_machine.png",
                    name = "Gumball Machine",
                    description = """
                    The Gumball Machine will create a hypno-esque effect when held by a semibot's grabber, this will force the holder and all nearby players to look at the Gumball Machine with the before mentioned spiral effect. 
                    """,
                    size = "Medium",
                    durability_type = "Default",
                    value_type = "High",
                    min_value = 5500,
                    max_value = 7500,
                    mass = 2.0,
                    strength_breakpoint = 0,
                    impact_damage = "0/10/20/30",
                    location = "Museum of Human Art",
                    trap_description = "",
                    effect = "Forces player to look at it while hypnotizing them."
                }
            };
        }

        public static List<MonsterView> GetMonsters()
        {
            return new List<MonsterView>
            {
                new MonsterView {
                    image = "banger.png",
                    name = "Banger",
                    level = 2,
                    health = 20,
                    damages = new List<MonsterDamageView> {
                        new MonsterDamageView { type = "Explosion (Attack)", amount = 30 },
                        new MonsterDamageView { type = "Explosion (Death)", amount = 15 }
                    },
                    detection_types = new List<string> { "Line of Sight", "Proximity", "Touch" },
                    strength_breakpoint = 0,
                    mass = 1.5,
                    ability = "Ignites its fuse after spotting a player, exploding after some time.",
                    crouched_attack = true,
                    min_orb_value = 0,
                    max_orb_value = 0,
                    behavior = """
                    The Banger’s spawn in groups of three (six if replacing a level 3 Monster on levels 1-3) and they will roam around aimlessly, but usually together.\n
                    If a Banger is alerted by a semibot, its fuse ignites, and it charges at the nearest semibot before blowing up after 14-15 seconds.\n
                    Once the Banger's fuse is ignited, it is irreversible and an explosion is guaranteed.\n
                    If a semibot is caught anywhere in the blast, they will be launched away, but if too close into the blast, they also take 30 damage.\n
                    When a Banger dies while its fuse is ignited, it will do a death explosion, which is smaller and weaker than its normal explosion. If its fuse wasnt ignited, the Banger will die normally with no explosion.\n
                    In the Bangers death explosion, it will launch away semibots caught in the blast, and also deals 15 damage to them if they were too close into the blast.\n
                    If a Bangers explosion accidentally hits another Banger in any way, they will also explode, doing a regular explosion.
                    """,
                    tips = new List<string> {
                        "Players can avoid collateral damage by distancing themselves from your teammates and valuables if a group of Bangers is giving chase.",
                        "Bangers have three fuse sounds: a weak fuse (~10 seconds), a strong fuse (~4 seconds) and a final warning where they yell shortly before exploding.",
                        "If a Banger loses the player while its fuse is ignited, it will stay ignited even when roaming around and being idle, sometimes it may even get close to another monster or Banger and accidentally explode them.",
                        "Slamming an ignited Banger twice and then throwing it is a simple way to get rid of it, or even use it as a small grenade.",
                        "Going up a staircase will significantly slow down a Banger as it has to jump up each individual step. If a player is high enough, they won't be able to follow them in time, and will just explode on the steps."
                    }
                },
                new MonsterView {
                    image = "robe.png",
                    name = "Robe",
                    level = 3,
                    health = 250,
                    damages = new List<MonsterDamageView> {
                        new MonsterDamageView { type = "Normal", amount = 100 },
                        new MonsterDamageView { type = "Crouched", amount = 50 }
                    },
                    detection_types = new List<string> { "Line of Sight", "Proximity", "Touch" },
                    strength_breakpoint = 13,
                    mass = 9.0,
                    ability = "Slowly and silently stalks players.\nIncreases speed if stared at.",
                    crouched_attack = true,
                    min_orb_value = 5500,
                    max_orb_value = 7500,
                    behavior = """
                    The Robe will roam around aimlessly, but once it spots a semibot, it will begin stalking them. When stalking, the Robe moves more slower than usual towards the target semibot, ignoring any others in the way. If the target looks at the Robe, it will speed up drastically, indicated by it hissing, raising its hands, and the semibot's screen darkening around the edges. If they do not have the photosensitivity setting enabled, their screen will also repeatedly flash with static. If they look away, the Robe will return back to its stalking state. If the Robe loses sight of the semibot it is stalking, it will speed up in an attempt to find them again. The Robe returns to its normal speed if they either spot the player again or give up looking for them.\n
                    If the Robe reaches a semibot, it will attack. This is done by clawing at them while screeching shrilly. This attack inflicts 100 damage in a short sweep in front of it which can hit multiple targets at once. Upon noticing a semibot in or entering a hiding spot, the Robe will crouch down and attempt to strike inside said hiding spot. This attack deals 50 damage, is more frequent than the normal attack, and stuns the semibot(s) it hits.\n
                    Occasionally, while roaming, the Robe will cry like a child and raise its hands to its eyeholes. 
                    """,
                    tips = new List<string> {
                        "The Robe moves slower than a player's walking speed while stalking. As long as the targeted player continually moves and does not look at it, the Robe won't be able to catch them.",
                        "If players hear the Robe screaming from afar knowing that there are no other players around the location, or if they're playing alone, then it usually means that the Robe is stuck on something that's blocking its way, which could be a big valuable, or even the C.A.R.T. itself. Players should try to leave the C.A.R.T. in a place where the Robe doesn't go to usually.",
                        "The Robe is mostly silent unless if being looked at, attacking something, or making its cry. If players know a Robe is present, they should be very aware of their surroundings to ensure it does not sneak up on them. This is best done by checking to the sides and back, and then running if seeing the Robe, as there's a good chance it sees them too."
                    }
                },
                new MonsterView {
                    image = "banger.png",
                    name = "Banger",
                    level = 2,
                    health = 20,
                    damages = new List<MonsterDamageView> {
                        new MonsterDamageView { type = "Explosion (Attack)", amount = 30 },
                        new MonsterDamageView { type = "Explosion (Death)", amount = 15 }
                    },
                    detection_types = new List<string> { "Line of Sight", "Proximity", "Touch" },
                    strength_breakpoint = 0,
                    mass = 1.5,
                    ability = "Ignites its fuse after spotting a player, exploding after some time.",
                    crouched_attack = true,
                    min_orb_value = 0,
                    max_orb_value = 0,
                    behavior = """
                    The Banger’s spawn in groups of three (six if replacing a level 3 Monster on levels 1-3) and they will roam around aimlessly, but usually together.\n
                    If a Banger is alerted by a semibot, its fuse ignites, and it charges at the nearest semibot before blowing up after 14-15 seconds.\n
                    Once the Banger's fuse is ignited, it is irreversible and an explosion is guaranteed.\n
                    If a semibot is caught anywhere in the blast, they will be launched away, but if too close into the blast, they also take 30 damage.\n
                    When a Banger dies while its fuse is ignited, it will do a death explosion, which is smaller and weaker than its normal explosion. If its fuse wasnt ignited, the Banger will die normally with no explosion.\n
                    In the Bangers death explosion, it will launch away semibots caught in the blast, and also deals 15 damage to them if they were too close into the blast.\n
                    If a Bangers explosion accidentally hits another Banger in any way, they will also explode, doing a regular explosion.
                    """,
                    tips = new List<string> {
                        "Players can avoid collateral damage by distancing themselves from your teammates and valuables if a group of Bangers is giving chase.",
                        "Bangers have three fuse sounds: a weak fuse (~10 seconds), a strong fuse (~4 seconds) and a final warning where they yell shortly before exploding.",
                        "If a Banger loses the player while its fuse is ignited, it will stay ignited even when roaming around and being idle, sometimes it may even get close to another monster or Banger and accidentally explode them.",
                        "Slamming an ignited Banger twice and then throwing it is a simple way to get rid of it, or even use it as a small grenade.",
                        "Going up a staircase will significantly slow down a Banger as it has to jump up each individual step. If a player is high enough, they won't be able to follow them in time, and will just explode on the steps."
                    }
                },
                new MonsterView {
                    image = "robe.png",
                    name = "Robe",
                    level = 3,
                    health = 250,
                    damages = new List<MonsterDamageView> {
                        new MonsterDamageView { type = "Normal", amount = 100 },
                        new MonsterDamageView { type = "Crouched", amount = 50 }
                    },
                    detection_types = new List<string> { "Line of Sight", "Proximity", "Touch" },
                    strength_breakpoint = 13,
                    mass = 9.0,
                    ability = "Slowly and silently stalks players.\nIncreases speed if stared at.",
                    crouched_attack = true,
                    min_orb_value = 5500,
                    max_orb_value = 7500,
                    behavior = """
                    The Robe will roam around aimlessly, but once it spots a semibot, it will begin stalking them. When stalking, the Robe moves more slower than usual towards the target semibot, ignoring any others in the way. If the target looks at the Robe, it will speed up drastically, indicated by it hissing, raising its hands, and the semibot's screen darkening around the edges. If they do not have the photosensitivity setting enabled, their screen will also repeatedly flash with static. If they look away, the Robe will return back to its stalking state. If the Robe loses sight of the semibot it is stalking, it will speed up in an attempt to find them again. The Robe returns to its normal speed if they either spot the player again or give up looking for them.\n
                    If the Robe reaches a semibot, it will attack. This is done by clawing at them while screeching shrilly. This attack inflicts 100 damage in a short sweep in front of it which can hit multiple targets at once. Upon noticing a semibot in or entering a hiding spot, the Robe will crouch down and attempt to strike inside said hiding spot. This attack deals 50 damage, is more frequent than the normal attack, and stuns the semibot(s) it hits.\n
                    Occasionally, while roaming, the Robe will cry like a child and raise its hands to its eyeholes. 
                    """,
                    tips = new List<string> {
                        "The Robe moves slower than a player's walking speed while stalking. As long as the targeted player continually moves and does not look at it, the Robe won't be able to catch them.",
                        "If players hear the Robe screaming from afar knowing that there are no other players around the location, or if they're playing alone, then it usually means that the Robe is stuck on something that's blocking its way, which could be a big valuable, or even the C.A.R.T. itself. Players should try to leave the C.A.R.T. in a place where the Robe doesn't go to usually.",
                        "The Robe is mostly silent unless if being looked at, attacking something, or making its cry. If players know a Robe is present, they should be very aware of their surroundings to ensure it does not sneak up on them. This is best done by checking to the sides and back, and then running if seeing the Robe, as there's a good chance it sees them too."
                    }
                },
            };
        }
    }
}
