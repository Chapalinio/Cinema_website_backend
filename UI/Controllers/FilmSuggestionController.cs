using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.FilmSuggestion;
using UI.Validators.FilmSuggestion;

namespace UI.Controllers;

[Route("api/film-suggestions")]
[ApiController]
public class FilmSuggestionController(FilmSuggestionService filmSuggestionService, IMapper mapper, FilmSuggestionCreateRequestValidator createValidator) : ControllerBase
{
    [HttpPost("add")]
    [Authorize]
    public async Task<IActionResult> AddSuggestion([FromBody] FilmSuggestionCreateRequest suggestion)
    {
        var validationResult = createValidator.Validate(suggestion);
        if (validationResult.IsValid)
        {
            suggestion.UserId = User.FindFirst("sub")?.Value;
            var addingResult = await filmSuggestionService.AddSuggestion(mapper.Map<FilmSuggestionDTO>(suggestion));
            if (addingResult.Succeed)
            {
                return Ok();

            }
            else
            {
                return BadRequest(addingResult.Errors);
            }
        }
        else
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }
    }

    [HttpGet("get-all-by-user-id/{id}")]
    [Authorize]
    public async Task<ActionResult<List<FilmSuggestionResponce>>> GetAllByUserId([FromRoute] string id)
    {
        var result = await filmSuggestionService.GetAllByUserIdAsync(id);
        if (result.Succeed)
        {
            return Ok(mapper.Map<List<FilmSuggestionResponce>>(result.Data));
        }
        else
        {
            return NotFound(result.Errors);
        }
    }

    [HttpGet("get-all")]
    [Authorize(Roles = "Admin, Manager")]
    public async Task<ActionResult<List<FilmSuggestionResponce>>> GetAll()
    {
        var result = await filmSuggestionService.GetAllAsync();
        if (result.Succeed)
        {
            return Ok(mapper.Map<List<FilmSuggestionResponce>>(result.Data));
        }
        else
        {
            return NotFound(result.Errors);
        }
    }

    [HttpPut("change-status")]
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> ChangeStatus([FromQuery] int id, [FromQuery] string status)
    {
        var result = await filmSuggestionService.ChangeStatusAsync(id, status);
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
