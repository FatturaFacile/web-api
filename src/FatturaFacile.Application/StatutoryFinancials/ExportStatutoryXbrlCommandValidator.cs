// <copyright file="ExportStatutoryXbrlCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="ExportStatutoryXbrlCommand"/>.</summary>
public sealed class ExportStatutoryXbrlCommandValidator : AbstractValidator<ExportStatutoryXbrlCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExportStatutoryXbrlCommandValidator"/> class.</summary>
    public ExportStatutoryXbrlCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty().OverridePropertyName("id").WithMessage("The id field is required.");
    }
}
