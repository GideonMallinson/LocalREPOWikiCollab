using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Valuable")]
    public class Valuable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string image { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public string effect { get; set; } = string.Empty;
        public string size { get; set; } = string.Empty;
        public string durability_type { get; set; } = string.Empty;
        
        public int value_id { get; set; }
        [ForeignKey("value_id")]
        public ValuableValue value { get; set; }
        
        public float mass { get; set; }
        public int strength_breakpoint { get; set; }
        public string impact_damage { get; set; } = string.Empty;

        public int location_id { get; set; }
        [ForeignKey("location_id")]
        public Location location { get; set; }

        // blank trap description means not a trap
        public string trap_description { get; set; } = string.Empty;

    }
}
