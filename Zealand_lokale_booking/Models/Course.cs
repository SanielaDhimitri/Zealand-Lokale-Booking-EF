using System.ComponentModel.DataAnnotations;

namespace Zealand_lokale_booking.Models
{
    public class Course
    {

        [Key]
        public int CourseId { get; set; }

        [Required]
        public string CourseName { get; set; } = "";

        public List<UserCourse> UserCourses { get; set; } = new();

        public Course()
        {
        }

        public Course(int courseId, string courseName)
        {
            CourseId = courseId;
            CourseName = courseName;
        }
    }
}