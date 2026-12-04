using DLL.Context;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories;

public class FilmSuggestionRepository(AppDbContext appContext) : IFilmSuggestionRepository
{
    public async Task<bool> AddAsync(FilmSuggestion data)
    {
        data.Status = "Pending";
        appContext.FilmSuggestions.Add(data);
        await SaveChangesAsync();
        return true;
    }

    public async Task<bool> EditAsync(int id, FilmSuggestion data)
    {
        var suggestionToEdit = await appContext.FilmSuggestions.FirstOrDefaultAsync(fs => fs.Id == id);
        if (suggestionToEdit != null)
        {
            suggestionToEdit.Title = data.Title;
            suggestionToEdit.Description = data.Description;
            suggestionToEdit.PosterUrl = data.PosterUrl;
            suggestionToEdit.Genre = data.Genre;
            suggestionToEdit.Country = data.Country;
            suggestionToEdit.FilmUrl = data.FilmUrl;
            suggestionToEdit.ReleaseYear = data.ReleaseYear;
            suggestionToEdit.LengthInMinutes = data.LengthInMinutes;
            await SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<IEnumerable<FilmSuggestion>?> GetAllAsync()
    {
        return await appContext.FilmSuggestions.ToListAsync();
    }

    public async Task<FilmSuggestion?> GetByIdAsync(int id)
    {
        return await appContext.FilmSuggestions.FirstOrDefaultAsync(fs => fs.Id == id);
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var suggestion = await appContext.FilmSuggestions.FirstOrDefaultAsync(fs => fs.Id == id);
        if (suggestion != null)
        {
            appContext.FilmSuggestions.Remove(suggestion);
            await SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> ChangeStatus(int id, string newStatus)
    {
        var filmSuggestion = await appContext.FilmSuggestions.FirstOrDefaultAsync(fs => fs.Id == id);

        if (filmSuggestion == null || filmSuggestion.Status != "Pending")
        {
            return false;
        }

        filmSuggestion.Status = newStatus;
        await SaveChangesAsync();
        return true;
    }

    public async Task<List<FilmSuggestion>?> GetAllByUserIdAsync(string userId)
    {
        return await appContext.FilmSuggestions.Where(fs => fs.UserId == userId).ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await appContext.SaveChangesAsync();
    }
}
