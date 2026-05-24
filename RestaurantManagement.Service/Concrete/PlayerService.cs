using RestaurantManagement.Data.Abstract;
using RestaurantManagement.Data.Entities;
using RestaurantManagement.Service.Abstract;
using RestaurantManagement.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Service.Concrete
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;

        public PlayerService(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        public async Task AddFavoriteRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            await _playerRepository.AddFavoriteRestaurantsByPlayerAsync(playerId, restaurantIds);
        }

        public async Task AddMembershipRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            await _playerRepository.AddMembershipRestaurantsByPlayerAsync(playerId, restaurantIds);
        }

        public async Task AddPlayerAsync(Player player)
        {
            await _playerRepository.AddPlayerAsync(player);
        }

        public async Task<PlayerFavoriteRestaurants[]> GetPlayerFavoriteRestaurantsAsync(string playerName)
        {
            var players = await _playerRepository.SearchPlayersByFullNameAsync(playerName);

            var playerFavoriteRestaurants = new PlayerFavoriteRestaurants[players.Length];

            for (int i = 0; i < players.Length; i++)
            {
                playerFavoriteRestaurants[i] = new PlayerFavoriteRestaurants
                {
                    PlayerId = players[i].Id.ToString(),
                    PlayerName = players[i].Name,
                    FavoriteRestaurants = (players[i].FavoriteRestaurants is not null && players[i].FavoriteRestaurants!.Count > 0) ? 
                                          players[i].FavoriteRestaurants!.Select(r => r.Name).ToArray() : null
                };
            }

            return playerFavoriteRestaurants;
        }

        public async Task<PlayerRestaurantMembership[]> GetPlayerRestaurantMembershipsAsync(string playerName)
        {
            var players = await _playerRepository.SearchPlayersByFullNameAsync(playerName);

            var playerRestaurantMemberships = new PlayerRestaurantMembership[players.Length];

            for (int i = 0; i < players.Length; i++)
            {
                playerRestaurantMemberships[i] = new PlayerRestaurantMembership
                {
                    PlayerId = players[i].Id.ToString(),
                    PlayerName = players[i].Name,
                    MembershipRestaurants = (players[i].MembershipRestaurants is not null && players[i].MembershipRestaurants!.Count > 0) ? 
                                            players[i].MembershipRestaurants!.Select(r => r.Name).ToArray() : null
                };
            }

            return playerRestaurantMemberships;
        }

        public async Task<Player[]> SearchPlayersByFullNameAsync(string playerFirstName, string playerLastName)
        {
             return await _playerRepository.SearchPlayersByFullNameAsync(playerFirstName, playerLastName);
        }
    }
}
