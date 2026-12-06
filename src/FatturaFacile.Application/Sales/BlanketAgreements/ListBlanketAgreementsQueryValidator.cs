// <copyright file="ListBlanketAgreementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Validates <see cref="ListBlanketAgreementsQuery"/>: the "expiring_within_days" filter must be an integer.
/// </summary>
public sealed class ListBlanketAgreementsQueryValidator : AbstractValidator<ListBlanketAgreementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListBlanketAgreementsQueryValidator"/> class.
    /// </summary>
    public ListBlanketAgreementsQueryValidator()
    {
        _ = When(q => !string.IsNullOrWhiteSpace(q.ExpiringWithinDays), () =>
            RuleFor(q => q.ExpiringWithinDays)
                .Must(value => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                .WithMessage("The expiring within days field must be an integer.")
                .OverridePropertyName("expiring_within_days"));
    }
}
