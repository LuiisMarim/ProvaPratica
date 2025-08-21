using Domain.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Interfaces
{
    public interface IClientRepository
    {
        Task<int> Add(CreateClientRequest request);
        Task<bool> Update(int id, UpdateClientRequest request);
    }
}
