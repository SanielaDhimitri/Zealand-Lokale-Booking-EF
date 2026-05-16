using Zealand_lokale_booking.Models;

namespace Zealand_lokale_booking.MockData
{
    public class CourseMock
    {

        private static List<Course> _courses = new List<Course>
        {
            new Course(1, "Programming"),
            new Course(2, "Database"),
            new Course(3, "Web Development")
        };

        public static List<Course> GetMockCourses()
        {
            return _courses;
        }
    }
}