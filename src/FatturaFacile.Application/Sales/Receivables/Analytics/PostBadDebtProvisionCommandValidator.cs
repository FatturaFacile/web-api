// <copyright file="PostBadDebtProvisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="PostBadDebtProvisionCommand"/>: the currency is an ISO code of three characters. The type of the date
/// is checked while the body is read.
/// </summary>
public sealed class PostBadDebtProvisionCommandValidator : AbstractValidator<PostBadDebtProvisionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PostBadDebtProvisionCommandValidator"/> class.
    /// </summary>
    public PostBadDebtProvisionCommandValidator()
    {
        _ = RuleFor(c => c.Currency.Value).ValidCurrency();
    }
}
