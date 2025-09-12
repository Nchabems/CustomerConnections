using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public partial class Holidays
    {
        [Key]
        public int ID { get; set; }
        [Column("Holiday"), DataType(DataType.Date)]
        public DateOnly? Holiday { get; set; }
    }
}
