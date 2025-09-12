using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CustomerConnections.Models
{
    public class Report1QuotationNew
    {
        [Column("Grid"), StringLength(50)]
        public string? Grid { get; set; }

        [Required][Column("Project Name"), StringLength(255)]
        public string? ProjectName { get; set; }

        [Column("MVA", TypeName = "decimal(18, 0)")]
        public decimal? MVA { get; set; } = 0;

        [Column("Type of Quote"), StringLength(50)]
        public string? TypeOfQuote { get; set; }

        [Required][Column("ServiceReq"), StringLength(50)]
        public string? ServiceReq { get; set; }

        [Key]
        [Column("Quotation ID"), StringLength(50)]
        public string? QuotationID { get; set; }

        [Column("BQ Annex Number"), StringLength(50)]
        public string? BQAnnexNumber { get; set; }

        [Column("Chief Engineer"), StringLength(50)]
        public string? ChiefEngineer { get; set; }

        [Column("Transmission Planner"), StringLength(50)]
        public string? TransmissionPlanner { get; set; }

        [Required][Column("Tx Customer Name"), StringLength(5000)]
        public string? TxCustomerName { get; set; }

        [Column("Tx Substation"), StringLength(50)]
        public string? TxSubstation { get; set; }

        [Column("Received date"), DataType(DataType.Date)]
        public DateTime? ReceivedDate { get; set; }

        [Column("Expected Issue Date"), DataType(DataType.Date)]
        public DateTime? ExpectedIssueDate { get; set; }

        [Column("Issued Date"), DataType(DataType.Date)]
        public DateTime? IssuedDate { get; set; }

        [Column("Hard Copies Handed In"), DataType(DataType.Date)]
        public DateTime? HardCopiesHandedIn { get; set; }

        [Column("Soft Copies Handed In"), DataType(DataType.Date)]
        public DateTime? SoftCopiesHandedIn { get; set; }

        [Column("Expire Date"), DataType(DataType.Date)]
        public DateTime? ExpireDate { get; set; }

        [Column("Accepted"), DataType(DataType.Date)]
        public DateTime? Accepted { get; set; }

        [Column("Tx capital cost (Rm)", TypeName = "decimal(18, 2)"), DataType(DataType.Currency)]
        public decimal? TxCapitalCost { get; set; }

        [Column("Cost Category(1<35m,2>35m, 3>50m)")]
        public int? CostCategory { get; set; }

        [Column("Customer Division"), StringLength(50)]
        public string? CustomerDivision { get; set; }

        [Column("Comments"), StringLength(50000)]
        public string? Comments { get; set; }

        [Column("Application Date"), DataType(DataType.Date)]
        public DateTime? ApplicationDate { get; set; }

        [Column("Person Issued to:"), StringLength(50)]
        public string? PersonIssuedTo { get; set; }

        [Column("Longitude"), StringLength(50)]
        public string? Longitude { get; set; }

        [Column("Latitude"), StringLength(50)]
        public string? Latitude { get; set; }

        [Column("Year 1 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year1Load { get; set; } = 0;

        [Column("Year 2 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year2Load { get; set; } = 0;

        [Column("Project Manager"), StringLength(50)]
        public string? ProjectManager { get; set; }

        [Column("Year 3 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year3Load { get; set; } = 0;

        [Column("Year 4 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year4Load { get; set; } = 0;

        [Column("Year 5 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year5Load { get; set; } = 0;

        [Column("Dedicated CC", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? DedicatedCC { get; set; }

        [Column("Shared CC", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? SharedCC { get; set; }

        [Column("PreEng Cost", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? PreEngCost { get; set; }

        [Required][Column("TypeOfSupply"), StringLength(50)]
        public string? TypeOfSupply { get; set; }

        [Column("Expected Registration Date"), DataType(DataType.Date)]
        public DateTime? ExpectedRegistrationDate { get; set; }

        [Column("Project Files")]
        public bool? ProjectFiles { get; set; }

        [Column("Connection Date"), DataType(DataType.Date)]
        public DateTime? ConnectionDate { get; set; } = DateTime.Now;

        [Column("Upstream Costs", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? UpstreamCosts { get; set; }

        [Column("PLCM Expiry Date"), DataType(DataType.Date)]
        public DateTime? PLCMExpiryDate { get; set; }

        [Column("sector"), StringLength(50)]
        public string? Sector { get; set; }

        [Column("loadTransfer"), StringLength(50)]
        public string? LoadTransfer { get; set; }

        [Required][Column("Customer Application Date"), DataType(DataType.Date)]
        public DateTime? CustomerApplicationDate { get; set; } = DateTime.Now;

        [Column("Year 6 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year6Load { get; set; } = 0;

        [Column("Year 7 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year7Load { get; set; } = 0;

        [Column("Year 8 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year8Load { get; set; } = 0;

        [Column("Year 9 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year9Load { get; set; } = 0;

        [Column("Year 10 Load", TypeName = "decimal(18, 0)")]
        public decimal? Year10Load { get; set; } = 0;

        [Column("Report Number"), StringLength(50)]
        public string? ReportNumber { get; set; }

        [Column("Monopoly Works", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? MonopolyWorks { get; set; }

        [Column("Total Self Build Cost", TypeName = "decimal(18, 0)"), DataType(DataType.Currency)]
        public decimal? TotalSelfBuildCost { get; set; }

        [Column("Recommended Option"), StringLength(50)]
        public string? RecommendedOption { get; set; }

        [Column("Technology"), StringLength(50)]
        public string? Technology { get; set; }

        [Column("Programme"), StringLength(50)]
        public string? Programme { get; set; }

        [Required][Column("Phasing"), StringLength(50)]
        public string? Phasing { get; set; }

        [Column("PointOfSupply"), StringLength(50000)]
        public string? PointOfSupply { get; set; }

        [Column("OtherTxConnYN"), StringLength(50)]
        public string? OtherTxConnYN { get; set; }

        [Column("OtherTxConn"), StringLength(50000)]
        public string? OtherTxConn { get; set; }

        [Column("Industrial", TypeName = "decimal(18, 0)")]
        public decimal? Industrial { get; set; } = 0;

        [Column("Mining", TypeName = "decimal(18, 0)")]
        public decimal? Mining { get; set; } = 0;

        [Column("Commercial", TypeName = "decimal(18, 0)")]
        public decimal? Commercial { get; set; } = 0;

        [Column("Rural", TypeName = "decimal(18, 0)")]
        public decimal? Rural { get; set; } = 0;

        [Column("Traction", TypeName = "decimal(18, 0)")]
        public decimal? Traction { get; set; } = 0;

        [Column("Residential", TypeName = "decimal(18, 0)")]
        public decimal? Residential { get; set; } = 0;

        [Column("OtherSectore", TypeName = "decimal(18, 0)")]
        public decimal? OtherSector { get; set; } = 0;

        [Column("Generation"), StringLength(50)]
        public string? Generation { get; set; }

        [Column("ConnVoltage", TypeName = "decimal(18, 0)")]
        public decimal? ConnVoltage { get; set; } = 0;

        [Column("MaxLoadLifeSpan", TypeName = "decimal(18, 0)")]
        public decimal? MaxLoadLifeSpan { get; set; } = 0;

        [Column("CoGenMVA", TypeName = "decimal(18, 0)")]
        public decimal? CoGenMVA { get; set; } = 0;

        [Column("ExistingCoGenYN"), StringLength(50)]
        public string? ExistingCoGenYN { get; set; }

        [Column("InterConnectYN"), StringLength(50)]
        public string? InterConnectYN { get; set; }

        [Column("AnnualLoadFactor", TypeName = "decimal(18, 0)")]
        public decimal? AnnualLoadFactor { get; set; } = 0;

        [Column("OtherInfo"), StringLength(50000)]
        public string? OtherInfo { get; set; }

        [Column("PowerFactor", TypeName = "decimal(18, 0)")]
        public decimal? PowerFactor { get; set; } = 0;

        [Column("ConnPoint"), StringLength(50)]
        public string? ConnPoint { get; set; }

        [Column("BidWindowYN"), StringLength(50)]
        public string? BidWindowYN { get; set; }

        [Column("WheelingYN"), StringLength(50)]
        public string? WheelingYN { get; set; }

        [Column("WheelingName"), StringLength(50)]
        public string? WheelingName { get; set; }

        [Column("PreviousRoundsYN"), StringLength(50)]
        public string? PreviousRoundsYN { get; set; }

        [Column("PreviousRounds"), StringLength(50)]
        public string? PreviousRounds { get; set; }

        [Column("ConstructionOfAssets"), StringLength(100)]
        public string? ConstructionOfAssets { get; set; }

        [Column("ConnReliability"), StringLength(50)]
        public string? ConnReliability { get; set; }

        [Column("Wind", TypeName = "decimal(18, 0)")]
        public decimal? Wind { get; set; } = 0;

        [Column("CSPTrough", TypeName = "decimal(18, 0)")]
        public decimal? CSPTrough { get; set; } = 0;

        [Column("CSPTower", TypeName = "decimal(18, 0)")]
        public decimal? CSPTower { get; set; } = 0;

        [Column("PV", TypeName = "decimal(18, 0)")]
        public decimal? PV { get; set; } = 0;

        [Column("ConcentratingPV", TypeName = "decimal(18, 0)")]
        public decimal? ConcentratingPV { get; set; } = 0;

        [Column("Landfill", TypeName = "decimal(18, 0)")]
        public decimal? Landfill { get; set; } = 0;

        [Column("Biomass", TypeName = "decimal(18, 0)")]
        public decimal? Biomass { get; set; } = 0;

        [Column("Biogas", TypeName = "decimal(18, 0)")]
        public decimal? Biogas { get; set; } = 0;

        [Column("Hydro", TypeName = "decimal(18, 0)")]
        public decimal? Hydro { get; set; } = 0;

        [Column("Coal", TypeName = "decimal(18, 0)")]
        public decimal? Coal { get; set; } = 0;

        [Column("Gas", TypeName = "decimal(18, 0)")]
        public decimal? Gas { get; set; } = 0;

        [Column("OtherTech", TypeName = "decimal(18, 0)")]
        public decimal? OtherTech { get; set; } = 0;

        [Column("NetTypeService"), StringLength(50)]
        public string? NetTypeService { get; set; }

        [Column("NetOtherTypeService"), StringLength(50)]
        public string? NetOtherTypeService { get; set; }

        [Column("DescOfAssets"), StringLength(500)]
        public string? DescOfAssets { get; set; }

        [Required][Column("PhysicalConnYN"), StringLength(50)]
        public string? PhysicalConnYN { get; set; }

        [Required][Column("OperatingUnit"), StringLength(50)]
        public string? OperatingUnit { get; set; }

        [Required]
        [Column("WhichSupply"), StringLength(50)]
        public string? WhichSupply { get; set; }

        [Required][Column("TypeOfBuild"), StringLength(50)]
        public string? TypeOfBuild { get; set; }

        [Required][Column("Name"), StringLength(50)]
        public string? Name { get; set; }

        [Required][Column("Surname"), StringLength(50)]
        public string? Surname { get; set; }

        [Required][Column("UniqueNo"), StringLength(50)]
        public string? UniqueNo { get; set; }

        [Required][Column("Designation"), StringLength(50)]
        public string? Designation { get; set; }

        [Column("Telephone"), StringLength(50)]
        public string? Telephone { get; set; }

        [Column("CompanyDiv"), StringLength(50)]
        public string? CompanyDiv { get; set; }

        [Column("Cellphone"), StringLength(50)]
        public string? Cellphone { get; set; }

        [Column("PhysicalAddress"), StringLength(500)]
        public string? PhysicalAddress { get; set; }

        [Column("PostalAddress"), StringLength(500)]
        public string? PostalAddress { get; set; }

        [Column("PhysicalCode"), StringLength(50)]
        public string? PhysicalCode { get; set; }

        [Column("PostalCode"), StringLength(50)]
        public string? PostalCode { get; set; }

        [Column("Fax"), StringLength(50)]
        public string? Fax { get; set; }

        [Required][Column("email"), StringLength(50)]
        public string? Email { get; set; }

        [Column("MVAr"), StringLength(50)]
        public string? MVAr { get; set; }

        [Column("OtherTypeOfSupply"), StringLength(500)]
        public string? OtherTypeOfSupply { get; set; }

        [Column("Load Type (Generation/Distribution)"), StringLength(50)]
        public string? LoadType { get; set; }

        [Column("Eskom Build"), StringLength(50)]
        public string? EskomBuild { get; set; }

        [Column("Self Build"), StringLength(50)]
        public string? SelfBuild { get; set; }

        [Column("Critical"), StringLength(50)]
        public string? Critical { get; set; }

        [Column("SubmittedBy"), StringLength(50)]
        public string? SubmittedBy { get; set; }

        [Column("AllocatedBy"), StringLength(50)]
        public string? AllocatedBy { get; set; }

        [Column("ProjectDetails"), StringLength(50000)]
        public string? ProjectDetails { get; set; }

        [Column("UpstreamScope"), StringLength(50000)]
        public string? UpstreamScope { get; set; }

        [Column("SharedScope"), StringLength(50000)]
        public string? SharedScope { get; set; }

        [Column("DedicatedScope"), StringLength(50000)]
        public string? DedicatedScope { get; set; }

        [Column("CostingLetterUploaded"), StringLength(50)]
        public DateTime? CostingLetterUploaded { get; set; }

        [Required][Column("title"), StringLength(50)]
        public string? Title { get; set; }

        [Column("ConstractionPeriod")]
        public int? ConstractionPeriod { get; set; }

        [Column("WhichProg"), StringLength(50)]
        public string? WhichProg { get; set; }

        [Column("PCRGenerated"), DataType(DataType.Date)]
        public DateTime? PCRGenerated { get; set; }

        [Column("PlannerComments"), StringLength(50000)]
        public string? PlannerComments { get; set; }

        [Column("ICERef"), StringLength(50)]
        public string? ICERef { get; set; }

        [Column("Year1Ind"), StringLength(50)]
        public string? Year1Ind { get; set; }

        [Column("BESS", TypeName = "decimal(18, 0)")]
        public decimal? BESS { get; set; } = 0;

        [Column("GAURepName"), StringLength(255)]
        public string? GAURepName { get; set; }

        [Column("GAURepEmail"), StringLength(50)]
        public string? GAURepEmail { get; set; }
    }
}