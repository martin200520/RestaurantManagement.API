using RestaurantManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Abstract
{
    public interface IRestaurantRepository
    {
        Task AddRestaurantAsync(Restaurant restaurant);
        Task<Restaurant[]> SearchRestaurantsByNameAsync(string restaurantName, bool includeMembershipPlayers = false);
    }
}
