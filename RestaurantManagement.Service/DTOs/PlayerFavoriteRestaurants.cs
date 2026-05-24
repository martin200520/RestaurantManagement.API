using RestaurantManagement.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Service.DTOs
{
    public class PlayerFavoriteRestaurants
    {
        public string PlayerId { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public string[]? FavoriteRestaurants { get; set; } 
    }
}
