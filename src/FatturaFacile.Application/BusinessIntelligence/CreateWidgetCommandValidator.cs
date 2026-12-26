// <copyright file="CreateWidgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="CreateWidgetCommand"/>.</summary>
public sealed class CreateWidgetCommandValidator : AbstractValidator<CreateWidgetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWidgetCommandValidator"/> class.</summary>
    public CreateWidgetCommandValidator()
    {
        var input = new WidgetInputValidator(creating: true);
        _ = RuleFor(c => c.Input).Custom((value, context) =>
        {
            foreach (var failure in input.Validate(value).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
