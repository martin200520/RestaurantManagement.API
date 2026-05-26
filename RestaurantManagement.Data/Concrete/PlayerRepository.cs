using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data.Abstract;
using RestaurantManagement.Data.Context;
using RestaurantManagement.Data.Entities;
using RestaurantManagement.Data.Exception;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Concrete
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly RestaurantManagementDbContext _context;    

        public PlayerRepository(RestaurantManagementDbContext context)
        {
            _context = context;
        }

        public async Task AddPlayerAsync(Player player)
        {
            if (player == null)
            {
                throw new ArgumentException("Cannot add a null player.");
            }
            
            if (string.IsNullOrWhiteSpace(player.Name))
            {
                throw new ArgumentException("Player name cannot be null or empty.");
            }

            if (player.PrimaryAddress == null)
            {
                throw new ArgumentException("Player primary address cannot be null.");
            }

            try
            {
                await _context.Players.AddAsync(player);
                await _context.Addresses.AddAsync(player.PrimaryAddress);
                
                if (player.AlternateAddress != null)
                {
                    await _context.Addresses.AddAsync(player.AlternateAddress);
                }

                if (player.OfficeAddress != null)
                {
                    await _context.Addresses.AddAsync(player.OfficeAddress);
                }

                await _context.SaveChangesAsync();
            }
            catch (System.Exception ex)
            {
                throw new UnknownServerException($"An error occurred while trying to add the player: {ex.Message}");
            }
        }

        public async Task AddMembershipRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            if (string.IsNullOrWhiteSpace(playerId))
            {
                throw new ArgumentException("Player ID cannot be null or empty.");
            }
            
            if (await _context.Players.AnyAsync(p => p.Id.ToString() == playerId) == false)
            {
                throw new PlayerNotFoundException("Player not found.");
            }

            foreach (var restaurantId in restaurantIds)
            {
                if (await _context.Restaurants.AnyAsync(r => r.Id.ToString() == restaurantId) == false)
                {
                    throw new RestaurantNotFoundException("Restaurant not found.");
                }
            }

            var player = await _context.Players.FirstAsync(p => p.Id.ToString() == playerId);
            player.MembershipRestaurants = await _context.Restaurants.Where(r => restaurantIds.Contains(r.Id.ToString())).ToListAsync();
            await _context.SaveChangesAsync();
        }

        public async Task AddFavoriteRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            if (string.IsNullOrWhiteSpace(playerId))
            {
                throw new ArgumentException("Player ID cannot be null or empty.");
            }

            if (await _context.Players.AnyAsync(p => p.Id.ToString() == playerId) == false)
            {
                throw new PlayerNotFoundException("Player not found.");
            }

            foreach (var restaurantId in restaurantIds)
            {
                if (await _context.Restaurants.AnyAsync(r => r.Id.ToString() == restaurantId) == false)
                {
                    throw new RestaurantNotFoundException("Restaurant not found.");
                }
            }

            var player = await _context.Players.FirstAsync(p => p.Id.ToString() == playerId);
            player.FavoriteRestaurants = await _context.Restaurants.Where(r => restaurantIds.Contains(r.Id.ToString())).ToListAsync();
            await _context.SaveChangesAsync();
        }

        public async Task<Player[]> SearchPlayersByFullNameAsync(string playerFirstName, string playerLastName)
        {
            if (string.IsNullOrWhiteSpace(playerFirstName) && string.IsNullOrWhiteSpace(playerLastName))
            {
                throw new ArgumentException("FirstName and LastName cannot be null or empty at the same time.");
            }

            if ((await _context.Players.AnyAsync(p => p.Name.ToLower().Contains(playerFirstName.ToLower())) == false) &&
                (await _context.Players.AnyAsync(p => p.Name.ToLower().Contains(playerLastName.ToLower())) == false))
            {
                throw new PlayerNotFoundException($"No players found with {playerFirstName} First or {playerLastName} Last name.");
            }

            var players = await _context.Players
                .Where(p => p.Name.ToLower().Contains(playerFirstName.ToLower()) ||
                            p.Name.ToLower().Contains(playerLastName.ToLower()))
                .ToArrayAsync();

            return players;
        }

        public async Task<Player[]> SearchPlayersByFullNameAsync(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
            {
                throw new ArgumentException("Player name cannot be null or empty.");
            }

            if (await _context.Players.AnyAsync(p => p.Name.ToLower() == playerName.ToLower()) == false)
            {
                throw new PlayerNotFoundException($"No players found with {playerName} name.");
            }

            var players = await _context.Players.Where(p => p.Name.ToLower() == playerName.ToLower())
                .Include(p => p.FavoriteRestaurants)
                .Include(p => p.MembershipRestaurants)
                .ToArrayAsync();

            return players;
        }
    }
}
