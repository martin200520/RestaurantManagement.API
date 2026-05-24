using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RestaurantManagement.Data.Entities
{
    public class Address
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string StreetNumber { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? Postal { get; set; } = string.Empty;
        public string? Country { get; set; } = string.Empty;
    }
}
