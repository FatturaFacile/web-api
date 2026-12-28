// <copyright file="UpdateWidgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="UpdateWidgetCommand"/>.</summary>
public sealed class UpdateWidgetCommandValidator : AbstractValidator<UpdateWidgetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWidgetCommandValidator"/> class.</summary>
    public UpdateWidgetCommandValidator()
    {
        var input = new WidgetInputValidator(creating: false);
        _ = RuleFor(c => c.Input).Custom((value, context) =>
        {
            foreach (var failure in input.Validate(value).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
