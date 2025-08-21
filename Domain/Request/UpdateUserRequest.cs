using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Request
{
    public class UpdateUserRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
