// <copyright file="ListUs1099PaymentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Validates <see cref="ListUs1099PaymentsQuery"/> (Laravel "Us1099Controller@payments"): the year, when given, is between 2000 and
/// 2100.
/// </summary>
public sealed class ListUs1099PaymentsQueryValidator : AbstractValidator<ListUs1099PaymentsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListUs1099PaymentsQueryValidator"/> class.
    /// </summary>
    public ListUs1099PaymentsQueryValidator()
    {
        _ = RuleFor(q => q.Year).InYearRange().OverridePropertyName("year");
    }
}
