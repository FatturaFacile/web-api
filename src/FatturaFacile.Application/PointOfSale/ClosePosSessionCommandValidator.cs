// <copyright file="ClosePosSessionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="ClosePosSessionCommand"/>.</summary>
public sealed class ClosePosSessionCommandValidator : AbstractValidator<ClosePosSessionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ClosePosSessionCommandValidator"/> class.</summary>
    public ClosePosSessionCommandValidator()
    {
        _ = RuleFor(c => c.CountedClosingCash).NotNull().InclusiveBetween(0m, 99_999_999m).OverridePropertyName("counted_closing_cash");
        _ = RuleFor(c => c.Denominations).Must(d => d is null || (d.Count <= 40 && d.All(r => r.Value > 0m && r.Value <= 10_000m && r.Count is >= 0 and <= 100_000)))
            .OverridePropertyName("denominations");
        _ = RuleFor(c => c.Notes).MaximumLength(1000).OverridePropertyName("notes");
    }
}
