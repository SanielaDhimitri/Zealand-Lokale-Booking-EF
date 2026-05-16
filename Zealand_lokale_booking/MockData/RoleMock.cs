using Zealand_lokale_booking.Models;

namespace Zealand_lokale_booking.MockData
{
    public class RoleMock
    {
        private static List<Role> _roles = new List<Role>
        {
            new Role(1, "Student"),
            new Role(2, "Teacher"),
            new Role(3, "Admin")
        };

        public static List<Role> GetMockRoles()
        {
            return _roles;
        }
    }
}