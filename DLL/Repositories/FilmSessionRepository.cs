using DLL.Context;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories;

public class FilmSessionRepository : IFilmSessionRepository
{
    private readonly AppDbContext _dbContext;

    public FilmSessionRepository(AppDbContext context)
    {
        _dbContext = context;
    }

    public async Task<bool> AddAsync(FilmSession data)
    {
        if (await FilmExistAsync(data.FilmId))
        {
            await _dbContext.FilmSessions.AddAsync(data);
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> EditAsync(int id, FilmSession data)
    {
        var filmSessionToEdit = await _dbContext.FilmSessions.FirstOrDefaultAsync(fs => fs.Id == id);
        if (await FilmExistAsync(data.FilmId) && filmSessionToEdit != null)
        {
            filmSessionToEdit.HallName = data.HallName;
            filmSessionToEdit.Price = data.Price;
            filmSessionToEdit.AvailableSeats = data.AvailableSeats;
            filmSessionToEdit.StartsAt = data.StartsAt;
            filmSessionToEdit.FilmId = data.FilmId;

            await SaveChangesAsync();

            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> FilmExistAsync(int filmId)
    {
        var film = await _dbContext.Films.FirstOrDefaultAsync(f => f.Id == filmId);

        if (film == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public async Task<IEnumerable<FilmSession>?> GetAllAsync()
    {
        return await _dbContext.FilmSessions.Include(fs => fs.Film).ToListAsync();
    }

    public async Task<FilmSession?> GetByIdAsync(int id)
    {
        return await _dbContext.FilmSessions.Include(fs => fs.Film).FirstOrDefaultAsync(fs => fs.Id == id);
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var filmToRemove = await _dbContext.FilmSessions.FirstOrDefaultAsync(fs => fs.Id == id);

        if (filmToRemove != null)
        {
            _dbContext.FilmSessions.Remove(filmToRemove);
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
