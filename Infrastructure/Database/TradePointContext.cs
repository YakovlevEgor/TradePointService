using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Infrastructure.Database
{
    public class TradePointContext : DbContext
    {
        public DbSet<ИП> ИП { get; set; }
        public DbSet<ООО> ООО { get; set; }
        public DbSet<TradePoint> TradePoints { get; set; }
        public TradePointContext(DbContextOptions<TradePointContext> options) : base(options)
        {
            // Убрали EnsureCreated() - используем миграции
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=TradePointService;Username=TpUser;Password=Alternativa");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ALegalEntity>()
                .HasDiscriminator<string>("LegalEntityType")
                .HasValue<ИП>("ИП")
                .HasValue<ООО>("ООО");

            modelBuilder.Entity<ALegalEntity>(b =>
            {
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.Property(x => x.CreatedAt)
                            .ValueGeneratedOnAdd()
                            .HasDefaultValueSql("NOW()");
                b.Property(x => x.EditAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasDefaultValueSql("NOW()"); 
                b.HasIndex(x => x.Id).IsUnique();
                b.HasKey(x => x.Id);
            });

            modelBuilder.Entity<TradePoint>(b =>
            {
                b.Property(x => x.Id).ValueGeneratedOnAdd();
                b.Property(x => x.CreatedAt)
                    .ValueGeneratedOnAdd()
                    .HasColumnType("timestamp without time zone")
                    .HasDefaultValueSql("NOW()");
                b.Property(x => x.EditAt)
                    .ValueGeneratedOnAddOrUpdate()
                    .HasColumnType("timestamp without time zone")
                    .HasDefaultValueSql("NOW()");
            });
            modelBuilder.Entity<ИП>().HasData(
                new
                {
                    Id = Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f"),
                    INN = "333777222111",
                    LegalAddress = "Улица Пушкина дом Кукушкина",
                    Name = "ИП Пупкин"
                }
            );

            modelBuilder.Entity<TradePoint>().HasData(
                new
                {
                    Id = Guid.Parse("7a7cac43-47bc-4672-8037-6213b8f9fff7"),
                    Address = "Улица Пушкина дом Кукушкина офис 1"
                }
            );

            // Seed связи many-to-many через join-таблицу
            modelBuilder.Entity<ALegalEntity>()
                .HasMany(e => e.TradePoints)
                .WithMany(e => e.LegalEntities)
                .UsingEntity(j => j.HasData(
                    new { TradePointsId = Guid.Parse("7a7cac43-47bc-4672-8037-6213b8f9fff7"), LegalEntitiesId = Guid.Parse("0be51c33-cdf3-43cf-9d80-2e1cc9b0677f") }
                ));
        }
    }
}

