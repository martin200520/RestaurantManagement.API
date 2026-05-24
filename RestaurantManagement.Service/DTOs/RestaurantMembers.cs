using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Service.DTOs
{
    public class RestaurantMembers
    {
        public string RestaurantId { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
        public int MemberCount { get; set; }
    }
}
