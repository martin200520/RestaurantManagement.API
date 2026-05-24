using RestaurantManagement.Data.Entities;
using RestaurantManagement.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Service.Abstract
{
    public interface IRestaurantService
    {
        Task AddRestaurantAsync(Restaurant restaurant);
        Task<Restaurant[]> SearchRestaurantsByNameAsync(string restaurantName);
        Task<RestaurantMembers[]> GetRestaurantMembersOlderThanAsync(string restaurantName, int age); 
    }
}
