using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using UI.Contracts.Common;
using UI.Contracts.Film;
using UI.Validators.Film;

namespace UI.Controllers
{
    [Route("api/films")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private readonly FilmService _filmService;
        private readonly FilmCreateRequestValidator _createValidator;
        private readonly FilmUpdateRequestValidator _updateValidator;
        private readonly IMapper _mapper;
        public FilmController(FilmService service, FilmCreateRequestValidator createValidator, FilmUpdateRequestValidator updateValidator, IMapper mapper)
        {
            _filmService = service;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _mapper = mapper;
        }

        [HttpGet("all")]
        public async Task<ActionResult<List<FilmResponce>>> GetAllFilmsAsync()
        {
            var allFilmsResult = await _filmService.GetAllAsync();

            if (!allFilmsResult.Succeed)
            {
                return NotFound(allFilmsResult.Errors);
            }

            return Ok(_mapper.Map<List<FilmResponce>>(allFilmsResult.Data));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FilmResponce>> GetFilmByIdAsync([FromRoute] int id)
        {
            var filmResult = await _filmService.GetByIdAsync(id);

            if (!filmResult.Succeed)
            {
                return NotFound(filmResult.Errors);
            }

            return Ok(_mapper.Map<FilmResponce>(filmResult.Data));
        }

        [HttpPost("search")]
        public async Task<ActionResult<List<FilmResponce>>> SearchFilmsByFilters([FromBody] SetFiltersRequest filters)
        {
            var searchResult = await _filmService.SearchFilmByFiltersAsync(_mapper.Map<SearchFiltersDTO>(filters));

            if (!searchResult.Succeed)
            {
                return NotFound(searchResult.Errors);
            }

            return Ok(_mapper.Map<List<FilmResponce>>(searchResult.Data));
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddFilmAsync([FromBody] FilmCreateRequest film)
        {
            var createValidationResult = await _createValidator.ValidateAsync(film);
            if (!createValidationResult.IsValid)
            {
                return BadRequest(createValidationResult.Errors.Select(e => e.ErrorMessage));
            }

            var createResult = await _filmService.AddAsync(_mapper.Map<FilmDTO>(film));

            if (!createResult.Succeed)
            {
                return BadRequest(createResult.Errors);
            }

            return Created();
        }

        [HttpPut("edit/{id:int}")]
        public async Task<IActionResult> EditFilmAsync([FromRoute] int id, [FromBody] FilmUpdateRequest film)
        {
            var updateValidationResult = await _updateValidator.ValidateAsync(film);
            if (!updateValidationResult.IsValid)
            {
                return BadRequest(updateValidationResult.Errors.Select(e => e.ErrorMessage));
            }

            var editingResult = await _filmService.EditAsync(id, _mapper.Map<FilmDTO>(film));

            if (!editingResult.Succeed)
            {
                return BadRequest(editingResult.Errors);
            }

            return NoContent();
        }

        [HttpDelete("remove/{id:int}")]
        public async Task<IActionResult> RemoveFilm([FromRoute] int id)
        {
            var removingResult = await _filmService.RemoveAsync(id);

            if (!removingResult.Succeed)
            {
                return BadRequest(removingResult.Errors);
            }

            return NoContent();
        }
    }
}
