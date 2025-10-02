using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using EntityLayer;
namespace DataAccessLayer;

public partial class HisseDbContext : DbContext
{
    public HisseDbContext()
    {
    }

    public HisseDbContext(DbContextOptions<HisseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AbonelikPlan> AbonelikPlans { get; set; }

    public virtual DbSet<AktifAbone> AktifAbones { get; set; }

    public virtual DbSet<Coin> Coins { get; set; }

    public virtual DbSet<Hisse> Hisses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=HisseDB;Integrated Security=True;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AbonelikPlan>(entity =>
        {
            entity.HasKey(e => e.AbonePlanId);

            entity.ToTable("AbonelikPlan");

            entity.Property(e => e.AbonePlanId).HasColumnName("AbonePlanID");
            entity.Property(e => e.Durationmonths).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<AktifAbone>(entity =>
        {
            entity.HasKey(e => e.AboneId);

            entity.ToTable("AktifAbone");

            entity.Property(e => e.AboneId).HasColumnName("AboneID");
        });

        modelBuilder.Entity<Coin>(entity =>
        {
            entity.ToTable("Coin");

            entity.Property(e => e.CoinId).HasColumnName("CoinID");
        });

        modelBuilder.Entity<Hisse>(entity =>
        {
            entity.ToTable("Hisse");

            entity.Property(e => e.HisseId).HasColumnName("HisseID");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Mail).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(64);
            entity.Property(e => e.Surname).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
