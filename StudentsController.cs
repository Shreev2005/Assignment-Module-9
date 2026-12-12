using Microsoft.AspNetCore.Mvc;
using StudentApi;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    private static readonly List<Student> Students = new()
    {
        new Student { Id = 1, Name = "Anbu", Department = "Computer Science" },
        new Student { Id = 2, Name = "Priya", Department = "Information Technology" }
    };

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        _logger.LogInformation("All students were requested.");
        return Ok(Students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        try
        {
            // Demonstration-only error route to show exception logging:
            // GET /api/students/9999?simulateError=true
            if (Request.Query.ContainsKey("simulateError"))
                throw new InvalidOperationException("Simulated unexpected lookup failure.");

            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning("Student lookup failed. StudentId: {StudentId}", id);
                return NotFound(new { message = $"Student with ID {id} was not found." });
            }

            _logger.LogInformation(
                "Student retrieved successfully. StudentId: {StudentId}, StudentName: {StudentName}",
                student.Id,
                student.Name);

            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while retrieving student. StudentId: {StudentId}", id);
            return StatusCode(500, new { message = "An unexpected server error occurred." });
        }
    }

    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        if (Students.Any(s => s.Id == student.Id))
        {
            _logger.LogWarning("Student creation rejected because ID already exists. StudentId: {StudentId}", student.Id);
            return Conflict(new { message = $"Student ID {student.Id} already exists." });
        }

        Students.Add(student);
        _logger.LogInformation("Student created. StudentId: {StudentId}", student.Id);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
        {
            _logger.LogWarning("Student deletion failed because record was not found. StudentId: {StudentId}", id);
            return NotFound(new { message = $"Student with ID {id} was not found." });
        }

        Students.Remove(student);
        _logger.LogInformation("Student deleted. StudentId: {StudentId}", id);
        return Ok(new { message = "Student deleted successfully." });
    }
}
