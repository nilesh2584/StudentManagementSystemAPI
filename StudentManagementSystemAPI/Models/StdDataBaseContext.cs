using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StudentManagementSystemAPI.Models;

public partial class StdDataBaseContext : DbContext
{
    public StdDataBaseContext()
    {
    }

    public StdDataBaseContext(DbContextOptions<StdDataBaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Stdtable> Stdtables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Stdtable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Stdtable__3214EC27E8CFF0C9");

            entity.ToTable("Stdtable");

            entity.HasIndex(e => e.Email, "UQ__Stdtable__A9D1053458C8ECC1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Course)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
