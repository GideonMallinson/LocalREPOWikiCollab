using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalREPOWikiDatabase.Models
{
    [Table("Location")]
    [Index("name", IsUnique = true)]
    internal class Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string? image { get; set; }
        public string name { get; set; } = string.Empty;
        public string encountering_type { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
    }
}
