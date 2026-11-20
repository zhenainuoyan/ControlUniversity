using System.ComponentModel.DataAnnotations;

namespace ControlUniversity.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "请输入登录账号")]
        [Display(Name = "登录账号")]
        public string Username { get; set; }

        [Required(ErrorMessage = "请输入登录密码")]
        [DataType(DataType.Password)]
        [Display(Name = "登录密码")]
        public string Password { get; set; }

        [Required(ErrorMessage = "请再次输入密码")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        [Display(Name = "确认密码")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "真实姓名")]
        public string RealName { get; set; }

        [Display(Name = "联系电话")]
        public string Tel { get; set; }

        [Display(Name = "电子邮箱")]
        public string Email { get; set; }

        [Display(Name = "联系地址")]
        public string Address { get; set; }

        [Display(Name = "省份代码")]
        public int? ProvinceID { get; set; }

        [Display(Name = "城市代码")]
        public int? CityID { get; set; }

        [Display(Name = "区县代码")]
        public int? DistrictID { get; set; }
    }
}
