using Zealand_lokale_booking.Models;

namespace Zealand_lokale_booking.MockData
{
    public class UserCourseMock
    {

        private static List<User> users = UserMock.GetMockUsers();
        private static List<Course> courses = CourseMock.GetMockCourses();

        private static List<UserCourse> _userCourses = new List<UserCourse>
        {
            new UserCourse
            {
                UserCourseId = 1,
                UserId = users[0].UserId,
                User = users[0],

                CourseId = courses[0].CourseId,
                Course = courses[0]
            },

            new UserCourse
            {
                UserCourseId = 2,
                UserId = users[1].UserId,
                User = users[1],

                CourseId = courses[1].CourseId,
                Course = courses[1]
            }
        };

        public static List<UserCourse> GetMockUserCourses()
        {
            return _userCourses;
        }
    }
}