using RestaurantManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Abstract
{
    public interface IPlayerRepository
    {
        Task AddPlayerAsync(Player player);
        Task AddMembershipRestaurantsByPlayerAsync(string playerId, string[] restaurantIds);
        Task AddFavoriteRestaurantsByPlayerAsync(string playerId, string[] restaurantIds);
        Task<Player[]> SearchPlayersByFullNameAsync(string playerFirstName, string playerLastName);
        Task<Player[]> SearchPlayersByFullNameAsync(string playerName);
    }
}
