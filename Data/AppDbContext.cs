using DemoldingWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoldingWebAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items { get; set; }
    public DbSet<CorMachine> Machines { get; set; }  // ✅ Machine → CorMachine
    public DbSet<Company> Companies { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<ReasonCode> ReasonCodes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserInfo> UserInfos { get; set; }

    public DbSet<EntityMaster> EntityMasters { get; set; }
    public DbSet<ERPCodeMapping> ERPCodeMappings { get; set; }
    public DbSet<PrintTemplate> PrintTemplates { get; set; }
    public DbSet<QRPrint> QRPrints { get; set; }
    public DbSet<AppLog> AppLogs { get; set; }
    public DbSet<PartImage> PartImages { get; set; }
    public DbSet<PartMarkSelection> PartMarkSelections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>().ToTable("Cor_Items");
        modelBuilder.Entity<Item>().HasKey(x => x.RowID);
        modelBuilder.Entity<Item>().Property(x => x.RowID).ValueGeneratedOnAdd();

        //modelBuilder.Entity<CorMachine>().ToTable("Cor_Machines");  // ✅
        //modelBuilder.Entity<CorMachine>().HasKey(x => x.RowId);     // ✅
        modelBuilder.Entity<CorMachine>(entity =>
        {
            entity.ToTable("Cor_Machines");
            entity.HasKey(x => x.RowId);

            // ✅ Configure numeric columns
            entity.Property(x => x.RowId).HasColumnType("numeric(18,0)").ValueGeneratedOnAdd();
            entity.Property(x => x.CompID).HasColumnType("numeric(18,0)").IsRequired(false);
            entity.Property(x => x.BranchID).HasColumnType("numeric(18,0)").IsRequired(false);
            entity.Property(x => x.Rejection_Allows_Days).HasColumnType("numeric(2,0)");

            // ✅ Configure bit columns as nullable
            entity.Property(x => x.IsPrintable).HasColumnType("bit").IsRequired(false);
            entity.Property(x => x.IsActive).HasColumnType("bit").IsRequired(false);
            entity.Property(x => x.ConveryStop_ProcessActivate).HasColumnType("bit").IsRequired(false);
            entity.Property(x => x.BC356AgentActive).HasColumnType("bit").IsRequired(false);

            // ✅ Configure int columns
            entity.Property(x => x.StickerCapacityNos).HasColumnType("int");
            entity.Property(x => x.StickerCounter).HasColumnType("int");
            entity.Property(x => x.CarrierNos).HasColumnType("int");
            entity.Property(x => x.Conv_FirstStopSecond).HasColumnType("int");
            entity.Property(x => x.PrinterFailOverStickerCapacityNos).HasColumnType("int");
            entity.Property(x => x.PrinterFailOverStickerCounter).HasColumnType("int");

            // ✅ Configure TimeSpan
            entity.Property(x => x.CycleTime).HasColumnType("time(7)");

            // ✅ Audit fields
            entity.Property(x => x.CreatedBy).HasMaxLength(50);
            entity.Property(x => x.ModifedBy).HasMaxLength(50);
        }); modelBuilder.Entity<Company>().ToTable("Cor_Company");
        modelBuilder.Entity<Company>().HasKey(x => x.RowID);

        
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("Cor_Branch");
            entity.HasKey(x => x.RowID);
            entity.Property(x => x.RowID)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18,0)");
            entity.Property(x => x.CompanyID)
                .HasColumnType("numeric(18,0)");  // ✅ This fixes the error
        });

       
        modelBuilder.Entity<Shift>(entity =>
        {
            entity.ToTable("mstShifts");
            entity.HasKey(x => x.RowID);

            // ✅ Configure RowID as numeric(18,0)
            entity.Property(x => x.RowID)
                .HasColumnType("numeric(18,0)")
                .ValueGeneratedOnAdd();

            // ✅ Configure decimal columns
            entity.Property(x => x.TotalHrs)
                .HasColumnType("numeric(18,2)");
            entity.Property(x => x.TotalMins)
                .HasColumnType("numeric(18,2)");
            entity.Property(x => x.ActualRunningTime)
                .HasColumnType("numeric(18,0)");

            // ✅ Configure int columns
            entity.Property(x => x.IsActive)
                .HasColumnType("int");
            entity.Property(x => x.EffClr1)
                .HasColumnType("int");
            entity.Property(x => x.EffClr2)
                .HasColumnType("int");
            entity.Property(x => x.EffClr3)
                .HasColumnType("int");
            entity.Property(x => x.BufferMinutes)
                .HasColumnType("int");
            entity.Property(x => x.ShiftTotalSeconds)
                .HasColumnType("int");

            // Audit fields
            entity.Property(x => x.Created).IsRequired();
            entity.Property(x => x.CreatedBy).HasMaxLength(80);
            entity.Property(x => x.ModifiedBy).HasMaxLength(80);
        });
        modelBuilder.Entity<ReasonCode>().ToTable("Cor_ReasonCodes");
        modelBuilder.Entity<ReasonCode>().HasKey(x => x.Code);
        modelBuilder.Entity<ReasonCode>()
            .Property(x => x.Code)
            .HasColumnName("ReasonCode");
        modelBuilder.Entity<User>().ToTable("Cor_Users");
        modelBuilder.Entity<User>().HasKey(x => x.EmpCode);

       
        modelBuilder.Entity<UserInfo>().ToTable("Cor_UserInfo");
        modelBuilder.Entity<UserInfo>().HasKey(x => x.EmpCode);

        modelBuilder.Entity<UserInfo>()
        .Property(x => x.ModifiedBy)
        .HasColumnName("ModifiedBy");


        // In OnModelCreating, add:
        modelBuilder.Entity<EntityMaster>().ToTable("Cor_EntityMaster");
        modelBuilder.Entity<EntityMaster>().HasKey(x => x.RowID);
        modelBuilder.Entity<EntityMaster>().Property(x => x.RowID).ValueGeneratedOnAdd();

        modelBuilder.Entity<ERPCodeMapping>().ToTable("Cor_ERPCodeMapping");
        modelBuilder.Entity<ERPCodeMapping>().HasKey(x => x.RowID);
        modelBuilder.Entity<ERPCodeMapping>().Property(x => x.RowID).ValueGeneratedOnAdd();

        modelBuilder.Entity<PrintTemplate>().ToTable("mPrnTemplates");
        modelBuilder.Entity<PrintTemplate>().HasKey(x => x.RowID);
        modelBuilder.Entity<PrintTemplate>().Property(x => x.RowID).ValueGeneratedOnAdd();

        // QRPrint table - note: table name is tbl_ManualPrintCodes
        modelBuilder.Entity<QRPrint>().ToTable("tbl_ManualPrintCodes");
        modelBuilder.Entity<QRPrint>().HasKey(x => x.SrNo);
        modelBuilder.Entity<QRPrint>().Property(x => x.SrNo).ValueGeneratedOnAdd();

        modelBuilder.Entity<AppLog>().ToTable("ApplicationLogs");
        modelBuilder.Entity<AppLog>().HasKey(x => x.RowID);
        modelBuilder.Entity<AppLog>().Property(x => x.RowID).ValueGeneratedOnAdd();
        modelBuilder.Entity<PartImage>().ToTable("PU_PartImages");
        modelBuilder.Entity<PartImage>().HasKey(x => x.ERPCode);

        modelBuilder.Entity<PartMarkSelection>().ToTable("PU_Part_MarkSelections");
        modelBuilder.Entity<PartMarkSelection>().HasKey(x => x.RowID);
        modelBuilder.Entity<PartMarkSelection>().Property(x => x.RowID).ValueGeneratedOnAdd();

    }
}