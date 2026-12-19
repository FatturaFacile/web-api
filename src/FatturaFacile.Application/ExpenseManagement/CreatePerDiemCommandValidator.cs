// <copyright file="CreatePerDiemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="CreatePerDiemCommand"/> with the rules of the preview.</summary>
public sealed class CreatePerDiemCommandValidator : AbstractValidator<CreatePerDiemCommand>
{
    private readonly PreviewPerDiemQueryValidator _trip = new();

    /// <summary>Initializes a new instance of the <see cref="CreatePerDiemCommandValidator"/> class.</summary>
    public CreatePerDiemCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            foreach (var failure in _trip.Validate(command.Trip).Errors)
            {
                context.AddFailure(failure.PropertyName, failure.ErrorMessage);
            }
        });
    }
}
