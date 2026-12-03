using AutoMapper;
using BLL.DTOs.User;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.User;
using UI.Validators.User;

namespace UI.Controllers;

[Route("api/users")]
[ApiController]
public class UserController(AuthService authService, UserRegisterRequestValidator registerValidator, UserLoginRequestValidator loginValidator, IMapper mapper) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserResponce>> Register([FromBody] UserRegisterRequest user)
    {
        var validationResult = await registerValidator.ValidateAsync(user);

        if (validationResult.IsValid)
        {
            var responce = await authService.RegisterUserAsync(mapper.Map<UserDTO>(user), user.Password);

            if (responce.Succeed)
            {
                return Ok(mapper.Map<UserResponce>(responce.Data));
            }
            else
            {
                return BadRequest(responce.Errors);
            }
        }
        else
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponce>> Login([FromBody] UserLoginRequest req)
    {
        var validationResult = await loginValidator.ValidateAsync(req);

        if (validationResult.IsValid)
        {
            var responce = await authService.LoginAsync(mapper.Map<UserLoginDTO>(req));

            if (responce.Succeed)
            {
                return Ok(responce.Data);
            }
            else
            {
                return BadRequest(responce.Errors);
            }
        }
        else
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }
    }

    [Authorize]
    [HttpGet("get-profile/{id}")]
    public async Task<ActionResult<UserProfileResponce>> GetUserProfile([FromRoute] string id)
    {
        var responce = await authService.GetUserByIdAsync(id);

        if (responce.Succeed)
        {
            return Ok(mapper.Map<UserProfileResponce>(responce.Data));
        }
        else
        {
            return NotFound(responce.Errors);
        }
    }
}
