using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    public class Upgrade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string image { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public int min_base_cost { get; set; }
        public int max_base_cost { get; set; }
        
    }
}
