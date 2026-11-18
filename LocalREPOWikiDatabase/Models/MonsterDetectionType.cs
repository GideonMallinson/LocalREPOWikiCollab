using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("MonsterDetectionType")]
    public class MonsterDetectionType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public int detection_id { get; set; }
        [ForeignKey("detection_id")]
        public DetectionType type { get; set; }

        public int monster_id { get; set; }
        [ForeignKey("monster_id")]
        public Monster monster { get; set; }
    }
}
