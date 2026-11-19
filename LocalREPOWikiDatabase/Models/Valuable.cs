using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Valuable")]
    [Index("name", IsUnique = true)]
    internal class Valuable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string? image { get; set; }
        public string name { get; set; } = string.Empty;
        public string? description { get; set; }
        public string? effect { get; set; }
        public string? size { get; set; }
        public string? durability_type { get; set; }
        
        public int? value_id { get; set; }
        [ForeignKey("value_id")]
        public ValuableValue value { get; set; }
        
        public double? mass { get; set; }
        public int? strength_breakpoint { get; set; }
        public string? impact_damage { get; set; }

        // null location means any
        public int? location_id { get; set; }
        [ForeignKey("location_id")]
        public Location location { get; set; }

        // null trap description means not a trap
        public string? trap_description { get; set; }

    }
}
