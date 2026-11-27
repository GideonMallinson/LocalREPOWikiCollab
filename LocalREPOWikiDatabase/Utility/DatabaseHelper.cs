using LocalREPOWikiDatabase.Models;
using LocalREPOWikiDatabase.Data;
using LocalREPOWikiDatabase.Views;
using System.Collections.Generic;
using System.Linq;

namespace LocalREPOWikiDatabase.Utility
{
    public static class DatabaseHelper
    {

        private static AppDbContext db;

        public static void Initialize()
        {
            db = new AppDbContext("wiki.db");
        }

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
                    type = "Tracker",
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
                    description = "While holding it, player's screen slowly gains a light-green vignette and the plate starts making Geiger counter sounds. When broken it releases toxic fumes which linger for about 6 seconds, dealing 5 damage to players and 10 damage to monsters on an interval of about 0.73 seconds.",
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
                    description = "The Gumball Machine will create a hypno-esque effect when held by a semibot's grabber, this will force the holder and all nearby players to look at the Gumball Machine with the before mentioned spiral effect. ",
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
            List<Monster> dbMonsters = db.Monsters.OrderBy(m => m.name).ToList();
            List<MonsterView> monsters = new List<MonsterView>();

            foreach (Monster dbMonster in dbMonsters)
            {
                MonsterView monster = new MonsterView();
                monster.image = dbMonster.image;
                monster.name = dbMonster.name;
                monster.level = (int)dbMonster.level;
                monster.health = (int)dbMonster.health;

                monster.damages = new List<MonsterDamageView>();
                foreach (MonsterDamage damage in dbMonster.damages)
                {
                    monster.damages.Add(new MonsterDamageView
                    {
                        type = damage.type,
                        amount = (int)damage.amount
                    });
                }

                monster.detection_types = new List<string>();
                foreach (MonsterDetectionType detection in dbMonster.detections)
                {
                    monster.detection_types.Add(detection.detection.type);
                }

                monster.strength_breakpoint = (int)dbMonster.strength_breakpoint;
                monster.mass = (double)dbMonster.mass;
                monster.ability = dbMonster.ability;
                monster.crouched_attack = (bool)dbMonster.crouched_attack;
                monster.min_orb_value = (int)dbMonster.orb_value.min_value;
                monster.max_orb_value = (int)dbMonster.orb_value.max_value;
                monster.behavior = dbMonster.behavior;

                monster.tips = new List<string>();
                foreach (MonsterTip tip in dbMonster.tips)
                {
                    monster.tips.Add(tip.tip);
                }

                monsters.Add(monster);
            }

            return monsters;
        }
    }
}
