using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Explosive")]
    [Index("shop_item_id", IsUnique = true)]
    internal class Explosive
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public ItemMonsterDamage monster_damage { get; set; }

        public int? player_damage { get; set; }

        public int? range { get; set; }

    }
}
