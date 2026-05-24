using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Context
{
    public class RestaurantManagementDbContext : DbContext
    {
        public RestaurantManagementDbContext(DbContextOptions<RestaurantManagementDbContext> options) : base(options) { }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // the configuration is a bit big, because I did 2 many-many relationships between Restaurants and Players =>
            // => EF Core doing cascade delete => auto-deleting depending entities from join table after deleting "principal" entity
            modelBuilder.Entity<Player>()
                .HasMany(p => p.FavoriteRestaurants)
                .WithMany(r => r.LikedPlayers)
                .UsingEntity<Dictionary<string, object>>(
                    "PlayerFavoriteRestaurants",
                    r => r.HasOne<Restaurant>()
                          .WithMany()
                          .HasForeignKey("FavoriteRestaurantId")
                          .OnDelete(DeleteBehavior.NoAction),

                    l => l.HasOne<Player>()
                          .WithMany()
                          .HasForeignKey("PlayerId")
                          .OnDelete(DeleteBehavior.NoAction)
    );

            modelBuilder.Entity<Player>()
                .HasMany(p => p.MembershipRestaurants)
                .WithMany(r => r.MembershipPlayers)
                .UsingEntity<Dictionary<string, object>>(
                    "PlayerMembershipRestaurants",
                    r => r.HasOne<Restaurant>()
                          .WithMany()
                          .HasForeignKey("MembershipRestaurantId")
                          .OnDelete(DeleteBehavior.NoAction),

                    l => l.HasOne<Player>()
                          .WithMany()
                          .HasForeignKey("PlayerId")
                          .OnDelete(DeleteBehavior.NoAction)
    );

        }
    }
}
