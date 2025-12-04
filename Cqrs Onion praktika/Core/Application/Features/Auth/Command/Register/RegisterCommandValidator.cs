using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Auth.Command.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommandRequest>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(30)
                .WithName("Name and surname");

            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(60)
                //.EmailAddress(FluentValidation.Validators.EmailValidationMode.Net4xRegex)
                .EmailAddress()
                .MinimumLength(8)
                .WithName("Email address");

            RuleFor(x => x.FullName)
               .NotEmpty()
               .MinimumLength(6)
               .MaximumLength(30)
               .WithName("Password");

            RuleFor(x => x.FullName)
               .NotEmpty()
               .MinimumLength(6)
               .MaximumLength(30)
               .Equal(x=>x.Password)
               .WithName("Password repeat");
        }
    }
}
