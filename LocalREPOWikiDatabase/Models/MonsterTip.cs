using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("MonsterTip")]
    internal class MonsterTip
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int monster_id { get; set; }
        [ForeignKey("monster_id")]
        public Monster monster { get; set; }
        public string tip { get; set; } = string.Empty;

    }
}
