using CustomerConnections.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System;

namespace CustomerConnections.Data
{
    public class DataContext:DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Report1QuotationNew> QuotationRequests { get; set; }
        public DbSet<Planner> Planners { get; set; }
        public DbSet<TxSubstation> Substations { get; set; }
        public DbSet<ChiefEngineer> ChiefEngineers { get; set; }
        public DbSet<Holidays> Holidays { get; set; }
        public DbSet<AllocatedNotRegistered> allocatedNotRegistereds { get; set; }
        public DbSet<IssuedQuotations> IssuedQuotations { get; set; }
        public DbSet<NewApplications> NewApplications { get; set; }
        public DbSet<Quotations_Project_Files> Quotations_Project_Files { get; set; }
        public DbSet<Eskom_User_Info> Eskom_User_Info { get; set; }
        public DbSet<GAUUserInfo> GAUUsers { get; set; }
        public DbSet<RegisteredNotIssued> registeredNotIssueds { get; set; }
        public DbSet<CancelledQuotations> CancelledQuotations { get; set; }

        // You can override the OnModelCreating method if you need to configure model properties
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Model configuration goes here
            modelBuilder.Entity<Report1QuotationNew>().ToTable("Report1QuotationNew");
            modelBuilder.Entity<ChiefEngineer>().ToTable("ChiefEngineer");
            modelBuilder.Entity<Planner>().ToTable("Planner");
            modelBuilder.Entity<TxSubstation>().ToTable("TxSubstation");
            modelBuilder.Entity<Quotations_Project_Files>().ToTable("Quotations Project Files");
            modelBuilder.Entity<Eskom_User_Info>().ToTable("Eskom User Info");
            modelBuilder.Entity<GAUUserInfo>().ToTable("GAUUserInfo");
            modelBuilder.Entity<AllocatedNotRegistered>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                entity.ToView("AllocatedNotRegistered", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<IssuedQuotations>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                entity.ToView("IssuedQuotations", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<NewApplications>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                entity.ToView("NewApplications", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<RegisteredNotIssued>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                entity.ToView("RegisteredNotIssued", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<CancelledQuotations>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                entity.ToView("CancelledQuotations", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<Eskom_User_Info>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                //entity.ToView("Eskom User Info", "dbo"); // If mapping to a database view
            });
            modelBuilder.Entity<GAUUserInfo>(entity =>
            {
                entity.HasNoKey(); // Configures the entity as keyless
                //entity.ToView("GAUUserInfo", "dbo"); // If mapping to a database view
            });
        }
    }
}
