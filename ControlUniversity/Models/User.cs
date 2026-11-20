using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlUniversity.Models
{
    [Table("tb_user")]
    public class User
    {
        [Key]
        public int uid { get; set; }

        [Required, StringLength(50)]
        public string name { get; set; }

        [Required, StringLength(100)]
        public string password { get; set; }

        [StringLength(30)]
        public string tel { get; set; }

        [StringLength(100)]
        public string email { get; set; }

        [StringLength(200)]
        public string address { get; set; }

        public int? ProvinceID { get; set; }
        public int? CityID { get; set; }
        public int? DistrictID { get; set; }

        public double? Lng { get; set; }
        public double? Lat { get; set; }

        [ForeignKey("ProvinceID")]
        public virtual Province Province { get; set; }

        [ForeignKey("CityID")]
        public virtual City City { get; set; }

        [ForeignKey("DistrictID")]
        public virtual District District { get; set; }
    }
}
