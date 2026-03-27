using FluentValidation;
using RevenueRecognition.Api.DTOs;

namespace RevenueRecognition.Api.Validators;

public class CreateIndividualClientValidator : AbstractValidator<CreateIndividualClientRequest>
{
    public CreateIndividualClientValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Pesel).NotEmpty().Length(11).Matches("^[0-9]*$");
    }
}