using AutoMapper;
using BLL.DTOs.User;
using BLL.Models;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services;

public class UserAccountService(UserManager<User> userManager, IMapper mapper)
{
    public async Task<Result<UserDTO>> GetUserProfileById(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        var responce = new Result<UserDTO>();

        if (user == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("User not found");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<UserDTO>(user);
        }

        return responce;
    }

    public async Task<Result> EditUserAccount(string userId, UserEditDTO userEditDto)
    {
        var responce = new Result();
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("User not found");
        }
        else
        {
            user.Name = userEditDto.Name;
            user.Surname = userEditDto.Surname;
            user.Age = userEditDto.Age;
            user.City = userEditDto.City;
            user.FavouriteGenre = userEditDto.FavouriteGenre;

            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.AddRange(result.Errors.Select(e => e.Description));
            }
        }

        return responce;
    }

    public async Task<Result> ChangePassword(ChangePasswordDTO changePasswordDto, string userId)
    {
        var responce = new Result();
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("User not found");
        }
        else
        {
            var result = await userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);

            if (result.Succeeded)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.AddRange(result.Errors.Select(e => e.Description));
            }
        }

        return responce;
    }

    //===============================================================
    //==========================ADMIN PANEL==========================
    //===============================================================

    public async Task<Result<List<UserDTO>>> GetAllUsers()
    {
        var responce = new Result<List<UserDTO>>();
        var users = userManager.Users.ToList();

        if (users == null || users.Count == 0)
        {
            responce.Succeed = false;
            responce.Errors.Add("No users found");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<List<UserDTO>>(users);
        }

        return responce;
    }

    public async Task<Result<UserDTO>> GetUserByEmailOrUsername(string login)
    {
        var responce = new Result<UserDTO>();
        var user = await userManager.FindByEmailAsync(login);

        if (user == null)
        {
            user = await userManager.FindByNameAsync(login);

            if (user == null)
            {
                responce.Succeed = false;
                responce.Errors.Add("User not found");
            }
            else
            {
                responce.Succeed = true;
                responce.Data = mapper.Map<UserDTO>(user);
            }
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<UserDTO>(user);
        }

        return responce;
    }

    public async Task<Result> AppointRole(string userId, string role)
    {
        var responce = new Result();
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("User not found");
        }
        else
        {
            var result = await userManager.AddToRoleAsync(user, role);

            if (result.Succeeded)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.AddRange(result.Errors.Select(e => e.Description));
            }
        }

        return responce;
    }

    public async Task<Result> RemoveRole(string userId, string role)
    {
        var responce = new Result();
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("User not found");
        }
        else
        {
            var result = await userManager.RemoveFromRoleAsync(user, role);

            if (result.Succeeded)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.AddRange(result.Errors.Select(e => e.Description));
            }
        }

        return responce;
    }
}