using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class Eskom_User_Info
    {
        [Column("EMPLOYEE NUMBER"), StringLength(50)]
        public string? EMPLOYEENUMBER { get; set; }

        [Column("TITLE"), StringLength(50)]
        public string? TITLE { get; set; }

        [Column("SURNAME"), StringLength(50)]
        public string? SURNAME { get; set; }

        [Column("NICKNAME"), StringLength(50)]
        public string? NICKNAME { get; set; }

        [Column("INITIALS"), StringLength(50)]
        public string? INITIALS { get; set; }

        [Column("FIRST NAME"), StringLength(50)]
        public string? FIRSTNAME { get; set; }

        [Column("EMPL PAY SCALE GROUP"), StringLength(50)]
        public string? EMPLPAYSCALEGROUP { get; set; }

        [Column("PERSONNEL AREA DESCRIPTION"), StringLength(50)]
        public string? PERSONNELAREADESCRIPTION { get; set; }

        [Column("PERSONNEL SUBAREA DESCRIPTION"), StringLength(50)]
        public string? PERSONNELSUBAREADESCRIPTION { get; set; }

        [Column("CLUSTER"), StringLength(50)]
        public string? CLUSTER { get; set; }

        [Column("OU"), StringLength(50)]
        public string? OU { get; set; }

        [Column("ORG UNIT DESCRIPTION"), StringLength(50)]
        public string? ORGUNITDESCRIPTION { get; set; }

        [Column("JOB DESCRIPTION"), StringLength(50)]
        public string? JOBDESCRIPTION { get; set; }

        [Column("EMAIL ADDRESS"), StringLength(50)]
        public string? EMAILADDRESS { get; set; }

        [Column("BUILDING NAME"), StringLength(50)]
        public string? BUILDINGNAME { get; set; }

        [Column("STREET"), StringLength(50)]
        public string? STREET { get; set; }

        [Column("CITY"), StringLength(50)]
        public string? CITY { get; set; }

        [Column("REGION"), StringLength(50)]
        public string? REGION { get; set; }
    }
}
