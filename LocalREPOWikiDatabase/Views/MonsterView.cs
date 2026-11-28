using System.Collections.Generic;

namespace LocalREPOWikiDatabase.Views
{
    public class MonsterView
    {
        public int id;
        public string image;
        public string name;
        public int level;
        public int health;
        public List<MonsterDamageView> damages;
        public List<string> detection_types;
        public int strength_breakpoint;
        public double mass;
        public string ability;
        public bool crouched_attack;
        public int min_orb_value;
        public int max_orb_value;
        public string behavior;
        public List<string> tips;
    }
}
