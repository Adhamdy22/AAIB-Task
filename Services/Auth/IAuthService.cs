
using DTOS.Auth.Login;
using DTOS.Auth.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Auth
{
    public interface IAuthService
    {
        public Task<LoginResponse> Login(LoginDTO loginDTO);

        public Task<RegisterResponse> Register(RegisterDTO registerDTO);

        public Task<bool> Logout();
    }
}
