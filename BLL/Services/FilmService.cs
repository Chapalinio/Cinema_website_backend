using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories.Interfaces;
using Domain.Entities;

namespace BLL.Services;

public class FilmService
{
    private readonly IFilmRepository _filmRepository;
    private readonly IMapper _mapper;
    public FilmService(IFilmRepository repository, IMapper mapper)
    {
        _filmRepository = repository;
        _mapper = mapper;
    }

    public async Task<Result<List<FilmDTO>>> GetAllAsync()
    {
        var responce = new Result<List<FilmDTO>>();
        var films = await _filmRepository.GetAllAsync();

        if (films == null)
        {
            responce.Succeed = false;
            responce.Data = [];
            responce.Errors.Add("Films not found.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = _mapper.Map<List<FilmDTO>>(films);
        }

        return responce;
    }

    public async Task<Result<FilmDTO>> GetByIdAsync(int id)
    {
        var responce = new Result<FilmDTO>();
        var film = await _filmRepository.GetByIdAsync(id);

        if (film == null)
        {
            responce.Succeed = false;
            responce.Data = null;
            responce.Errors.Add("Film with such id not found.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = _mapper.Map<FilmDTO>(film);
        }

        return responce;
    }

    public async Task<Result<List<FilmDTO>>> SearchFilmByFiltersAsync(SearchFiltersDTO filters)
    {
        if (string.IsNullOrWhiteSpace(filters.Title) &&
            string.IsNullOrWhiteSpace(filters.Genre) &&
            filters.ReleaseYear == 0 &&
            string.IsNullOrWhiteSpace(filters.Country) &&
            string.IsNullOrWhiteSpace(filters.KeyWord))
        {
            return await GetAllAsync();
        }

        var responce = new Result<List<FilmDTO>>();

        var hasTitle = !string.IsNullOrWhiteSpace(filters.Title);
        var title = filters.Title.Trim().ToLower();

        var hasGenre = !string.IsNullOrWhiteSpace(filters.Genre);
        var genre = filters.Genre.Trim().ToLower();

        var hasCountry = !string.IsNullOrWhiteSpace(filters.Country);
        var country = filters.Country.Trim().ToLower();

        var hasKeyword = !string.IsNullOrWhiteSpace(filters.KeyWord);
        var keyword = filters.KeyWord.Trim().ToLower();

        var hasYear = filters.ReleaseYear > 0;

        var filteredFilms = await _filmRepository.GetByConditionAsync(f =>
            (!hasTitle || f.Title.ToLower().Contains(title)) &&
            (!hasGenre || f.Genre.ToLower().Contains(genre)) &&
            (!hasCountry || f.Country.ToLower().Contains(country)) &&
            (!hasYear || f.ReleaseYear == filters.ReleaseYear) &&
            (!hasKeyword || f.Title.ToLower().Contains(keyword) || f.Description.ToLower().Contains(keyword))
        );

        if (filteredFilms == null)
        {
            responce.Succeed = false;
            responce.Data = [];
            responce.Errors.Add("No such films for this filters.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = _mapper.Map<List<FilmDTO>>(filteredFilms);
        }

        return responce;
    }

    public async Task<Result> AddAsync(FilmDTO film)
    {
        var responce = new Result();
        responce.Succeed = await _filmRepository.AddAsync(_mapper.Map<Film>(film));

        if (!responce.Succeed)
        {
            responce.Errors.Add("Film with such title already exist.");
        }

        return responce;
    }

    public async Task<Result> EditAsync(int id, FilmDTO film)
    {
        var responce = new Result();
        responce.Succeed = await _filmRepository.EditAsync(id, _mapper.Map<Film>(film));

        if (!responce.Succeed)
        {
            responce.Errors.Add("Film with such id does not exist.");
        }

        return responce;
    }

    public async Task<Result> RemoveAsync(int id)
    {
        var responce = new Result();
        responce.Succeed = await _filmRepository.RemoveAsync(id);

        if (!responce.Succeed)
        {
            responce.Errors.Add("Film with such id does not exist");
        }

        return responce;
    }
}
