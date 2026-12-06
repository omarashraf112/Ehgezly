using Ehgezly.Application.DTOs.Court;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Validator.Court
{
    public class UpdateCourtDtoValidator : AbstractValidator<UpdateCourtDto>
    {
        public UpdateCourtDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
            RuleFor(x => x.CourtType)
                .NotEmpty().WithMessage("Court type is required.");
            RuleFor(x => x.PricePerHour)
                .GreaterThan(0).WithMessage("Price per hour must be greater than zero.");
            RuleFor(x => x.PeakPricePerHour)
                .GreaterThan(0).When(x => x.PeakPricePerHour.HasValue).WithMessage("Peak price per hour must be greater than zero if provided.");
            RuleFor(x => x.IsActive)
                .NotNull().WithMessage("IsActive field is required.");
           

        }
    }
}
