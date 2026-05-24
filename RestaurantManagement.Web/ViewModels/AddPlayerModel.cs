using RestaurantManagement.Data.Entities;

namespace RestaurantManagement.Web.ViewModels
{
    public class AddPlayerModel
    {
        public required string Name { get; set; }
        public required DateTime DOB { get; set; }
        public required AddAddressModel PrimaryAddress { get; set; }
        public AddAddressModel? AlternateAddress { get; set; }
        public AddAddressModel? OfficeAddress { get; set; }
        public string? MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? DriversLicense { get; set; } = string.Empty;
        public string? Passport { get; set; } = string.Empty;
    }
}
