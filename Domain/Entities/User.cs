using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class User : IdentityUser
{
    public string City { get; set; } = string.Empty;
    public string FavouriteGenre { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public int Age { get; set; }

    public List<Comment> Comments { get; set; } = [];
    public List<FilmSuggestion> FilmSuggestions { get; set; } = [];
    public List<RefreshToken> RefreshTokens { get; set; } = [];
}