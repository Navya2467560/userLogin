using Microsoft.AspNetCore.Mvc;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class StudentsController : ControllerBase
	{
		private readonly AppDbContext _context;

		public StudentsController(AppDbContext context)
		{
			_context = context;
		}

		// GET: api/students
		[HttpGet]
		public IActionResult GetStudents()
		{
			return Ok(_context.Students.ToList());
		}

		// POST: api/students
		[HttpPost]
		public IActionResult AddStudent(Student student)
		{
			_context.Students.Add(student);
			_context.SaveChanges();
			return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student);
		}
	}
}
