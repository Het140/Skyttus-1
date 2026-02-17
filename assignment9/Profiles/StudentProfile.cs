using AutoMapper;
using assignment9.Models;
using assignment9.DTOs;

namespace assignment9.Profiles
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentDto>();
            CreateMap<CreateStudentDto, Student>();
        }
    }
}
