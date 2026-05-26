using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Exception
{
    public class PlayerNotFoundException : System.Exception
    {
        public PlayerNotFoundException() { }

        public PlayerNotFoundException(string message) 
            : base(message) { }

        public PlayerNotFoundException(string message, System.Exception innerException)
            : base(message, innerException) { }
    }
}
