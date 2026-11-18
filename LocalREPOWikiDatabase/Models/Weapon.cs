using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    public class Weapon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string image { get; set; } = string.Empty;
        public string type { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public int min_cost { get; set; }
        public int max_cost { get; set; }
        public int durability { get; set; }
        public int player_damage { get; set; }
        public int monster_damage { get; set; }
        public int max_in_shop { get; set; }

    }
}
