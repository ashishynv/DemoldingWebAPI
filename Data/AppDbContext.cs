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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>().ToTable("Cor_Items");
        modelBuilder.Entity<Item>().HasKey(x => x.RowID);
        modelBuilder.Entity<Item>().Property(x => x.RowID).ValueGeneratedOnAdd();

        modelBuilder.Entity<CorMachine>().ToTable("Cor_Machines");  // ✅
        modelBuilder.Entity<CorMachine>().HasKey(x => x.RowId);     // ✅

        modelBuilder.Entity<Company>().ToTable("Cor_Company");
        modelBuilder.Entity<Company>().HasKey(x => x.RowID);

        modelBuilder.Entity<Branch>().ToTable("Cor_Branch");
        modelBuilder.Entity<Branch>().HasKey(x => x.RowID);

        modelBuilder.Entity<Shift>().ToTable("mstShifts");
        modelBuilder.Entity<Shift>().HasKey(x => x.RowID);
        modelBuilder.Entity<Shift>().Property(x => x.RowID).ValueGeneratedOnAdd();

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
    }
}