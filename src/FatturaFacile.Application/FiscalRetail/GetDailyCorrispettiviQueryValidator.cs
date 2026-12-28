// <copyright file="GetDailyCorrispettiviQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="GetDailyCorrispettiviQuery"/>.</summary>
public sealed class GetDailyCorrispettiviQueryValidator : AbstractValidator<GetDailyCorrispettiviQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDailyCorrispettiviQueryValidator"/> class.</summary>
    public GetDailyCorrispettiviQueryValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(d => DateOnly.TryParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .OverridePropertyName("date");
    }
}
