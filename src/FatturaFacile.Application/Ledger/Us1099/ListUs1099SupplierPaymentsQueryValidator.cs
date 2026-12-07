// <copyright file="ListUs1099SupplierPaymentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Validates <see cref="ListUs1099SupplierPaymentsQuery"/> (Laravel "Us1099Controller@supplierPayments"): the year, when given, is
/// between 2000 and 2100.
/// </summary>
public sealed class ListUs1099SupplierPaymentsQueryValidator : AbstractValidator<ListUs1099SupplierPaymentsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListUs1099SupplierPaymentsQueryValidator"/> class.
    /// </summary>
    public ListUs1099SupplierPaymentsQueryValidator()
    {
        _ = RuleFor(q => q.Year).InYearRange().OverridePropertyName("year");
    }
}
