using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class TxSubstation
    {
        [Key]
        public int id { get; set; }
        public string? BUName { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Municipality { get; set; }
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }
        [Column("Contact Person"), StringLength(500)] 
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Cell { get; set; }
    }
}
