using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class AllocatedNotRegistered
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
        [Column("Customer Application Date"), DataType(DataType.Date)]
        public DateTime? CustomerApplicationDate { get; set; }
        [Column("Application Date"), DataType(DataType.Date)]
        public DateTime? ApplicationDate { get; set; }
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
        [Column("Report Number"), StringLength(50)]
        public string? ReportNumber { get; set; }
        [Column("SubmittedBy"), StringLength(50)]
        public string? SubmittedBy { get; set; }
        [Column("ServiceReq"), StringLength(50)]
        public string? ServiceReq { get; set; }
        [Column("AllocatedBy"), StringLength(50)]
        public string? AllocatedBy { get; set; }
        [Column("OperatingUnit"), StringLength(50)]
        public string? OperatingUnit { get; set; }
        public int Days { get; set; }
        [Column("PlannerComments"), StringLength(50000)]
        public string? PlannerComments { get; set; }
    }
}
