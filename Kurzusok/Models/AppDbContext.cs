using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Kurzusok.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Hallgatok> Hallgatoks { get; set; }

    public virtual DbSet<Jelentkezesek> Jelentkezeseks { get; set; }

    public virtual DbSet<Kurzus> Kurzusoks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite("Data Source=Data/Kurzusok.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hallgatok>(entity =>
        {
            entity.ToTable("hallgatok");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Nev).HasColumnName("nev");
            entity.Property(e => e.SzuletesiDatum).HasColumnName("szuletesi_datum");
        });

        modelBuilder.Entity<Jelentkezesek>(entity =>
        {
            entity.ToTable("jelentkezesek");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HallgatoId).HasColumnName("hallgato_id");
            entity.Property(e => e.JelentkezesDatuma).HasColumnName("jelentkezes_datuma");
            entity.Property(e => e.KurzusId).HasColumnName("kurzus_id");

            entity.HasOne(d => d.Hallgato).WithMany(p => p.Jelentkezeseks)
                .HasForeignKey(d => d.HallgatoId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Kurzus).WithMany(p => p.Jelentkezeseks)
                .HasForeignKey(d => d.KurzusId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Kurzus>(entity =>
        {
            entity.ToTable("kurzusok");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ar).HasColumnName("ar");
            entity.Property(e => e.Cim).HasColumnName("cim");
            entity.Property(e => e.Leiras).HasColumnName("leiras");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
