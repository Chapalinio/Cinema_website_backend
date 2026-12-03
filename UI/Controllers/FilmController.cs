using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.Common;
using UI.Contracts.Film;
using UI.Validators.Film;

namespace UI.Controllers
{
    [Route("api/films")]
    [ApiController]
    public class FilmController(FilmService filmService, FilmCreateRequestValidator createValidator, FilmUpdateRequestValidator updateValidator, IMapper mapper) : ControllerBase
    {
        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<ActionResult<List<FilmResponce>>> GetAllFilmsAsync()
        {
            var allFilmsResult = await filmService.GetAllAsync();

            if (!allFilmsResult.Succeed)
            {
                return NotFound(allFilmsResult.Errors);
            }

            return Ok(mapper.Map<List<FilmResponce>>(allFilmsResult.Data));
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<FilmResponce>> GetFilmByIdAsync([FromRoute] int id)
        {
            var filmResult = await filmService.GetByIdAsync(id);

            if (!filmResult.Succeed)
            {
                return NotFound(filmResult.Errors);
            }

            return Ok(mapper.Map<FilmResponce>(filmResult.Data));
        }

        [HttpPost("search")]
        [AllowAnonymous]
        public async Task<ActionResult<List<FilmResponce>>> SearchFilmsByFilters([FromBody] SetFiltersRequest filters)
        {
            var searchResult = await filmService.SearchFilmByFiltersAsync(mapper.Map<SearchFiltersDTO>(filters));

            if (!searchResult.Succeed)
            {
                return NotFound(searchResult.Errors);
            }

            return Ok(mapper.Map<List<FilmResponce>>(searchResult.Data));
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> AddFilmAsync([FromBody] FilmCreateRequest film)
        {
            var createValidationResult = await createValidator.ValidateAsync(film);
            if (!createValidationResult.IsValid)
            {
                return BadRequest(createValidationResult.Errors.Select(e => e.ErrorMessage));
            }

            var createResult = await filmService.AddAsync(mapper.Map<FilmDTO>(film));

            if (!createResult.Succeed)
            {
                return BadRequest(createResult.Errors);
            }

            return Created();
        }

        [HttpPut("edit/{id:int}")]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> EditFilmAsync([FromRoute] int id, [FromBody] FilmUpdateRequest film)
        {
            var updateValidationResult = await updateValidator.ValidateAsync(film);
            if (!updateValidationResult.IsValid)
            {
                return BadRequest(updateValidationResult.Errors.Select(e => e.ErrorMessage));
            }

            var editingResult = await filmService.EditAsync(id, mapper.Map<FilmDTO>(film));

            if (!editingResult.Succeed)
            {
                return BadRequest(editingResult.Errors);
            }

            return NoContent();
        }

        [HttpDelete("remove/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveFilm([FromRoute] int id)
        {
            var removingResult = await filmService.RemoveAsync(id);

            if (!removingResult.Succeed)
            {
                return BadRequest(removingResult.Errors);
            }

            return NoContent();
        }
    }
}
