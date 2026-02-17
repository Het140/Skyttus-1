using assignment9.Models;

namespace assignment9.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> students = new()
        {
            new Student { Id = 1, Name = "Rahul", Age = 20, Course = "CS" },
            new Student { Id = 2, Name = "Anita", Age = 21, Course = "IT" }
        };

        public IEnumerable<Student> GetAll() => students;

        public Student? GetById(int id) =>
            students.FirstOrDefault(s => s.Id == id);

        public void Add(Student student)
        {
            student.Id = students.Max(s => s.Id) + 1;
            students.Add(student);
        }

        public void Update(Student student)
        {
            var index = students.FindIndex(s => s.Id == student.Id);
            students[index] = student;
        }

        public void Delete(Student student) => students.Remove(student);
    }
}
