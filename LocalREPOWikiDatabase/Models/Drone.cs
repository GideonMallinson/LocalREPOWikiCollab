using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Drone")]
    [Index("shop_item_id", IsUnique = true)]
    internal class Drone
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public int shop_item_id { get; set; }
        [ForeignKey("shop_item_id")]
        public ShopItem shop_item { get; set; }

        public int? durability { get; set; }
        
    }
}
