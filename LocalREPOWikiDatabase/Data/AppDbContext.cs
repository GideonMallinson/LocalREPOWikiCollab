using Microsoft.EntityFrameworkCore;
using LocalREPOWikiDatabase.Models;
using System.Configuration;
using System.Collections.Specialized;
using System;
using System.IO;

namespace LocalREPOWikiDatabase.Data
{
    internal class AppDbContext : DbContext
    {

        public string DbPath { get; }

        public AppDbContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, ConfigurationManager.AppSettings.Get("DB_File"));
        }

        public AppDbContext(string dPath)
        {
            DbPath = dPath;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source={DbPath}");

        public DbSet<Monster> Monsters { get; set; }
        public DbSet<MonsterDetectionType> MonsterDetectionTypes { get; set; }
        public DbSet<DetectionType> DetectionTypes { get; set; }
        public DbSet<MonsterTip> MonsterTips { get; set; }
        public DbSet<MonsterDamage> MonsterDamages { get; set; }
        public DbSet<OrbValue> OrbValues { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Valuable> Valuables { get; set; }
        public DbSet<ValuableValue> ValuableValues { get; set; }
        public DbSet<ShopItem> ShopItems { get; set; }
        public DbSet<Drone> Drones { get; set; }
        public DbSet<Weapon> Weapons { get; set; }
        public DbSet<Explosive> Explosives { get; set; }
        public DbSet<ItemMonsterDamage> ItemMonsterDamages { get; set; }
        public DbSet<LocationSummary> LocationSummary { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LocationSummary>(eb =>
            {
                eb.HasNoKey();
                eb.ToView("LocationSummary");
            });
        }

    }
}
