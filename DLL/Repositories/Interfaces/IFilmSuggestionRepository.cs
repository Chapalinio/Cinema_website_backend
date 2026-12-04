using Domain.Entities;

namespace DLL.Repositories.Interfaces;

public interface IFilmSuggestionRepository : IRepository<FilmSuggestion>
{
    Task<bool> ChangeStatus(int id, string newStatus);
    Task<List<FilmSuggestion>?> GetAllByUserIdAsync(string userId);
}
