// <copyright file="UpdateChildcareChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="UpdateChildcareChildCommand"/>.</summary>
public sealed class UpdateChildcareChildCommandValidator : AbstractValidator<UpdateChildcareChildCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateChildcareChildCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public UpdateChildcareChildCommandValidator(TimeProvider timeProvider)
    {
        _ = RuleFor(x => x.Fields).Custom((fields, context) =>
        {
            foreach (var failure in new ChildcareChildFieldsValidator(creating: false, timeProvider).Validate(fields).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
