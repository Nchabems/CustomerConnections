using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public partial class ChiefEngineer
    {
        [Key]
        [Column("chief"), StringLength(50)]
        public string? chief { get; set; }
    }
}