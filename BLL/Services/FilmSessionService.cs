using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories.Interfaces;
using Domain.Entities;

namespace BLL.Services;

public class FilmSessionService
{
    private readonly IFilmSessionRepository _filmSessionRepository;
    private readonly IMapper _mapper;

    public FilmSessionService(IFilmSessionRepository repository, IMapper mapper)
    {
        _filmSessionRepository = repository;
        _mapper = mapper;
    }

    public async Task<Result> AddSessionAsync(FilmSessionDTO filmSession)
    {
        var responce = new Result();

        if (filmSession.StartsAt < DateTime.UtcNow)
        {
            responce.Succeed = false;
            responce.Errors.Add("Invalid start time. It must be in future.");
        }
        else
        {
            var additionResult = await _filmSessionRepository.AddAsync(_mapper.Map<FilmSession>(filmSession));
            if (additionResult)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Errors.Add("Such film does not exist.");
            }
        }

        return responce;
    }

    public async Task<Result> EditSessionAsync(int id, FilmSessionDTO filmSession)
    {
        var responce = new Result();

        if (filmSession.StartsAt < DateTime.Now)
        {
            responce.Succeed = false;
            responce.Errors.Add("Invalid start time. It must be in future.");
        }
        else
        {
            var updatingResult = await _filmSessionRepository.EditAsync(id, _mapper.Map<FilmSession>(filmSession));
            if (updatingResult)
            {
                responce.Succeed = true;
            }
            else
            {
                responce.Succeed = false;
                responce.Errors.Add("No such film or film session.");
            }
        }

        return responce;
    }

    public async Task<Result> RemoveSessionAsync(int id)
    {
        var responce = new Result();
        var deletioResult = await _filmSessionRepository.RemoveAsync(id);
        if (deletioResult)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("No film session with such id.");
        }

        return responce;
    }

    public async Task<Result<List<FilmSessionDTO>>> GetAllSessionsAsync()
    {
        var result = new Result<List<FilmSessionDTO>>();
        var filmSessions = _mapper.Map<List<FilmSessionDTO>>(await _filmSessionRepository.GetAllAsync());

        if (filmSessions == null || filmSessions.Count == 0)
        {
            result.Succeed = false;
            result.Errors.Add("No film sessions found.");
        }
        else
        {
            result.Succeed = true;
            result.Data = filmSessions;
        }

        return result;
    }
}