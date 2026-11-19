using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("MonsterDamage")]
    internal class MonsterDamage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int monster_id { get; set; }
        [ForeignKey("monster_id")]
        public Monster monster { get; set; }
        public string type { get; set; } = string.Empty;
        public int? amount { get; set; }
    }
}
