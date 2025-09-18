using System.Diagnostics;

namespace OgrenciOtomasyonSistemi.Backend.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        //foreign
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        //navigation
        public ICollection<CourseStudent> CourseStudents { get; set; }
        public ICollection<Grade> Grades { get; set; }
        public ICollection<Attendance> Attendances { get; set; }
    }
}
