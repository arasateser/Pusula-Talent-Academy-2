namespace OgrenciOtomasyonSistemi.Backend.Models
{
    public class Teachers
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Branch { get; set; }

        //foreign key
        public string UserID { get; set; }
        public ApplicationUser User { get; set; }

        //navigation
        public ICollection<Course> Courses { get; set; }

    }
}
