using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
	public class Student
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		public int Age { get; set; }

		[MaxLength(50)]
		public string Course { get; set; } = string.Empty;
	}
}
