using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using schoolz.Models;

namespace schoolz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Student : ControllerBase
    {
        private readonly StudentModel[] _studentModel =
        {
            new StudentModel { Id = "21912f36-45fc-465c-889a-0be0811766c6", FullName = "John Doe", Gender = 'M', Age = 20, Grade = "A" },
            new StudentModel { Id = "21912f36-45fc-465c-889a-0be0811766c7", FullName = "Jane Smith", Gender = 'F', Age = 22, Grade = "B" },
            new StudentModel { Id = "21912f36-45fc-465c-889a-0be0811766c8", FullName = "Michael Johnson", Gender = 'M', Age = 21, Grade = "C" }
        };

        [HttpGet]
        public async Task<ActionResult<StudentModel[]>> GetAllStudents()
        {
            return Ok(_studentModel);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentModel>> GetStudentById(string id)
        {
            var student = _studentModel.FirstOrDefault(s => s.Id.Equals(id));
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
    }
}
