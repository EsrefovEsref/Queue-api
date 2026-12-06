using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace interwiev_task.Models;

public partial class QueueContext : DbContext
{
    public QueueContext(DbContextOptions<QueueContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Novbe> Novbes { get; set; }

    public virtual DbSet<Statuss> Statusses { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Novbe>(entity =>
        {
            entity.HasKey(e => e.NovbeId).HasName("PK__Novbe__3658FE8ABCAE6654");

            entity.ToTable("Novbe");

            entity.Property(e => e.NovbeCreatedat).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NovbeUserName).HasMaxLength(100);

            entity.HasOne(d => d.NovbeStatus).WithMany(p => p.Novbes)
                .HasForeignKey(d => d.NovbeStatusId)
                .HasConstraintName("FK__Novbe__NovbeStat__3B75D760");
        });

        modelBuilder.Entity<Statuss>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__Statuss__C8EE20637566A649");

            entity.ToTable("Statuss");

            entity.Property(e => e.StatusName).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
