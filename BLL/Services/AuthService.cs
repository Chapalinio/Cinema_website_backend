using AutoMapper;
using BLL.DTOs.User;
using BLL.Models;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services;

public class AuthService(UserManager<User> userManager, IMapper mapper, SignInManager<User> signInManager, JwtTokenService tokenService)
{
    public async Task<Result<UserDTO>> RegisterUserAsync(UserDTO user, string password)
    {
        var responce = new Result<UserDTO>();
        var result = await userManager.CreateAsync(mapper.Map<User>(user), password);

        if (result.Succeeded)
        {
            var createdUser = await userManager.FindByEmailAsync(user.Email);
            await userManager.AddToRoleAsync(createdUser, "User");
            responce.Succeed = true;
            responce.Data = mapper.Map<UserDTO>(createdUser);
            responce.Errors = [];
        }
        else
        {
            responce.Succeed = false;
            responce.Errors = result.Errors.Select(e => e.Description).ToList();
        }

        return responce;
    }

    public async Task<Result<LoginResponceDTO>> LoginAsync(UserLoginDTO user)
    {
        var responce = new Result<LoginResponceDTO>();

        var userToLogin = await userManager.FindByEmailAsync(user.Login);

        if (userToLogin == null)
        {
            userToLogin = await userManager.FindByNameAsync(user.Login);
        }

        if (userToLogin == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("Invalid login or password.");
        }
        else
        {
            var passwordCheck = await signInManager.CheckPasswordSignInAsync(userToLogin, user.Password, false);

            if (passwordCheck.Succeeded)
            {
                responce.Succeed = true;
                responce.Data = await tokenService.CreateTokenAsync(userToLogin, (await userManager.GetRolesAsync(userToLogin)).ToList());
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.Add("Invalid login or password.");
            }
        }

        return responce;
    }

    public async Task<Result<UserDTO>> GetUserByIdAsync(string id)
    {
        var responce = new Result<UserDTO>();
        var result = await userManager.FindByIdAsync(id);

        if (result == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("No user with such id.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<UserDTO>(result);
        }

        return responce;
    }
}
