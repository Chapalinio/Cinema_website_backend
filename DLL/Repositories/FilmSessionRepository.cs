using DLL.Context;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories;

public class FilmSessionRepository(AppDbContext appContext) : IFilmSessionRepository
{
    public async Task<bool> AddAsync(FilmSession data)
    {
        if (await FilmExistAsync(data.FilmId))
        {
            await appContext.FilmSessions.AddAsync(data);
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
        var filmSessionToEdit = await appContext.FilmSessions.FirstOrDefaultAsync(fs => fs.Id == id);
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
        var film = await appContext.Films.FirstOrDefaultAsync(f => f.Id == filmId);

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
        return await appContext.FilmSessions.Include(fs => fs.Film).ToListAsync();
    }

    public async Task<FilmSession?> GetByIdAsync(int id)
    {
        return await appContext.FilmSessions.Include(fs => fs.Film).FirstOrDefaultAsync(fs => fs.Id == id);
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var filmToRemove = await appContext.FilmSessions.FirstOrDefaultAsync(fs => fs.Id == id);

        if (filmToRemove != null)
        {
            appContext.FilmSessions.Remove(filmToRemove);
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
        await appContext.SaveChangesAsync();
    }
}
