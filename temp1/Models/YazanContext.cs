using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace temp1.Models;

public partial class YazanContext : DbContext
{
    public YazanContext()
    {
    }

    public YazanContext(DbContextOptions<YazanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TableBooking> TableBookings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=INVEST-IT150\\SQLEXPRESS;Database=yazan;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TableBooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__TableBoo__73951ACDC25EEDBC");

            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
