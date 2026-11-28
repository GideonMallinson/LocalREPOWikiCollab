using System.Collections.Generic;

namespace LocalREPOWikiDatabase.Views
{
    public class ShopItemFullView
    {
        public int id;
        public string image;
        public string name;
        public string type;
        public string description;
        public string effect;
        public int min_cost;
        public int max_cost;
        public int max_in_shop;

        public int durability;
        public ItemMonsterDamageView monster_damages;
        public int player_damage;
        public int monster_damage;
        public int range;
    }
}
