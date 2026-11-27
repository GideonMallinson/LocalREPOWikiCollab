using LocalREPOWikiDatabase.Models;
using LocalREPOWikiDatabase.Data;
using LocalREPOWikiDatabase.Views;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace LocalREPOWikiDatabase.Utility
{
    public static class DatabaseHelper
    {

        private static AppDbContext db;

        public static void Initialize()
        {
            string dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            db = new AppDbContext(Path.Combine(dir, "wiki.db"));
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
            List<ShopItemView> shopItems = new List<ShopItemView>();

            Dictionary<int, Drone> dbDrones = db.Drones.ToDictionary(d => d.shop_item_id);
            Dictionary<int, Weapon> dbWeapons = db.Weapons.Include(w => w.monster_damage).ToDictionary(d => d.shop_item_id);
            Dictionary<int, Explosive> dbExplosives = db.Explosives.Include(e => e.monster_damage).ToDictionary(d => d.shop_item_id);

            foreach (ShopItem dbShopItem in db.ShopItems.OrderBy(i => i.name).ToList())
            {

                ShopItemView shopItem;

                if (dbDrones.TryGetValue(dbShopItem.id, out Drone dbDrone))
                {
                    DroneView trueItem = new DroneView();

                    trueItem.durability = dbDrone.durability ?? -1;

                    shopItem = trueItem;
                } else if (dbWeapons.TryGetValue(dbShopItem.id, out Weapon dbWeapon))
                {
                    WeaponView trueItem = new WeaponView();

                    trueItem.durability = dbWeapon.durability ?? -1;
                    trueItem.player_damage = dbWeapon.player_damage ?? -1;
                    trueItem.monster_damage = dbWeapon.monster_damage?.max_damage ?? -1;

                    shopItem = trueItem;
                } else if (dbExplosives.TryGetValue(dbShopItem.id, out Explosive dbExplosive))
                {
                    ExplosiveView trueItem = new ExplosiveView();
                    trueItem.player_damage = dbExplosive.player_damage ?? -1;
                    trueItem.monster_damages = new ItemMonsterDamageView
                    {
                        min_damage = dbExplosive.monster_damage?.min_damage ?? -1,
                        max_damage = dbExplosive.monster_damage?.max_damage ?? -1
                    };
                    trueItem.range = dbExplosive.range ?? -1;

                    shopItem = trueItem;
                } else
                {
                    shopItem = new ShopItemView();
                }

                shopItem.name = dbShopItem.name;
                shopItem.image = dbShopItem.image ?? "";
                shopItem.type = dbShopItem.type;
                shopItem.description = dbShopItem.description ?? "";
                shopItem.effect = dbShopItem.effect ?? "";
                shopItem.min_cost = dbShopItem.min_cost ?? -1;
                shopItem.max_cost = dbShopItem.max_cost ?? -1;
                shopItem.max_in_shop = dbShopItem.max_in_shop ?? -1;

                shopItems.Add(shopItem);
            }

            return shopItems;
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
            List<Monster> dbMonsters = db.Monsters
                .Include(m => m.damages)
                .Include(m => m.detections)
                    .ThenInclude(d => d.detection)
                .Include(m => m.orb_value)
                .Include(m => m.tips)
                .OrderBy(m => m.name).ToList();

            List<MonsterView> monsters = new List<MonsterView>();

            foreach (Monster dbMonster in dbMonsters)
            {
                MonsterView monster = new MonsterView();
                monster.image = dbMonster.image ?? "";
                monster.name = dbMonster.name;
                monster.level = dbMonster.level ?? -1;
                monster.health = dbMonster.health ?? -1;

                monster.damages = new List<MonsterDamageView>();
                foreach (MonsterDamage damage in dbMonster.damages)
                {
                    monster.damages.Add(new MonsterDamageView
                    {
                        type = damage.type,
                        amount = damage.amount ?? -1
                    });
                }

                monster.detection_types = new List<string>();
                foreach (MonsterDetectionType detection in dbMonster.detections)
                {
                    monster.detection_types.Add(detection.detection.type);
                }

                monster.strength_breakpoint = dbMonster.strength_breakpoint ?? -1;
                monster.mass = dbMonster.mass ?? -1;
                monster.ability = dbMonster.ability ?? "";
                monster.crouched_attack = dbMonster.crouched_attack ?? false;
                monster.min_orb_value = dbMonster.orb_value?.min_value ?? -1;
                monster.max_orb_value = dbMonster.orb_value?.max_value ?? -1;
                monster.behavior = dbMonster.behavior ?? "";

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
