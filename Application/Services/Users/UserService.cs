using DAL.DB;
using DAL.Entities;

using Microsoft.AspNetCore.Identity;

using Shared.Models;
using Shared.Models.SharedModel;

namespace Application.Services.Users
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<UserEditViewModel> GetAll()
        {
            return _context.Users
                .OrderBy(u => u.FullName)
                .Select(u => new UserEditViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedDate = u.CreatedDate
                })
                .ToList();
        }

        public UserEditViewModel? GetById(int id)
        {
            return _context.Users
                .Where(u => u.Id == id)
                .Select(u => new UserEditViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedDate = u.CreatedDate
                })
                .FirstOrDefault();
        }

        public UserEditViewModel? Authenticate(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.IsActive);

            if (user == null)
            {
                return null;
            }

            var passwordHasher = new PasswordHasher<User>();
            var passwordResult = passwordHasher.VerifyHashedPassword(user, user.Passowrd, password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return Map(user);
        }

        public bool Create(UserCreateViewModel model)
        {
            if (_context.Users.Any(u => u.Email == model.Email))
            {
                return false;
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Role = model.Role,
                IsActive = model.IsActive,
                CreatedDate = DateTime.Now
            };

            var passwordHasher = new PasswordHasher<User>();
            user.Passowrd = passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            return true;
        }

        public bool Update(UserEditViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == model.Id);

            if (user == null || _context.Users.Any(u => u.Email == model.Email && u.Id != model.Id))
            {
                return false;
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var passwordHasher = new PasswordHasher<User>();
                user.Passowrd = passwordHasher.HashPassword(user, model.NewPassword);
            }

            _context.SaveChanges();

            return true;
        }

        public bool Deactivate(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return false;
            }

            user.IsActive = false;
            _context.SaveChanges();

            return true;
        }

        public List<DDLModel> GetAllUsersDDL(int userId)
        {
            return _context.Users
                .Where(u => u.Id != userId && u.IsActive)
                .OrderBy(u => u.FullName)
                .Select(u => new DDLModel
                {
                    Id = u.Id,
                    Name = u.FullName
                })
                .ToList();
        }

        private static UserEditViewModel Map(User user)
        {
            return new UserEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate
            };
        }
    }
}
