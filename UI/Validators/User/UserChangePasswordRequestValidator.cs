using FluentValidation;
using UI.Contracts.User;

namespace UI.Validators.User;

public class UserChangePasswordRequestValidator : AbstractValidator<UserChangePasswordRequest>
{
    public UserChangePasswordRequestValidator()
    {
        RuleFor(u => u.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.")
            .MinimumLength(6).WithMessage("Current password must be at least 6 characters long.");

        RuleFor(u => u.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters long.")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$")
            .WithMessage("New password must contain at least one lowercase letter, one uppercase letter, one digit, and one special character from @$!%*?&");
    }
}
