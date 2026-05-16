using Microsoft.AspNetCore.Identity;
using Zealand_lokale_booking.Models;

namespace Zealand_lokale_booking.MockData
{
    public class UserMock
    {
        private static PasswordHasher<string> passwordHasher = new PasswordHasher<string>();

        // Roles
        private static Role studentRole = new Role(1, "Student");
        private static Role teacherRole = new Role(2, "Teacher");
        private static Role adminRole = new Role(3, "Admin");

        private static List<User> _users = new List<User>
        {
            new User(
                1,
                "Sona",
            "sad2@edu.zealand.dk",
                passwordHasher.HashPassword(null, "1234"),
                studentRole
            ),

            new User(
                2,
                "John",
                "john@zealand.dk",
                passwordHasher.HashPassword(null, "1234"),
                teacherRole
            ),

            new User(
                3,
                "Admin",
                "admin@gmail.com",
                passwordHasher.HashPassword(null, "admin"),
                adminRole
            )
        };

        public static List<User> GetMockUsers()
        {
            return _users;
        }
    }
}