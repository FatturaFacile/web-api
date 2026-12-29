// <copyright file="CreateChildcareChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareChildCommand"/>.</summary>
public sealed class CreateChildcareChildCommandValidator : AbstractValidator<CreateChildcareChildCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareChildCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public CreateChildcareChildCommandValidator(TimeProvider timeProvider)
    {
        _ = RuleFor(x => x.Fields).Custom((fields, context) =>
        {
            foreach (var failure in new ChildcareChildFieldsValidator(creating: true, timeProvider).Validate(fields).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
