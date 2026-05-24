using RestaurantManagement.Data.Entities;
using RestaurantManagement.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace RestaurantManagement.Service.Abstract
{
    public interface IPlayerService
    {
        Task AddPlayerAsync(Player player);
        Task AddMembershipRestaurantsByPlayerAsync(string playerId, string[] restaurantIds);
        Task AddFavoriteRestaurantsByPlayerAsync(string playerId, string[] restaurantIds);
        Task<Player[]> SearchPlayersByFullNameAsync(string playerFirstName, string playerLastName);
        Task<PlayerRestaurantMembership[]> GetPlayerRestaurantMembershipsAsync(string playerName);
        Task<PlayerFavoriteRestaurants[]> GetPlayerFavoriteRestaurantsAsync(string playerName);
    }
}
