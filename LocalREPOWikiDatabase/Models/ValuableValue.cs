using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("ValuableValue")]
    [Index("type", IsUnique = true)]
    public class ValuableValue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string type { get; set; } = string.Empty;
        public int min_value { get; set; }
        public int max_value { get; set; }

    }
}
