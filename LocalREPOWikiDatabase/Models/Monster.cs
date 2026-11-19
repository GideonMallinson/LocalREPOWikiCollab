using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Monster")]
    [Index("name", IsUnique = true)]
    internal class Monster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string? image { get; set; }
        public string name { get; set; } = string.Empty;
        public int? level { get; set; }
        public int? strength_breakpoint {  get; set; }
        public double? mass { get; set; }
        public string? ability { get; set; }
        public bool? crouched_attack { get; set; }
        public int? orb_value_id { get; set; }
        public string? behavior { get; set; }
        public int? health { get; set; }

        public List<MonsterTip> tips { get; } = new List<MonsterTip>();
        public List<MonsterDetectionType> detections { get; } = new List<MonsterDetectionType>();
        public List<MonsterDamage> damages { get; } = new List<MonsterDamage>();

        [ForeignKey("orb_value_id")]
        public OrbValue orb_value { get; set; }
    }
}
