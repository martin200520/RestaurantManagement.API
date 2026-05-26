using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data.Abstract;
using RestaurantManagement.Data.Context;
using RestaurantManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Concrete
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly RestaurantManagementDbContext _context;

        public RestaurantRepository(RestaurantManagementDbContext context)
        {
            _context = context;
        }

        public async Task AddRestaurantAsync(Restaurant restaurant)
        {
            if (restaurant == null)
            {
                throw new ArgumentNullException("Cannot add a null restaurant.");
            }

            if (restaurant.Address == null)
            {
                throw new ArgumentNullException("Restaurant address cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(restaurant.Name))
            {
                throw new ArgumentNullException("Restaurant name cannot be null or empty.");
            }

            try
            {
                await _context.Restaurants.AddAsync(restaurant);
                await _context.Addresses.AddAsync(restaurant.Address);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An error occurred while adding the restaurant: {ex.Message}");
            }
        }

        public async Task<Restaurant[]> SearchRestaurantsByNameAsync(string restaurantName, bool includeMembershipPlayers = false)
        {
            if (string.IsNullOrWhiteSpace(restaurantName))
            {
                throw new ArgumentException("Restaurant name cannot be null or empty.");
            }

            if (await _context.Restaurants.AnyAsync(r => r.Name.ToLower() == restaurantName.ToLower()) == false)
            {
                throw new InvalidOperationException($"No restaurant found with name {restaurantName}.");
            }

            if (includeMembershipPlayers)
            {
                return await _context.Restaurants.Where(r => r.Name.ToLower() == restaurantName.ToLower())
                                .Include(r => r.MembershipPlayers).ToArrayAsync(); 
            }
            else
            {
                return await _context.Restaurants.Where(r => r.Name.ToLower() == restaurantName.ToLower()).ToArrayAsync();
            }
        }
    }
}
