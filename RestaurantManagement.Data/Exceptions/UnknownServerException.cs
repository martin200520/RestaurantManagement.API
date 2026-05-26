using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Data.Exception
{
    public class UnknownServerException : System.Exception
    {
        public UnknownServerException() { }

        public UnknownServerException(string message) 
            : base(message) { }

        public UnknownServerException(string message, System.Exception inner) 
            : base(message, inner) { }
    }
}
