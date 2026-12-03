using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.FilmSession;
using UI.Validators.FilmSession;

namespace UI.Controllers
{
    [Route("api/sessions")]
    [ApiController]
    public class FilmSessionController(FilmSessionService filmSessionService, IMapper mapper, FilmSessionUpdateRequestValidator filmSessionUpdateValidator, FilmSessionCreateRequestValidator filmSessionCreateValidator) : ControllerBase
    {
        [HttpPost("add-session")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> AddSessionAsync([FromBody] FilmSessionCreateRequest req)
        {
            var validationResult = await filmSessionCreateValidator.ValidateAsync(req);

            if (validationResult.IsValid)
            {
                var serviceResult = await filmSessionService.AddSessionAsync(mapper.Map<FilmSessionDTO>(req));

                if (serviceResult.Succeed)
                {
                    return Created();
                }
                else
                {
                    return BadRequest(serviceResult.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }
        }

        [HttpPut("edit/{id:int}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> EditSessionAsync([FromRoute] int id, [FromBody] FilmSessionUpdateRequest req)
        {
            var validationResult = await filmSessionUpdateValidator.ValidateAsync(req);

            if (validationResult.IsValid)
            {
                var serviceResult = await filmSessionService.EditSessionAsync(id, mapper.Map<FilmSessionDTO>(req));

                if (serviceResult.Succeed)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest(serviceResult.Errors);
                }
            }
            else
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }
        }

        [HttpDelete("remove/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveSessionAsync([FromRoute] int id)
        {
            var result = await filmSessionService.RemoveSessionAsync(id);
            if (result.Succeed)
            {
                return Ok();
            }
            else
            {
                return NotFound(result.Errors);
            }
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<ActionResult<List<FilmSessionResponce>>> GetAllSessionsAsync()
        {
            var result = await filmSessionService.GetAllSessionsAsync();

            if (result.Succeed)
            {
                return Ok(mapper.Map<List<FilmSessionResponce>>(result.Data));
            }
            else
            {
                return NotFound(result.Errors);
            }
        }
    }
}
