using FluentValidation;
using UI.Contracts.User;

namespace UI.Validators.User;

public class UserEditProfileRequestValidator : AbstractValidator<UserEditProfileRequest>
{
    public UserEditProfileRequestValidator()
    {
        RuleFor(u => u.City)
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters");

        RuleFor(u => u.FavouriteGenre)
            .MaximumLength(100).WithMessage("Favourite genre cannot exceed 100 characters");

        RuleFor(u => u.Name)
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long")
            .MaximumLength(70).WithMessage("Name cannot exceed 70 characters");

        RuleFor(u => u.Surname)
            .MinimumLength(2).WithMessage("Surname must be at least 2 characters long")
            .MaximumLength(70).WithMessage("Surname cannot exceed 70 characters");

        RuleFor(u => u.Age)
            .InclusiveBetween(18, 120).WithMessage("Age must be between 18 and 120");
    }
}
