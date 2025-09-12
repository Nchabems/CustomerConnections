using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class BusinessSupport
    {
        [Key]
        [Column("FullName"), StringLength(255)]
        public string? FullName { get; set; }

        [Column("username"), StringLength(50)]
        public string? username { get; set; }

        [Column("tel"), StringLength(50)]
        public string? tel { get; set; }
    }
}
