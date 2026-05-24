using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RestaurantManagement.Data.Entities
{
    public class Restaurant
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public Address Address { get; set; } = new();
        public string ContactNumber { get; set; } = string.Empty;
        public string HoursOfOperation { get; set; } = string.Empty;
        public List<Player>? LikedPlayers { get; set; } = new List<Player>();
        public List<Player>? MembershipPlayers { get; set; } = new List<Player>();
    }
}
