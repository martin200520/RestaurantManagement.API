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
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        [Route("addRestaurant")]
        [HttpPost]
        public async Task<IActionResult> AddRestaurantAsync(AddRestaurantModel newRestaurant)
        {
            try
            {
                var restaurant = new Restaurant
                {
                    Name = newRestaurant.Name,
                    ContactNumber = newRestaurant.ContactNumber,
                    HoursOfOperation = newRestaurant.HoursOfOperation,
                    Address = new Address
                    {
                        StreetNumber = newRestaurant.Address.StreetNumber,
                        AddressLine1 = newRestaurant.Address.AddressLine1,
                        AddressLine2 = newRestaurant.Address.AddressLine2,
                        City = newRestaurant.Address.City,
                        State = newRestaurant.Address.State,
                        Postal = newRestaurant.Address.Postal,
                        Country = newRestaurant.Address.Country
                    }
                };

                await _restaurantService.AddRestaurantAsync(restaurant);
                return Ok("Restaurant added successfully.");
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

        [Route("searchRestaurantsByName")]
        [HttpGet]
        public async Task<IActionResult> SearchRestaurantsByNameAsync(string restaurantName)
        {
            try
            {
                var restaurants = await _restaurantService.SearchRestaurantsByNameAsync(restaurantName);
                return Ok(restaurants);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (RestaurantNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [Route("getRestaurantMembersOlderThan")]
        [HttpGet]
        public async Task<IActionResult> GetRestaurantMembersOlderThanAsync(string restaurantName, int age)
        {
            try
            {
                var restaurantMembers = await _restaurantService.GetRestaurantMembersOlderThanAsync(restaurantName, age);
                return Ok(restaurantMembers);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (RestaurantNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
