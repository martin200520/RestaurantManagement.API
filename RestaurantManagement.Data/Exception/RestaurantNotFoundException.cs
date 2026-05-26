using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Exception
{
    public class RestaurantNotFoundException : System.Exception
    {
        public RestaurantNotFoundException() { }

        public RestaurantNotFoundException(string message) 
            : base(message) { }

        public RestaurantNotFoundException(string message, System.Exception innerException) 
            : base(message, innerException) { }
    }
}
