using RestaurantManagement.Data.Abstract;
using RestaurantManagement.Data.Entities;
using RestaurantManagement.Service.Abstract;
using RestaurantManagement.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Service.Concrete
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepository;

        public RestaurantService(IRestaurantRepository restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }

        public async Task AddRestaurantAsync(Restaurant restaurant)
        {
            await _restaurantRepository.AddRestaurantAsync(restaurant);
        }

        public async Task<RestaurantMembers[]> GetRestaurantMembersOlderThanAsync(string restaurantName, int age)
        {
            var restaurants = await _restaurantRepository.SearchRestaurantsByNameAsync(restaurantName, true);
            var restaurantMembers = new RestaurantMembers[restaurants.Length];

            for (int i = 0; i < restaurants.Length; i++)
            {
                restaurantMembers[i] = new RestaurantMembers
                {
                    RestaurantId = restaurants[i].Id.ToString(),
                    RestaurantName = restaurants[i].Name,
                    MemberCount = (restaurants[i].MembershipPlayers != null || restaurants[i].MembershipPlayers!.Count > 0) ? 
                                  restaurants[i].MembershipPlayers!.Where(p => DateTime.Now.Year - p.DOB.Year > age).Count() : 0,
                };
            }

            return restaurantMembers;
        }

        public async Task<Restaurant[]> SearchRestaurantsByNameAsync(string restaurantName)
        {
            return await _restaurantRepository.SearchRestaurantsByNameAsync(restaurantName);
        }
    }
}
