using BookManagementSystem.Domain.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookManagementSystem.Application.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is null)
                {
                    continue;
                }

                var argumentType = argument.GetType();
                var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
                var validator = _serviceProvider.GetService(validatorType) as IValidator;

                if (validator is null)
                {
                    continue;
                }

                var validationResult = new ValidationContext<object>(argument);
                var validationResults = await validator.ValidateAsync(validationResult);

                if (!validationResults.IsValid)
                {
                    var errors = validationResults.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    var response = ApiResponse<object>.FailResponse(
                        "Validation Failed",
                        StatusCodes.Status400BadRequest,
                        errors
                    );

                    context.Result = new BadRequestObjectResult(response);
                    return;
                }
            }

            await next();
        }
    }
}
