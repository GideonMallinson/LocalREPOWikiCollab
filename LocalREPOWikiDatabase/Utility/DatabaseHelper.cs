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
            List<Location> dbLocations = db.Locations.OrderBy(l => l.name).ToList();

            List<LocationView> locations = new List<LocationView>();

            foreach (Location dbLocation in dbLocations)
            {
                LocationView location = new LocationView();

                location.image = dbLocation.image ?? "";
                location.name = dbLocation.name;
                location.encountering_type = dbLocation.encountering_type ?? "";

                locations.Add(location);
            }

            return locations;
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
            List<Valuable> dbValuables = db.Valuables
                .Include(v => v.value)
                .Include(v => v.location)
                .OrderBy(v => v.name).ToList();

            List<ValuableView> valuables = new List<ValuableView>();

            foreach (Valuable dbValuable in dbValuables)
            {
                ValuableView valuable = new ValuableView();

                valuable.image = dbValuable.image ?? "";
                valuable.name = dbValuable.name;
                valuable.description = dbValuable.description ?? "";
                valuable.effect = dbValuable.effect ?? "";
                valuable.size = dbValuable.size ?? "";
                valuable.durability_type = dbValuable.durability_type ?? "";
                valuable.value_type = dbValuable.value?.type ?? "";
                valuable.min_value = dbValuable.value?.min_value ?? -1;
                valuable.max_value = dbValuable.value?.max_value ?? -1;
                valuable.mass = dbValuable.mass ?? -1;
                valuable.strength_breakpoint = dbValuable.strength_breakpoint ?? -1;
                valuable.impact_damage = dbValuable.impact_damage ?? "";
                valuable.location = dbValuable.location?.name ?? "Any";
                valuable.trap_description = dbValuable.trap_description ?? "";

                valuables.Add(valuable);
            }

            return valuables;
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
