using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace RestaurantManagement.Data.Entities
{
    public class Player
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public Address PrimaryAddress { get; set; } = new Address();
        public Address? AlternateAddress { get; set; }
        public Address? OfficeAddress { get; set; }
        public string? MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? DriversLicense { get; set; } = string.Empty;
        public string? Passport { get; set; } = string.Empty;
        public List<Restaurant>? FavoriteRestaurants { get; set; } = new List<Restaurant>();
        public List<Restaurant>? MembershipRestaurants { get; set; } = new List<Restaurant>();
    }
}
