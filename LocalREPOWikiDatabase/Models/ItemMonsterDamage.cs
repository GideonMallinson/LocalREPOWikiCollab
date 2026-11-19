using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("ItemMonsterDamage")]
    internal class ItemMonsterDamage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public int explosive_id { get; set; }
        [ForeignKey("explosive_id")]
        public Explosive explosive { get; set; }

        public int min_damage { get; set; }
        public int max_damage { get; set; }

    }
}
