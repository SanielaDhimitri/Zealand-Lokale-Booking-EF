using Zealand_lokale_booking.EFDbContext;
using Zealand_lokale_booking.Models;
using Zealand_lokale_booking.Services.UserServ;
using Microsoft.AspNetCore.Identity;

namespace Zealand_lokale_booking.Services
{
    public class DataSeeder
    {
        private readonly UserDbContext _db;
        private readonly JsonFileService _json;

        public DataSeeder(UserDbContext db, JsonFileService json)
        {
            _db = db;
            _json = json;
        }

        public void Seed()
        {
            if (!_db.Roles.Any())
            {
                _db.Roles.AddRange(
      new Role { Name = "Student" },
      new Role { Name = "Teacher" },
      new Role { Name = "Admin" }
  );
                _db.SaveChanges();
            }

            if (_db.Users.Any())
                return;

            var usersFromJson = _json.GetAll();

            foreach (var user in usersFromJson)
            {
                user.Role = null;

                _db.Users.Add(new User
                {
                    Name = user.Name,
                    Email = user.Email,
                    Password = user.Password,
                    RoleId = user.RoleId
                });
            }

            _db.SaveChanges();
        }
    }
}