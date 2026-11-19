using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("MonsterDetectionType")]

    [Index("detection_id", "monster_id", IsUnique = true)]
    internal class MonsterDetectionType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public int detection_id { get; set; }
        [ForeignKey("detection_id")]
        public DetectionType detection { get; set; }

        public int monster_id { get; set; }
        [ForeignKey("monster_id")]
        public Monster monster { get; set; }
    }
}
