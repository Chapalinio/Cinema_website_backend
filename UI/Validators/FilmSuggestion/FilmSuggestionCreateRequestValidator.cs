using FluentValidation;
using UI.Contracts.FilmSuggestion;

namespace UI.Validators.FilmSuggestion;

public class FilmSuggestionCreateRequestValidator : AbstractValidator<FilmSuggestionCreateRequest>
{
    public FilmSuggestionCreateRequestValidator()
    {
        RuleFor(fs => fs.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MinimumLength(2).WithMessage("Title must be at least 2 characters long.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

        RuleFor(fs => fs.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(fs => fs.Genre)
            .NotEmpty().WithMessage("Genre is required.")
            .MaximumLength(100).WithMessage("Genre cannot exceed 100 characters.");

        RuleFor(fs => fs.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");

        RuleFor(fs => fs.PosterUrl)
            .NotEmpty().WithMessage("Poster URL is required.")
            .MaximumLength(200).WithMessage("Poster URL cannot exceed 200 characters.");

        RuleFor(fs => fs.FilmUrl)
            .NotEmpty().WithMessage("Film URL is required.")
            .MaximumLength(200).WithMessage("Film URL cannot exceed 200 characters.");

        RuleFor(fs => fs.ReleaseYear)
            .ExclusiveBetween(1888, DateTime.Now.Year + 1).WithMessage($"Release year must be between 1888 and {DateTime.Now.Year + 1}.");

        RuleFor(fs => fs.LengthInMinutes)
            .GreaterThan(0).WithMessage("Length in minutes must be a positive number.");
    }
}
