// <copyright file="PopulateStatutoryNotesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="PopulateStatutoryNotesCommand"/>.</summary>
public sealed class PopulateStatutoryNotesCommandValidator : AbstractValidator<PopulateStatutoryNotesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PopulateStatutoryNotesCommandValidator"/> class.</summary>
    public PopulateStatutoryNotesCommandValidator()
    {
        _ = RuleFor(c => c.Id)
            .NotEmpty()
            .OverridePropertyName("id")
            .WithMessage("The id field is required.");
    }
}
