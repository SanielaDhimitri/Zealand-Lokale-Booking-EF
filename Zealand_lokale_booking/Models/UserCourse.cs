using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zealand_lokale_booking.Models
{
    public class UserCourse
    {

            [Key]
            public int UserCourseId { get; set; }

            [Required]
            public int UserId { get; set; }

            [Required]
            public int CourseId { get; set; }

            [ForeignKey("UserId")]
            public User? User { get; set; }

            [ForeignKey("CourseId")]
            public Course? Course { get; set; }

            public UserCourse()
            {
            }

            public UserCourse(int userCourseId, User user, Course course)
            {
                UserCourseId = userCourseId;

                User = user;
                UserId = user.UserId;

                Course = course;
                CourseId = course.CourseId;
            }
        }
    
}