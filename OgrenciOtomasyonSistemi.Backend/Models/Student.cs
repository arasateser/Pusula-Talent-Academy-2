namespace OgrenciOtomasyonSistemi.Backend.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //foreign key

        public int UserId { get; set; }
        public ApplicationUser User { get; set; }

        //navigation
        public ICollection<CourseStudent> CourseStudents { get; set; }
        public ICollection<Grade> Grades { get; set; }
        public ICollection<Attendance> Attendance { get; set; }
    }
}
