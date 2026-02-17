using AutoMapper;
using assignment9.DTOs;
using assignment9.Models;
using assignment9.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace assignment9.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repo;
        private readonly IMapper _mapper;

        public StudentsController(IStudentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET
        [HttpGet]
        public ActionResult<IEnumerable<StudentDto>> GetStudents()
        {
            var students = _repo.GetAll();
            return Ok(_mapper.Map<IEnumerable<StudentDto>>(students));
        }

        // GET by ID
        [HttpGet("{id}")]
        public ActionResult<StudentDto> GetStudent(int id)
        {
            var student = _repo.GetById(id);
            if (student == null) return NotFound();
            return Ok(_mapper.Map<StudentDto>(student));
        }

        // POST
        [HttpPost]
        public ActionResult CreateStudent(CreateStudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            _repo.Add(student);
            return CreatedAtAction(nameof(GetStudent),
                new { id = student.Id }, student);
        }

        // PUT
        [HttpPut("{id}")]
        public ActionResult UpdateStudent(int id, CreateStudentDto dto)
        {
            var student = _repo.GetById(id);
            if (student == null) return NotFound();

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Course = dto.Course;

            _repo.Update(student);
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public ActionResult DeleteStudent(int id)
        {
            var student = _repo.GetById(id);
            if (student == null) return NotFound();

            _repo.Delete(student);
            return NoContent();
        }
    }
}
