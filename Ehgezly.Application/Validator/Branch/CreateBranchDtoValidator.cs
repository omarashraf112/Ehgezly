using Ehgezly.Application.DTOs.Branch;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ehgezly.Application.Validator.Branch
{
    public class CreateBranchDtoValidator : AbstractValidator<CreateDTO>
    {
        public CreateBranchDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Branch name is required.")
                .MaximumLength(100).WithMessage("Branch name cannot exceed 100 characters.");
            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Branch address is required.")
                .MaximumLength(200).WithMessage("Branch address cannot exceed 200 characters.");
            RuleFor(x=>x.PhoneNumber)
            
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\+?\d{10,15}$").WithMessage("Invalid phone number format.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Branch email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("Branch email cannot exceed 100 characters.");
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");
            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
            RuleFor(x => x.OpeningTime)
                .NotEmpty().WithMessage("Opening time is required.");
            RuleFor(x => x.ClosingTime)
                .NotEmpty().WithMessage("Closing time is required.")
                .GreaterThan(x => x.OpeningTime).WithMessage("Closing time must be after opening time.");

        }
    }
}
