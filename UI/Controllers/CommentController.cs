using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.Comment;
using UI.Validators.Comment;

namespace UI.Controllers;

[Route("api/comments")]
[ApiController]
public class CommentController : ControllerBase
{
    private readonly CommentService _commentService;
    private readonly CommentCreateValidator _commentCreateValidator;
    private readonly IMapper _mapper;

    public CommentController(CommentService service, CommentCreateValidator validator, IMapper mapper)
    {
        _commentService = service;
        _commentCreateValidator = validator;
        _mapper = mapper;
    }

    [HttpGet("by-film-title/{title}")]
    public async Task<ActionResult<List<CommentResponse>>> GetCommentsByFilmTitleAsync([FromRoute] string title)
    {
        var result = await _commentService.GetAllByFilmTitleAsync(title);
        if (result.Succeed)
        {
            var comments = _mapper.Map<List<CommentResponse>>(result.Data);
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
        var validationResult = await _commentCreateValidator.ValidateAsync(comment);

        if (validationResult.IsValid)
        {
            var addingResult = await _commentService.CreateAsync(_mapper.Map<CommentDTO>(comment));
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
    public async Task<IActionResult> EditCommentAsync([FromRoute] int id, [FromBody] CommentCreateRequest comment)
    {
        var editingResult = await _commentService.EditAsync(id, _mapper.Map<CommentDTO>(comment));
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
    public async Task<IActionResult> DeleteComment([FromRoute] int id)
    {
        var removingResult = await _commentService.RemoveAsync(id);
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
