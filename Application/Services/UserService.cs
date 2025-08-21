using Application.Interface;
using Domain.Models;
using Domain.Request;
using Infra.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Add(CreateUserRequest request) 
        {
            try
            {
                bool create = await _userRepository.Add(request);

                return create;
            }
            catch (Exception)
            {

                throw;
            }
        
        }

        public async Task<bool> Update(int id, UpdateUserRequest request)
        {
            try
            {
                bool update = await _userRepository.Update(id, request);
                
                return update;


            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<User> GetById(int id) 
        {
            try
            {
                return await _userRepository.GetById(id);
            }
            catch (Exception)
            {

                throw;
            }
        
        }

    }
}
