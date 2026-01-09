using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class User
    {
        [Key]
        public int id { get; set; }

        [MaxLength(50)]
        public string name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string email { get; set; }
        [Required]
        [MaxLength(50)]
        public string password { get; set; }

		[Required]
        [MaxLength(20)] 
        public string role { get; set; } = "Student";
	}
}
