using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("DetectionType")]
    public class DetectionType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string type { get; set; }
    }
}
