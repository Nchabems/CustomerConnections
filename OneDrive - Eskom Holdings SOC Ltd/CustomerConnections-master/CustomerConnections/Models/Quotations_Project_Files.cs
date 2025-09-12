using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class Quotations_Project_Files
    {
        [Key]
        [Column("Quotation ID"), StringLength(50)]
        public string? QuotationID { get; set; }

        [Column("ICE Application"), StringLength(50)]
        public string? ICEApplication { get; set; }

        [Column("ICE Acceptance"), StringLength(50)]
        public string? ICEAcceptance { get; set; }

        [Column("ICE PCR"), StringLength(50)]
        public string? ICEPCR { get; set; }

        [Column("ICE Costs"), StringLength(50)]
        public string? ICECosts { get; set; }

        [Column("Comment"), StringLength(50)]
        public string? Comment { get; set; }

        [Column("ICE Quote"), StringLength(50)]
        public string? ICEQuote { get; set; }

        [Column("ICE Report"), StringLength(50)]
        public string? ICEReport { get; set; }

        [Column("ICE Case Files"), StringLength(50)]
        public string? ICECaseFiles { get; set; }

        [Column("ICE Milestone"), StringLength(50)]
        public string? ICEMilestone { get; set; }

        [Column("BQ Application"), StringLength(50)]
        public string? BQApplication { get; set; }

        [Column("BQ Acceptance"), StringLength(50)]
        public string? BQAcceptance { get; set; }

        [Column("BQ PCR"), StringLength(50)]
        public string? BQPCR { get; set; }

        [Column("BQ Costs"), StringLength(50)]
        public string? BQCosts { get; set; }

        [Column("BQ Quote"), StringLength(50)]
        public string? BQQuote { get; set; }

        [Column("BQ Report"), StringLength(50)]
        public string? BQReport { get; set; }

        [Column("BQ Case Files"), StringLength(50)]
        public string? BQCaseFiles { get; set; }

        [Column("BQ Milestone"), StringLength(50)]
        public string? BQMilestone { get; set; }

        [StringLength(2000)]
        public string? ApplicationFilesDir { get; set; }
    }
}
