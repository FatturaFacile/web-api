// <copyright file="ExportSiiQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Validates <see cref="ExportSiiQuery"/> (Laravel inline rules): both days are required and the last is not before the first.
/// </summary>
public sealed class ExportSiiQueryValidator : AbstractValidator<ExportSiiQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportSiiQueryValidator"/> class.
    /// </summary>
    public ExportSiiQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .NotNull()
            .WithMessage("The to field is required.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To)
            .Must((query, to) => to >= query.From)
            .When(q => q.From is not null && q.To is not null)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
