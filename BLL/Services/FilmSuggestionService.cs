using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories.Interfaces;
using Domain.Entities;

namespace BLL.Services;

public class FilmSuggestionService(IFilmSuggestionRepository filmSuggestionRepository, IMapper mapper)
{
    public async Task<Result> AddSuggestion(FilmSuggestionDTO suggestion)
    {
        var responce = new Result();
        var suggestionResult = await filmSuggestionRepository.AddAsync(mapper.Map<FilmSuggestion>(suggestion));
        if (suggestionResult)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("Failed to add film suggestion.");
        }
        return responce;
    }

    public async Task<Result<List<FilmSuggestionDTO>>> GetAllByUserIdAsync(string id)
    {
        var responce = new Result<List<FilmSuggestionDTO>>();
        var suggestions = await filmSuggestionRepository.GetAllByUserIdAsync(id);
        if (suggestions == null)
        {
            responce.Succeed = false;
            responce.Data = [];
            responce.Errors.Add("No suggestions found for the given user ID.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<List<FilmSuggestionDTO>>(suggestions);
        }

        return responce;
    }

    public async Task<Result<List<FilmSuggestionDTO>>> GetAllAsync()
    {
        var responce = new Result<List<FilmSuggestionDTO>>();
        var suggestions = await filmSuggestionRepository.GetAllAsync();
        if (suggestions == null)
        {
            responce.Succeed = false;
            responce.Errors.Add("No suggestions found.");
        }
        else
        {
            responce.Succeed = true;
            responce.Data = mapper.Map<List<FilmSuggestionDTO>>(suggestions);
        }

        return responce;
    }

    public async Task<Result> ChangeStatusAsync(int id, string status)
    {
        var responce = new Result();
        var result = await filmSuggestionRepository.ChangeStatus(id, status);
        if (result)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("Failed to change the status of the film suggestion.");
        }

        return responce;
    }
}