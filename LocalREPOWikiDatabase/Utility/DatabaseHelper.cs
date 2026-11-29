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

        public static void InitializeView()
        {
            db.Database.EnsureCreated();
            db.Database.ExecuteSqlRaw("DROP VIEW LocationSummary");
            db.Database.ExecuteSqlRaw(@"
                CREATE VIEW IF NOT EXISTS LocationSummary AS
                SELECT l.name as location, COUNT(v.id) as valuable_count FROM Location as l
                LEFT JOIN Valuable as v ON l.id == v.location_id
                GROUP BY l.id;");
        }

        // LOCATIONS

        public static List<LocationSummaryView> GetLocationSummaries()
        {
            List<LocationSummary> dbSummaries = db.LocationSummary.ToList();

            List<LocationSummaryView> summaries = new List<LocationSummaryView>();

            foreach (LocationSummary dbSummary in dbSummaries)
                summaries.Add(new LocationSummaryView
                {
                    location = dbSummary.location,
                    valuable_count = dbSummary.valuable_count
                });

            return summaries;
        }

        public static List<LocationView> GetLocations()
        {
            List<Location> dbLocations = db.Locations.OrderBy(l => l.name).ToList();

            List<LocationView> locations = new List<LocationView>();

            foreach (Location dbLocation in dbLocations)
            {
                LocationView location = new LocationView();

                location.id = dbLocation.id;
                location.image = dbLocation.image ?? "";
                location.name = dbLocation.name;
                location.encountering_type = dbLocation.encountering_type;

                locations.Add(location);
            }

            return locations;
        }

        public static LocationView GetLocation(int id)
        {

            Location dbLocation = db.Locations.Where(l => l.id == id)
                .FirstOrDefault();

            if (dbLocation == null) return null;

            LocationView location = new LocationView
            {
                id = dbLocation.id,
                name = dbLocation.name,
                encountering_type = dbLocation.encountering_type,
                image = dbLocation.image ?? ""
            };

            return location;
        }

        public static int CreateLocation(LocationView location)
        {
            Location dbLocation = db.Locations.Add(new Location
            {
                name = location.name,
                encountering_type = location.encountering_type,
                image = location.image ?? ""
            }).Entity;

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbLocation.id;
        }

        public static int UpdateLocation(LocationView location)
        {
            Location dbLocation = db.Locations.Where(l => l.id == location.id)
                .FirstOrDefault();

            if (dbLocation == null) return -1;

            dbLocation.name = location.name;
            dbLocation.encountering_type = location.encountering_type;
            dbLocation.image = location.image;

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbLocation.id;
        }

        public static int DeleteLocation(int id)
        {
            Location dbLocation = db.Locations.Where(l => l.id == id).FirstOrDefault();

            if (dbLocation == null) return -1;

            db.Remove(dbLocation);

            int success = db.SaveChanges();

            if (success <= 0)
                return -2;
            else
                return id;
        }

        // SHOP ITEMS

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

                shopItem.id = dbShopItem.id;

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

        public static ShopItemView GetShopItem(int id)
        {
            ShopItem dbShopItem = db.ShopItems.Where(i => i.id == id).FirstOrDefault();

            if (dbShopItem == null) return null;

            Dictionary<int, Drone> dbDrones = db.Drones.ToDictionary(d => d.shop_item_id);
            Dictionary<int, Weapon> dbWeapons = db.Weapons.Include(w => w.monster_damage).ToDictionary(d => d.shop_item_id);
            Dictionary<int, Explosive> dbExplosives = db.Explosives.Include(e => e.monster_damage).ToDictionary(d => d.shop_item_id);

            ShopItemView shopItem;
            
            if (dbDrones.TryGetValue(dbShopItem.id, out Drone dbDrone))
            {
                DroneView trueItem = new DroneView();
            
                trueItem.durability = dbDrone.durability ?? -1;
            
                shopItem = trueItem;
            }
            else if (dbWeapons.TryGetValue(dbShopItem.id, out Weapon dbWeapon))
            {
                WeaponView trueItem = new WeaponView();
            
                trueItem.durability = dbWeapon.durability ?? -1;
                trueItem.player_damage = dbWeapon.player_damage ?? -1;
                trueItem.monster_damage = dbWeapon.monster_damage?.max_damage ?? -1;
            
                shopItem = trueItem;
            }
            else if (dbExplosives.TryGetValue(dbShopItem.id, out Explosive dbExplosive))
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
            }
            else
            {
                shopItem = new ShopItemView();
            }

            shopItem.id = dbShopItem.id;
            shopItem.name = dbShopItem.name;
            shopItem.image = dbShopItem.image ?? "";
            shopItem.type = dbShopItem.type;
            shopItem.description = dbShopItem.description ?? "";
            shopItem.effect = dbShopItem.effect ?? "";
            shopItem.min_cost = dbShopItem.min_cost ?? -1;
            shopItem.max_cost = dbShopItem.max_cost ?? -1;
            shopItem.max_in_shop = dbShopItem.max_in_shop ?? -1;

            return shopItem;
        }

        public static int CreateShopItem(ShopItemFullView shopItem)
        {
            ShopItem dbShopItem = db.ShopItems.Add(new ShopItem
            {
                image = shopItem.image,
                name = shopItem.name,
                type = shopItem.type,
                description = shopItem.description,
                effect = shopItem.effect,
                min_cost = shopItem.min_cost,
                max_cost = shopItem.max_cost,
                max_in_shop = shopItem.max_in_shop
            }).Entity;

            if (shopItem.type == "Drone")
            {
                Drone dbDrone = db.Drones.Add(new Drone
                {
                    durability = shopItem.durability,
                    shop_item = dbShopItem
                }).Entity;
            }
            else if (shopItem.type == "Ranged Weapon" || shopItem.type == "Melee Weapon")
            {
                Weapon dbWeapon = db.Weapons.Add(new Weapon
                {
                    durability = shopItem.durability,
                    player_damage = shopItem.player_damage,
                    monster_damage = new ItemMonsterDamage
                    {
                        max_damage = shopItem.monster_damage
                    },
                    shop_item = dbShopItem
                }).Entity;
            }
            else if (shopItem.type == "Explosive")
            {
                Explosive dbExplosive = db.Explosives.Add(new Explosive
                {
                    player_damage = shopItem.player_damage,
                    range = shopItem.range,
                    monster_damage = new ItemMonsterDamage
                    {
                        max_damage = shopItem.monster_damages.max_damage,
                        min_damage = shopItem.monster_damages.min_damage
                    },
                    shop_item = dbShopItem
                }).Entity;
            }

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbShopItem.id;
        }

        public static int UpdateShopItem(ShopItemFullView shopItem)
        {
            ShopItem dbShopItem = db.ShopItems.Update(db.ShopItems.Where(i => i.id == shopItem.id).FirstOrDefault()).Entity;

            if (dbShopItem == null) return -1;

            Drone? dbDrone = null;
            Weapon? dbWeapon = null;
            Explosive? dbExplosive = null;

            if (shopItem.type == "Drone")
                dbDrone = db.Drones.Update(db.Drones.Where(i => i.shop_item_id == shopItem.id).FirstOrDefault()).Entity;
            else if (shopItem.type == "Ranged Weapon" || shopItem.type == "Melee Weapon")
                dbWeapon = db.Weapons.Update(db.Weapons.Where(i => i.shop_item_id == shopItem.id).Include(i => i.monster_damage).FirstOrDefault()).Entity;
            else if (shopItem.type == "Explosive")
                dbExplosive = db.Explosives.Update(db.Explosives.Where(i => i.shop_item_id == shopItem.id).FirstOrDefault()).Entity;

            dbShopItem.image = shopItem.image;
            dbShopItem.name = shopItem.name;
            dbShopItem.type = shopItem.type;
            dbShopItem.description = shopItem.description;
            dbShopItem.effect = shopItem.effect;
            dbShopItem.min_cost = shopItem.min_cost;
            dbShopItem.max_cost = shopItem.max_cost;
            dbShopItem.max_in_shop = shopItem.max_in_shop;

            if (dbDrone != null)
            {
                dbDrone.durability = shopItem.durability;
            }
            else if (dbWeapon != null)
            {
                dbWeapon.durability = shopItem.durability;
                dbWeapon.player_damage = shopItem.player_damage;
                dbWeapon.monster_damage.max_damage = shopItem.monster_damage;
            }
            else if (dbExplosive != null)
            {
                dbExplosive.player_damage = shopItem.player_damage;
                dbExplosive.range = shopItem.range;
                dbExplosive.monster_damage.max_damage = shopItem.monster_damages.max_damage;
                dbExplosive.monster_damage.min_damage = shopItem.monster_damages.min_damage;
            }

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbShopItem.id;
        }

        public static int DeleteShopItem(int id)
        {
            db.Remove(db.ShopItems.Where(l => l.id == id).FirstOrDefault());

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return id;
        }

        // VALUABLES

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

                valuable.id = dbValuable.id;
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

        public static ValuableView GetValuable(int id)
        {
            Valuable dbValuable = db.Valuables
                .Where(v => v.id == id)
                .Include(v => v.value)
                .Include(v => v.location)
                .FirstOrDefault();

            if (dbValuable == null) return null;

            ValuableView valuable = new ValuableView();

            valuable.id = dbValuable.id;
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

            return valuable;
        }

        public static int CreateValuable(ValuableView valuable)
        {
            Valuable dbValuable = db.Add(new Valuable
            {
                image = valuable.image,
                name = valuable.name,
                description = valuable.description,
                effect = valuable.effect,
                size = valuable.size,
                durability_type = valuable.durability_type,
                mass = valuable.mass,
                impact_damage = valuable.impact_damage,
                trap_description = valuable.trap_description,
                strength_breakpoint = valuable.strength_breakpoint,
            }).Entity;

            ValuableValue value = db.ValuableValues.Where(v => v.type == valuable.value_type).FirstOrDefault();
            if (value == null)
                value = db.ValuableValues.Add(new ValuableValue
                {
                    max_value = valuable.max_value,
                    min_value = valuable.min_value,
                    type = valuable.value_type
                }).Entity;

            dbValuable.value = value;

            dbValuable.location = db.Locations.Where(l => l.name == valuable.location).FirstOrDefault();

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbValuable.id;
        }

        public static int UpdateValuable(ValuableView valuable)
        {
            Valuable dbValuable = db.Update(db.Valuables.Where(v => v.id == valuable.id).FirstOrDefault()).Entity;

            if (dbValuable == null) return -1;

            dbValuable.image = valuable.image;
            dbValuable.name = valuable.name;
            dbValuable.description = valuable.description;
            dbValuable.effect = valuable.effect;
            dbValuable.size = valuable.size;
            dbValuable.durability_type = valuable.durability_type;
            dbValuable.mass = valuable.mass;
            dbValuable.impact_damage = valuable.impact_damage;
            dbValuable.strength_breakpoint = valuable.strength_breakpoint;
            dbValuable.trap_description = valuable.trap_description;


            ValuableValue value = db.ValuableValues.Where(v => v.type == valuable.value_type).FirstOrDefault();
            if (value == null)
                value = db.ValuableValues.Add(new ValuableValue
                {
                    max_value = valuable.max_value,
                    min_value = valuable.min_value,
                    type = valuable.value_type
                }).Entity;

            dbValuable.value = value;

            dbValuable.location = db.Locations.Where(l => l.name == valuable.location).FirstOrDefault();

            int success = db.SaveChanges();

            if (success <= 0)
                return -2;
            else
                return dbValuable.id;
        }

        public static int DeleteValuable(int id)
        {
            Valuable dbValuable = db.Valuables.Where(v => v.id == id).FirstOrDefault();

            if (dbValuable == null) return -1;

            db.Remove(dbValuable);

            int success = db.SaveChanges();

            if (success <= 0)
                return -2;
            else
                return id;
        }

        // MONSTERS

        public static int DeleteMonster(int id)
        {
            Monster dbMonster = db.Monsters.Where(m => m.id == id).FirstOrDefault();

            if (dbMonster == null) return -1;

            db.Remove(dbMonster);

            int success = db.SaveChanges();

            if (success <= 0)
                return -2;
            else
                return id;
        }

        public static int CreateMonster(MonsterView monster)
        {
            Monster dbMonster = db.Add(new Monster
            {
                image = monster.image,
                name = monster.name,
                level = monster.level,
                health = monster.health,
                strength_breakpoint = monster.strength_breakpoint,
                mass = monster.mass,
                ability = monster.ability,
                crouched_attack = monster.crouched_attack,
                behavior = monster.behavior
            }).Entity;

            foreach (string tip in monster.tips)
                dbMonster.tips.Add(new MonsterTip { tip = tip });

            dbMonster.orb_value = db.OrbValues.Where(o => o.min_value == monster.min_orb_value).FirstOrDefault();

            foreach (MonsterDamageView damage in monster.damages)
                dbMonster.damages.Add(new MonsterDamage
                {
                    amount = damage.amount,
                    type = damage.type
                });

            foreach (string detection in monster.detection_types)
            {
                DetectionType dbDetection = db.DetectionTypes.Where(d => d.type == detection).FirstOrDefault();

                if (dbDetection == null)
                    dbDetection = db.DetectionTypes.Add(new DetectionType
                    {
                        type = detection,
                    }).Entity;

                dbMonster.detections.Add(new MonsterDetectionType
                {
                    detection = dbDetection
                });
            }

            int success = db.SaveChanges();

            if (success <= 0)
                return -1;
            else
                return dbMonster.id;
        }

        public static int UpdateMonster(MonsterView monster)
        {
            Monster dbMonster = db.Update(db.Monsters.Where(m => m.id == monster.id).FirstOrDefault()).Entity;

            if (dbMonster == null) return -1;

            dbMonster.health = monster.health;
            dbMonster.behavior = monster.behavior;
            dbMonster.image = monster.image;
            dbMonster.ability = monster.ability;
            dbMonster.crouched_attack = monster.crouched_attack;
            dbMonster.level = monster.level;
            dbMonster.mass = monster.mass;
            dbMonster.name = monster.name;
            dbMonster.strength_breakpoint = monster.strength_breakpoint;

            dbMonster.tips.Clear();
            foreach (string tip in monster.tips)
                dbMonster.tips.Add(new MonsterTip { tip = tip });

            dbMonster.orb_value = db.OrbValues.Where(o => o.min_value == monster.min_orb_value).FirstOrDefault();

            dbMonster.damages.Clear();
            foreach (MonsterDamageView damage in monster.damages)
                dbMonster.damages.Add(new MonsterDamage
                {
                    amount = damage.amount,
                    type = damage.type
                });

            dbMonster.detections.Clear();
            foreach (string detection in monster.detection_types)
            {
                DetectionType dbDetection = db.DetectionTypes.Where(d => d.type == detection).FirstOrDefault();

                if (dbDetection == null)
                    dbDetection = db.DetectionTypes.Add(new DetectionType
                    {
                        type = detection,
                    }).Entity;

                dbMonster.detections.Add(new MonsterDetectionType
                {
                    detection = dbDetection
                });
            }

            int success = db.SaveChanges();

            if (success <= 0)
                return -2;
            else
                return dbMonster.id;
        }

        public static MonsterView GetMonster(int id)
        {

            Monster dbMonster = db.Monsters
                .Where(m => m.id == id)
                .Include(m => m.damages)
                .Include(m => m.detections)
                    .ThenInclude(d => d.detection)
                .Include(m => m.orb_value)
                .Include(m => m.tips)
                .FirstOrDefault();

            if (dbMonster == null) return null;

            MonsterView monster = new MonsterView();
            monster.id = dbMonster.id;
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

            return monster;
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
                monster.id = dbMonster.id;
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
