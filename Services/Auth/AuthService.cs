using Azure;
using DTOS.Auth;
using DTOS.Auth.Login;
using DTOS.Auth.Register;
using Microsoft.AspNetCore.Identity;
using Models;
using Repos.repos.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Auth
{
    public class AuthService : IAuthService
    {

        private readonly IAuthRepo _authRepo;

        private readonly SignInManager<User> _signInManager;

        private readonly UserManager<User> _userManager;

        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthService(IAuthRepo authRepo, SignInManager<User> signInManager, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _authRepo = authRepo;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<LoginResponse> Login(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByNameAsync(loginDTO.UserName);

            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    ErrorMessage = "User not found."
                };
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                loginDTO.Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);
                return new LoginResponse
                {
                    Success = true,
                    Role = roles.FirstOrDefault()
                };
            }

            if (result.IsLockedOut)
            {
                return new LoginResponse
                {
                    Success = false,
                    ErrorMessage = "Account locked due to multiple failed attempts."
                };
            }

            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "Invalid credentials."
            };
        }

        public async Task<bool> Logout()
        {
            await _signInManager.SignOutAsync();
            return true;
        }

        public async Task<RegisterResponse> Register(RegisterDTO registerDTO)
        {
            if (registerDTO == null)
            {
                return new RegisterResponse
                {
                    Success = false,
                    ErrorMessage = "Data Not Filled"
                };
            }

            var userexists = await _userManager.FindByNameAsync(registerDTO.UserName);

            if (userexists != null)
            {
                return new RegisterResponse
                {
                    Success = false,
                    ErrorMessage = "The User Name Is Exists Choose another UserName"
                };
            }

            if (registerDTO.Password != registerDTO.ConfirmPassword)
            {
                return new RegisterResponse
                {
                    Success = false,
                    ErrorMessage = "The Password Not Equal Confirm Password"
                };
            }

            var user = new User()
            {
                UserName = registerDTO.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);

            if (result.Succeeded)
            {
                var roleExist = await _roleManager.RoleExistsAsync("Admin");

                if (roleExist)
                {
                    try
                    {
                       
                        await _roleManager.CreateAsync(new IdentityRole("Admin"));
                        await _userManager.AddToRoleAsync(user, "Admin");

                        return new RegisterResponse
                        {
                            Success = true,
                            ErrorMessage = "Account Created Successfully"
                        };
                    }
                    catch
                    {
                        return new RegisterResponse
                        {
                            Success = false,
                            ErrorMessage = "Account Not Created"
                        };
                    }
                }

                return new RegisterResponse
                {
                    Success = false,
                    ErrorMessage = "Role Not Exist"
                };
            }

            return new RegisterResponse
            {
                Success = false,
                ErrorMessage = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }
    }
}
