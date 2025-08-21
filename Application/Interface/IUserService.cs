using Domain.Models;
using Domain.Request;
    

namespace Application.Interface
{
    public interface IUserService
    {
        Task<bool> Add(CreateUserRequest request);
        Task<bool> Update(int id, UpdateUserRequest request);

        Task<User> GetById (int id);

    }
}
