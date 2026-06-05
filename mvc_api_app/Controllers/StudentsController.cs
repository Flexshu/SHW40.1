using Microsoft.AspNetCore.Mvc;

namespace mvc_api_app.Controllers
{

    /*
     1. Створити Сервіс Студентів, який буде відповідати за зберігання та обробку даних про студентів. Реалізувати інтерфейс для цього сервісу та створити його реалізацію. Додати сервіс до Dependency Injection контейнера в Program.cs.

     2. Створити самостійно API для роботи з даними про студентів. Реалізувати CRUD операції (створення, читання, оновлення, видалення) для студентів. Використовувати Entity Framework Core для взаємодії з базою даних. Забезпечити валідацію даних та обробку помилок.
     */

    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : Controller
    {
        private readonly IStudentsService _studentService;
        public StudentsController(IStudentsService studentService)
        {
            _studentService = studentService;
        }
        // GET: api/<StudentsController>
        [HttpGet]
        public IEnumerable<Student> Get()
        {
            return _studentService.GetAllStudents();
        }

        // GET api/<StudentsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = _studentService.GetStudentById(id);
            return Json(student);
        }

        // POST api/<StudentsController>
        [HttpPost]
        public IActionResult Post([FromBody] Student student)
        {
            if (student != null)
            {
                _studentService.CreateStudent(student);
                return Ok(student);
            }
            return BadRequest(new { status="Error" });
        }

        // PUT api/<StudentsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Student student)
        {
            if (student != null)
            {
                return Json(_studentService.UpdateStudent(id, student));
            }
            return BadRequest(new { status = "Error" });
        }

        // DELETE api/<StudentsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _studentService.DeleteStudent(id);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest(new { status = "Error" });
        }
    }
}
