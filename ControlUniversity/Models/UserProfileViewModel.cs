namespace ControlUniversity.Models
{
    public class UserProfileViewModel
    {
        public int Uid { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Tel { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int? ProvinceID { get; set; }
        public int? CityID { get; set; }
        public int? DistrictID { get; set; }
        public double? Lng { get; set; }
        public double? Lat { get; set; }
        public string LoginTime { get; set; }
    }

    public class EditAddressViewModel
    {
        public int Uid { get; set; }
        public string Username { get; set; }
        public string Tel { get; set; }
        public string Address { get; set; }
        public int? ProvinceID { get; set; }
        public int? CityID { get; set; }
        public int? DistrictID { get; set; }
        public string DefaultProvince { get; set; }
        public string DefaultCity { get; set; }
        public string DefaultDistrict { get; set; }
        public string DefaultStreet { get; set; }
    }
}
