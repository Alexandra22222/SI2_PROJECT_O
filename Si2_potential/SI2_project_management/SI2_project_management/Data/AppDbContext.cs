using Microsoft.EntityFrameworkCore;
using SI2_project_management.Models;
using System.Collections.Generic;
using System.Diagnostics;

namespace SI2_project_management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Projekat> Projekat { get; set; }
        public DbSet<RadniPaket> RadniPaket { get; set; }
        public DbSet<Zadatak> Zadatak { get; set; }
        public DbSet<Aktivnost> Aktivnost { get; set; }
        public DbSet<Zaposleni> Zaposleni { get; set; }
        public DbSet<Tim> Tim { get; set; }
        public DbSet<ZadatakZaposleni> ZadatakZaposleni { get; set; }
        public DbSet<AktivnostZaposleni> AktivnostZaposleni { get; set; }
        public DbSet<TimZaposleni> TimZaposleni { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Projekat → RadniPaket
            modelBuilder.Entity<RadniPaket>()
                .HasOne(r => r.Projekat)
                .WithMany(p => p.RadniPaket)
                .HasForeignKey(r => r.ProjekatId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 RadniPaket → Zadatak
            modelBuilder.Entity<Zadatak>()
                .HasOne(z => z.RadniPaket)
                .WithMany(rp => rp.Zadatak)
                .HasForeignKey(z => z.RadniPaketId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Zadatak → Aktivnost
            modelBuilder.Entity<Aktivnost>()
                .HasOne(a => a.Zadatak)
                .WithMany(z => z.Aktivnost)
                .HasForeignKey(a => a.ZadatakId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Tim → Zaposleni
            modelBuilder.Entity<Zaposleni>()
                .HasOne(z => z.Tim)
                .WithMany(t => t.Zaposleni)
                .HasForeignKey(z => z.IdTima)
                .OnDelete(DeleteBehavior.SetNull);

            // 🔹 Tim → Projekat
            modelBuilder.Entity<Projekat>()
                .HasOne(p => p.Tim)
                .WithMany(t => t.Projekat)
                .HasForeignKey(p => p.TimId)
                .OnDelete(DeleteBehavior.SetNull);

            // 🔹 Zadatak ↔ Zaposleni (many-to-many)
            modelBuilder.Entity<ZadatakZaposleni>()
                .HasOne(zz => zz.Zaposleni)
                .WithMany(z => z.ZadatakZaposleni)
                .HasForeignKey(zz => zz.IdZaposlenog)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ZadatakZaposleni>()
                .HasOne(zz => zz.Zadatak)
                .WithMany(z => z.ZadatakZaposleni)
                .HasForeignKey(zz => zz.IdZadatka)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Aktivnost ↔ Zaposleni (many-to-many)
            modelBuilder.Entity<AktivnostZaposleni>()
                .HasOne(az => az.Zaposleni)
                .WithMany(z => z.AktivnostZaposleni)
                .HasForeignKey(az => az.IdZaposlenog)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AktivnostZaposleni>()
                .HasOne(az => az.Aktivnost)
                .WithMany(a => a.AktivnostZaposleni)
                .HasForeignKey(az => az.IdAktivnosti)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimZaposleni>()
                .HasOne(tz => tz.Tim)
                .WithMany()
                .HasForeignKey(tz => tz.TimId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimZaposleni>()
                .HasOne(tz => tz.Zaposleni)
                .WithMany()
                .HasForeignKey(tz => tz.ZaposleniId)
                .OnDelete(DeleteBehavior.Cascade);


            // 🔹 Indeksi (za bržu pretragu)
            modelBuilder.Entity<Projekat>().HasIndex(p => p.StatusZavrsetka);
            modelBuilder.Entity<RadniPaket>().HasIndex(r => r.StatusZavrsetka);
            modelBuilder.Entity<Zadatak>().HasIndex(z => z.StatusZavrsetka);
            modelBuilder.Entity<Aktivnost>().HasIndex(a => a.StatusZavrsetka);
        }
    }
}

