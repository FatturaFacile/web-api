// <copyright file="CloseCorrispettiviDayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="CloseCorrispettiviDayCommand"/>.</summary>
public sealed class CloseCorrispettiviDayCommandValidator : AbstractValidator<CloseCorrispettiviDayCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseCorrispettiviDayCommandValidator"/> class.</summary>
    public CloseCorrispettiviDayCommandValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(d => DateOnly.TryParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .OverridePropertyName("date");
    }
}
