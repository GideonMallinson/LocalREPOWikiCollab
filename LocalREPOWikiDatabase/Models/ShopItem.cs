using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("ShopItem")]
    [Index("name", IsUnique = true)]
    internal class ShopItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string? image { get; set; }
        public string type { get; set; } = string.Empty;
        public string? description { get; set; }
        public string? effect { get; set; }
        public string name { get; set; } = string.Empty;
        public int? min_cost { get; set; }
        public int? max_cost { get; set; }
        public int? max_in_shop { get; set; }

    }
}
