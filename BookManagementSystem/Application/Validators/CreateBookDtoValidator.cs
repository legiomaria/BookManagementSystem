using BookManagementSystem.Domain.DTOs;
using FluentValidation;

namespace BookManagementSystem.Application.Validators
{
    public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
    {
        public CreateBookDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title must not be less than 200 characters");


            RuleFor(x => x.AuthorId)
                .NotEmpty().WithMessage("AuthorId is required");

            RuleFor(x => x.PublicationDate)
                .NotEmpty().WithMessage("Publication date is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Publication date must not be in the future");


            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description must not be more than 1000 characters");
        }
    }
}
