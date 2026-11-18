using Microsoft.EntityFrameworkCore;
using LocalREPOWikiDatabase.Models;
using System.Configuration;
using System.Collections.Specialized;

namespace LocalREPOWikiDatabase.Data
{
    public class AppDbContext : DbContext
    {

        public string DbPath { get; }

        public AppDbContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, ConfigurationManager.AppSettings.Get("DB_File"));
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source={DbPath}");

        public DbSet<ExplosiveMonsterDamage> ExplosiveMonsterDamages { get; set; }
        public DbSet<Explosives> Explosives { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Monster> Monsters {  get; set; }
        public DbSet<MonsterDamage> MonsterDamages { get; set; }
        public DbSet<MonsterTip> MonsterTips { get; set; }
        public DbSet<OrbValue> OrbValues { get; set; }
        public DbSet<Upgrade> Upgrades { get; set; }
        public DbSet<Utility> Utilities { get; set; }
        public DbSet<Valuable> Valuables { get; set; }
        public DbSet<ValuableValue> ValuableValues { get; set; }
        public DbSet<Weapon> Weapons {  get; set; }

    }
}
