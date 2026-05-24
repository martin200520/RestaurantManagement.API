namespace RestaurantManagement.Web.ViewModels
{
    public class AddRestaurantModel
    {
        public required string Name { get; set; }
        public required string ContactNumber { get; set; }
        public required string HoursOfOperation { get; set; }
        public required AddAddressModel Address { get; set; }
    }
}
