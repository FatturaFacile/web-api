// <copyright file="CheckWarrantyValidityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Validates <see cref="CheckWarrantyValidityQuery"/> (the inline rule of Laravel "WarrantyController::validity").
/// </summary>
public sealed class CheckWarrantyValidityQueryValidator : AbstractValidator<CheckWarrantyValidityQuery>
{
    /// <summary>The format of the date of the claim.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Initializes a new instance of the <see cref="CheckWarrantyValidityQueryValidator"/> class.
    /// </summary>
    public CheckWarrantyValidityQueryValidator()
    {
        _ = RuleFor(q => q.On)
            .Must(value => DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .When(q => !string.IsNullOrWhiteSpace(q.On))
            .WithMessage("The on field must match the format Y-m-d.");
    }
}
