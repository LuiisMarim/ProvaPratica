using Application.Interface;
using Domain.Models;
using Domain.Request;
using Microsoft.AspNetCore.Mvc;

namespace ProvaPratica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id) 
        {
            try
            {
                var user = await _userService.GetById(id);
                return Ok(user);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost]
        public bool Post([FromBody] CreateUserRequest request)
        {
            try
            {
                _userService.Add(request);
                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
