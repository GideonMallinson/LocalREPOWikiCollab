using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    public class ExplosiveMonsterDamage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public Monster monster { get; set; } = new();
        public string type { get; set; } = string.Empty;
        public int amount { get; set; }
    }
}
