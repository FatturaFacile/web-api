// <copyright file="UpdateTripCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="UpdateTripCommand"/> with the rules of the request of a trip.</summary>
public sealed class UpdateTripCommandValidator : AbstractValidator<UpdateTripCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTripCommandValidator"/> class.</summary>
    public UpdateTripCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var result = new CreateTripCommandValidator().Validate(command.Fields);
            foreach (var failure in result.Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
