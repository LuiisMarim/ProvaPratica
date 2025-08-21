using Domain.Models;
using Domain.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> Add(CreateUserRequest request);
        Task<bool> Update(int id, UpdateUserRequest request);
        Task <User> GetById (int id);


    }
}
