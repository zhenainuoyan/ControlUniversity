using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlUniversity.Models
{
    [Table("Province")]
    public class Province
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ProvinceID { get; set; }

        [Required, StringLength(50)]
        public string ProvinceName { get; set; }

        public virtual ICollection<City> Cities { get; set; }
    }

    [Table("City")]
    public class City
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CityID { get; set; }

        [Required, StringLength(50)]
        public string CityName { get; set; }

        public int ProvinceID { get; set; }

        [ForeignKey("ProvinceID")]
        public virtual Province Province { get; set; }

        public virtual ICollection<District> Districts { get; set; }
    }

    [Table("District")]
    public class District
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DistrictID { get; set; }

        [Required, StringLength(50)]
        public string DistrictName { get; set; }

        public int CityID { get; set; }

        [ForeignKey("CityID")]
        public virtual City City { get; set; }
    }
}
