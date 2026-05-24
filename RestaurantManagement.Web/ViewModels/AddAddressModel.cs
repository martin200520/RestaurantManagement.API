namespace RestaurantManagement.Web.ViewModels
{
    public class AddAddressModel
    {
        public required string StreetNumber { get; set; }
        public required string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; } = string.Empty;
        public required string City { get; set; }
        public string? State { get; set; } = string.Empty;
        public string? Postal { get; set; } = string.Empty;
        public string? Country { get; set; } = string.Empty;
    }
}
