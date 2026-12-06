// <copyright file="GetReceivablesDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="GetReceivablesDashboardQuery"/>: the currency is an ISO code of three characters.
/// </summary>
public sealed class GetReceivablesDashboardQueryValidator : AbstractValidator<GetReceivablesDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetReceivablesDashboardQueryValidator"/> class.
    /// </summary>
    public GetReceivablesDashboardQueryValidator()
    {
        _ = RuleFor(q => q.Currency).ValidCurrency();
    }
}
