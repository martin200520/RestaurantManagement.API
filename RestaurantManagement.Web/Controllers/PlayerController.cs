using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Data.Entities;
using RestaurantManagement.Data.Exception;
using RestaurantManagement.Service.Abstract;
using RestaurantManagement.Web.ViewModels;

namespace RestaurantManagement.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayerController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        [Route("addPlayer")]
        [HttpPost]
        public async Task<IActionResult> AddPlayerAsync(AddPlayerModel newPlayer)
        {
            try
            {
                var player = new Player
                {
                    Name = newPlayer.Name,
                    DOB = newPlayer.DOB,

                    PrimaryAddress = new Address
                    {
                        StreetNumber = newPlayer.PrimaryAddress.StreetNumber,
                        AddressLine1 = newPlayer.PrimaryAddress.AddressLine1,
                        AddressLine2 = newPlayer.PrimaryAddress.AddressLine2 ?? null,
                        City = newPlayer.PrimaryAddress.City,
                        State = newPlayer.PrimaryAddress.State ?? null,
                        Postal = newPlayer.PrimaryAddress.Postal ?? null,
                        Country = newPlayer.PrimaryAddress.Country ?? null
                    },

                    AlternateAddress = newPlayer.AlternateAddress != null ? new Address
                    {
                        StreetNumber = newPlayer.AlternateAddress.StreetNumber,
                        AddressLine1 = newPlayer.AlternateAddress.AddressLine1,
                        AddressLine2 = newPlayer.AlternateAddress.AddressLine2 ?? null,
                        City = newPlayer.AlternateAddress.City,
                        State = newPlayer.AlternateAddress.State ?? null,
                        Postal = newPlayer.AlternateAddress.Postal ?? null,
                        Country = newPlayer.AlternateAddress.Country ?? null
                    } : null,

                    OfficeAddress = newPlayer.OfficeAddress != null ? new Address
                    {
                        StreetNumber = newPlayer.OfficeAddress.StreetNumber,
                        AddressLine1 = newPlayer.OfficeAddress.AddressLine1,
                        AddressLine2 = newPlayer.OfficeAddress.AddressLine2 ?? null,
                        City = newPlayer.OfficeAddress.City,
                        State = newPlayer.OfficeAddress.State ?? null,
                        Postal = newPlayer.OfficeAddress.Postal ?? null,
                        Country = newPlayer.OfficeAddress.Country ?? null
                    } : null,

                    MobileNumber = newPlayer.MobileNumber ?? null,
                    Email = newPlayer.Email ?? null,
                    DriversLicense = newPlayer.DriversLicense ?? null,
                    Passport = newPlayer.Passport ?? null
                };

                await _playerService.AddPlayerAsync(player);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnknownServerException ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Route("addMembershipRestaurantsByPlayer")]
        [HttpPost]
        public async Task<IActionResult> AddMembershipRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            try
            {
                await _playerService.AddMembershipRestaurantsByPlayerAsync(playerId, restaurantIds);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (RestaurantNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Route("addFavoriteRestaurantsByPlayer")]
        [HttpPost]
        public async Task<IActionResult> AddFavoriteRestaurantsByPlayerAsync(string playerId, string[] restaurantIds)
        {
            try
            {
                await _playerService.AddFavoriteRestaurantsByPlayerAsync(playerId, restaurantIds);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (RestaurantNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Route("searchPlayersByFullNameAsync")]
        [HttpGet]
        public async Task<IActionResult> SearchPlayersByFullNameAsync(string playerFirstName, string playerLastName)
        {
            try
            {
                var players = await _playerService.SearchPlayersByFullNameAsync(playerFirstName, playerLastName);
                return Ok(players);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Route("getPlayerFavoriteRestaurants")]
        [HttpGet]
        public async Task<IActionResult> GetPlayerFavoriteRestaurantsAsync(string playerName)
        {
            try
            {
                var playerFavoriteRestaurants = await _playerService.GetPlayerFavoriteRestaurantsAsync(playerName);
                return Ok(playerFavoriteRestaurants);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Route("getPlayerRestaurantMemberships")]
        [HttpGet]
        public async Task<IActionResult> GetPlayerRestaurantMembershipsAsync(string playerName)
        {
            try
            {
                var playerRestaurantMemberships = await _playerService.GetPlayerRestaurantMembershipsAsync(playerName);
                return Ok(playerRestaurantMemberships);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (PlayerNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}