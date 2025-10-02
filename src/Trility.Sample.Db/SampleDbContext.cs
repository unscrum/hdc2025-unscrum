using System;
using Microsoft.EntityFrameworkCore;

namespace Trility.Sample.Db;

public class SampleDbContext(DbContextOptions<SampleDbContext> options) : DbContext(options)
{
    public virtual DbSet<Todo> Todos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable(nameof(Todo));

            entity.Property(e => e.Title)
                .HasMaxLength(512)
                .IsUnicode();
            
            entity.Property(e => e.Completed).
                HasColumnType("smalldatetime");

            entity.HasData(
                new Todo
                {
                    Id = new Guid("1302C86C-A592-4505-9207-4A683CE78EB8"),
                    Title = "Build the Slide Deck"
                },
                new Todo
                {
                    Id = new Guid("DF3AD80C-A94C-40D8-8C14-B9BECADEBAC7"),
                    Title = "Build the Build & Deploy Key Vaults"
                },
                new Todo
                {
                    Id = new Guid("D4AD2720-2492-4089-A7B9-CA517BDB3BD0"),
                    Title = "Build out OIDC Logins for Build & Deploy"
                },
                new Todo
                {
                    Id = new Guid("26875BEA-783A-4503-BFF5-08307521E2DD"),
                    Title = "Build Dev environment, SqlDb, Function, Storage, KeyVault"
                },
                new Todo
                {
                    Id = new Guid("71AB4F63-1529-4D8B-8918-F504F5E34A7D"),
                    Title = "Build Local Dev App Registration"
                },
                new Todo
                {
                    Id = new Guid("DD207A35-0D37-4C70-8E21-A5592FC3D26C"),
                    Title = "Write the application and db code"
                },
                new Todo
                {
                    Id = new Guid("ABEC0F6E-0D7D-48D5-BD7D-CA52FD861B6F"),
                    Title = "Build the Build CI Pipeline"
                },
                new Todo
                {
                    Id = new Guid("77F6C520-710F-4304-B2FC-AA24F2202CBA"),
                    Title = "Deploy to Dev with the CD pipeline"
                },
                new Todo
                {
                    Id = new Guid("F9EAE9A0-0278-47DF-A755-50EE56EA3FBF"),
                    Title = "Build QA environment, SqlDb, Function, Storage, KeyVault"
                },
                new Todo
                {
                    Id = new Guid("56E0E1BC-CDED-4208-9BAF-D1C9C63D6E87"),
                    Title = "Deploy to QA with the CD pipeline"
                },
                new Todo
                {
                    Id = new Guid("91609C6A-62E0-4F7A-B67E-06A216348BBC"),
                    Title = "Roll back QA"
                },
                new Todo
                {
                    Id = new Guid("F39D44DD-C175-4427-89C7-AD92CAB057F8"),
                    Title = "Finalize Deck"
                },
                new Todo
                {
                    Id = new Guid("61F58642-4AB5-4F71-B7EA-BBD1661A0815"),
                    Title = "Buy Ticket to HDC"
                },
                new Todo
                {
                    Id = new Guid("AE403638-68B0-472C-9C55-3967CD35ACCD"),
                    Title = "Present at  HDC"
                }
            );
        });
    }
}