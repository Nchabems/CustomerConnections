using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class IssuedQuotations
    {
        [Column("Quotation ID"), StringLength(50)]
        public string? QuotationID { get; set; }
        [Column("Project Name"), StringLength(255)]
        public string? ProjectName { get; set; }
        [Column("Type of Quote"), StringLength(50)]
        public string? TypeOfQuote { get; set; }
        [Column("Grid"), StringLength(50)]
        public string? Grid { get; set; }
        [Column("Transmission Planner"), StringLength(50)]
        public string? TransmissionPlanner { get; set; }
        [Column("Tx Substation"), StringLength(50)]
        public string? TxSubstation { get; set; }
        [Column("Tx Customer Name"), StringLength(5000)]
        public string? TxCustomerName { get; set; }
        [Column("Customer Division"), StringLength(50)]
        public string? CustomerDivision { get; set; }
        [Column("Chief Engineer"), StringLength(50)]
        public string? ChiefEngineer { get; set; }
        [Column("Received date"), DataType(DataType.Date)]
        public DateTime? ReceivedDate { get; set; }
        [Column("Expected Issue Date"), DataType(DataType.Date)]
        public DateTime? ExpectedIssueDate { get; set; }
        [Column("Issued Date"), DataType(DataType.Date)]
        public DateTime? IssuedDate { get; set; }
        [Column("SubmittedBy"), StringLength(50)]
        public string? SubmittedBy { get; set; }

        [Column("Days to Issue"), StringLength(50)]
        public int DaystoIssue { get; set; }

        [Column("Accepted"), DataType(DataType.Date)]
        public DateTime? Accepted { get; set; }

        [Column("ServiceReq"), StringLength(50)]
        public string? ServiceReq { get; set; }

        [Column("PLCM Expiry Date"), DataType(DataType.Date)]
        public DateTime? PLCMExpiryDate { get; set; }

        [Column("Expire Date"), DataType(DataType.Date)]
        public DateTime? ExpireDate { get; set; }

        [Column("MVA", TypeName = "decimal(18, 0)")]
        public decimal? MVA { get; set; }

        [Column("Longitude"), StringLength(50)]
        public string? Longitude { get; set; }

        [Column("Latitude"), StringLength(50)]
        public string? Latitude { get; set; }

        [Column("Year 1 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year1Load { get; set; }

        [Column("Year 2 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year2Load { get; set; }

        [Column("Year 3 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year3Load { get; set; }

        [Column("Recommended Option"), StringLength(50)]
        public string? RecommendedOption { get; set; }

        [Column("Dedicated CC", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? DedicatedCC { get; set; }

        [Column("Shared CC", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? SharedCC { get; set; }

        [Column("PreEng Cost", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? PreEngCost { get; set; }

        [Column("Upstream Costs", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? UpstreamCosts { get; set; }

        [Column("Monopoly Works", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? MonopolyWorks { get; set; }

        [Column("TotalEskom", TypeName = "decimal(18, 2)"), DataType(DataType.Currency)]
        public decimal? TotalEskom { get; set; }

        [Column("Total Self Build Cost", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? TotalSelfBuildCost { get; set; }

        [Column("PlannerComments"), StringLength(50000)]
        public string? PlannerComments { get; set; }

        [Column("Soft Copies Handed In"), DataType(DataType.Date)]
        public DateTime? SoftCopiesHandedIn { get; set; }
    }
}
