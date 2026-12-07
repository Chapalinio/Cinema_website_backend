using AutoMapper;
using BLL.DTOs.User;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.User;
using UI.Validators.User;

namespace UI.Controllers;

[Route("api/user-account")]
[ApiController]
public class UserAccountController(UserAccountService userAccountService, IMapper mapper, UserEditProfileRequestValidator editValidator) : ControllerBase
{
    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<UserResponce>> GetCurrentUserProfile()
    {
        var userProfile = await userAccountService.GetUserProfileById(User.FindFirst("sub").Value);
        if (userProfile.Succeed)
        {
            return Ok(mapper.Map<UserResponce>(userProfile.Data));

        }
        else
        {
            return NotFound(userProfile.Errors);
        }
    }

    [HttpPut("edit-profile")]
    [Authorize]
    public async Task<IActionResult> EditUserProfile([FromBody] UserEditProfileRequest req)
    {
        var validationResult = editValidator.Validate(req);

        if (validationResult.IsValid)
        {
            var editResult = await userAccountService.EditUserAccount(User.FindFirst("sub").Value, mapper.Map<UserEditDTO>(req));

            if (editResult.Succeed)
            {
                return Ok();
            }
            else
            {
                return BadRequest(editResult.Errors);
            }
        }
        else
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }
    }

    [HttpPut("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest req)
    {
        var validationResult = new UserChangePasswordRequestValidator().Validate(req);

        if (validationResult.IsValid)
        {
            var changePasswordResult = await userAccountService.ChangePassword(mapper.Map<ChangePasswordDTO>(req), User.FindFirst("sub")?.Value);

            if (changePasswordResult.Succeed)
            {
                return Ok();
            }
            else
            {
                return BadRequest(changePasswordResult.Errors);
            }
        }
        else
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }
    }

    //==========================Admin Endpoints==========================
    [HttpGet("get-all-users")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserResponce>>> GetAllUsers()
    {
        var usersResult = await userAccountService.GetAllUsers();

        if (usersResult.Succeed)
        {
            return Ok(mapper.Map<List<UserResponce>>(usersResult.Data));
        }
        else
        {
            return NotFound(usersResult.Errors);
        }
    }

    [HttpGet("get-user-by-name-or-email/{login}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserResponce>> GetUserByNameOrEmail([FromRoute] string login)
    {
        var userResult = await userAccountService.GetUserByEmailOrUsername(login);

        if (userResult.Succeed)
        {
            return Ok(mapper.Map<UserResponce>(userResult.Data));
        }
        else
        {
            return NotFound(userResult.Errors);
        }
    }

    [HttpGet("get-user-by-id/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserResponce>> GetUserById([FromRoute] string id)
    {
        var userResult = await userAccountService.GetUserProfileById(id);

        if (userResult.Succeed)
        {
            return Ok(mapper.Map<UserResponce>(userResult.Data));
        }
        else
        {
            return NotFound(userResult.Errors);
        }
    }

    [HttpPut("appoint-role/{userId}/{role}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AppointRole([FromRoute] string userId, [FromRoute] string role)
    {
        var result = await userAccountService.AppointRole(userId, role);

        if (result.Succeed)
        {
            return Ok();
        }
        else
        {
            return BadRequest(result.Errors);
        }
    }

    [HttpPut("remove-role/{userId}/{role}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveRole([FromRoute] string userId, [FromRoute] string role)
    {
        var result = await userAccountService.RemoveRole(userId, role);

        if (result.Succeed)
        {
            return Ok();
        }
        else
        {
            return BadRequest(result.Errors);
        }
    }
}
