using DLL.Context;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DLL.Repositories;

public class FilmRepository(AppDbContext appContext) : IFilmRepository
{
    public async Task<bool> AddAsync(Film film)
    {
        if (appContext.Films.FirstOrDefault(f => f.Title == film.Title) == null)
        {
            await appContext.Films.AddAsync(film);
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> EditAsync(int id, Film film)
    {
        var filmToEdit = appContext.Films.FirstOrDefault(f => f.Id == id);
        if (filmToEdit != null)
        {
            filmToEdit.Title = film.Title;
            filmToEdit.Description = film.Description;
            filmToEdit.PosterUrl = film.PosterUrl;
            filmToEdit.Genre = film.Genre;
            filmToEdit.Country = film.Country;
            filmToEdit.FilmUrl = film.FilmUrl;
            filmToEdit.ReleaseYear = film.ReleaseYear;
            filmToEdit.LengthInMinutes = film.LengthInMinutes;
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var filmToDelete = appContext.Films.Include(f => f.FilmSessions).FirstOrDefault(f => f.Id == id);
        if (filmToDelete != null && !filmToDelete.FilmSessions.Any())
        {
            appContext.Films.Remove(filmToDelete);
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<IEnumerable<Film>?> GetAllAsync()
    {
        return await appContext.Films.Include(f => f.Comments).ToListAsync();
    }

    public async Task<IEnumerable<Film>?> GetByConditionAsync(Expression<Func<Film, bool>> predicate)
    {
        return await appContext.Films.Where(predicate).ToListAsync();
    }

    public async Task<Film?> GetByIdAsync(int id)
    {
        return appContext.Films.Include(f => f.Comments).FirstOrDefault(f => f.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await appContext.SaveChangesAsync();
    }
}
