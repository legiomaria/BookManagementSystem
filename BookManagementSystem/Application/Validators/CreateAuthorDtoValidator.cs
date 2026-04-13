using BookManagementSystem.Domain.DTOs;
using FluentValidation;

namespace BookManagementSystem.Application.Validators
{
    public class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
    {
        public CreateAuthorDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .WithMessage("Name is required");

            RuleFor(x => x.Biography)
                .NotEmpty().WithMessage("Biography is required")
                .MaximumLength(500).WithMessage("Biography must not be less than 500 characters");
        }
    }
}
