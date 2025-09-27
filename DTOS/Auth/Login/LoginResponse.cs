using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOS.Auth.Login
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public string? Role { get; set; }
    }
}
