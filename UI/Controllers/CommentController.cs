using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.Comment;
using UI.Validators.Comment;

namespace UI.Controllers;

[Route("api/comments")]
[ApiController]
[Authorize]
public class CommentController(CommentService commentService, CommentCreateValidator commentCreateValidator, IMapper mapper) : ControllerBase
{
    [HttpGet("by-film-title/{title}")]
    public async Task<ActionResult<List<CommentResponse>>> GetCommentsByFilmTitleAsync([FromRoute] string title)
    {
        var result = await commentService.GetAllByFilmTitleAsync(title);
        if (result.Succeed)
        {
            var comments = mapper.Map<List<CommentResponse>>(result.Data);
            return Ok(comments);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpPost("add")]
    public async Task<IActionResult> CreateCommentAsync([FromBody] CommentCreateRequest comment)
    {
        var validationResult = await commentCreateValidator.ValidateAsync(comment);

        if (validationResult.IsValid)
        {
            var addingResult = await commentService.CreateAsync(mapper.Map<CommentDTO>(comment));
            if (addingResult.Succeed)
            {
                return Created();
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

    [HttpPut("edit/{id:int}")]
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> EditCommentAsync([FromRoute] int id, [FromBody] CommentCreateRequest comment)
    {
        var editingResult = await commentService.EditAsync(id, mapper.Map<CommentDTO>(comment));
        if (editingResult.Succeed)
        {
            return NoContent();
        }
        else
        {
            return BadRequest(editingResult.Errors);
        }
    }

    [HttpDelete("remove/{id:int}")]
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> DeleteComment([FromRoute] int id)
    {
        var removingResult = await commentService.RemoveAsync(id);
        if (removingResult.Succeed)
        {
            return NoContent();
        }
        else
        {
            return BadRequest(removingResult.Errors);
        }

    }
}
