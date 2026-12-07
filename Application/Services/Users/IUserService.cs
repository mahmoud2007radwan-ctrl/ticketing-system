using Shared.Models.SharedModel;

using Shared.Models;

namespace Application.Services.Users
{
    public interface IUserService
    {

        List<UserEditViewModel> GetAll();
        UserEditViewModel? GetById(int id);
        UserEditViewModel? Authenticate(string email, string password);
        bool Create(UserCreateViewModel model);
        bool Update(UserEditViewModel model);
        bool Deactivate(int id);
        List<DDLModel> GetAllUsersDDL(int userId);

    }
}
