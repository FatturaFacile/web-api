// <copyright file="SupplierTermPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Maps the cash-discount agreements to their contract.
/// </summary>
public static class SupplierTermPresenter
{
    /// <summary>
    /// Maps an agreement.
    /// </summary>
    /// <param name="term">The agreement.</param>
    /// <returns>The contract.</returns>
    public static SupplierTermDto Map(PayableSupplierTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        return new SupplierTermDto(
            term.Id,
            term.SupplierId,
            PayableAmounts.Text(term.SkontoPercentage),
            term.SkontoDays,
            term.NetDays,
            term.Clause,
            term.Reference,
            term.ValidFrom,
            term.ValidTo,
            term.IsActive,
            term.Notes);
    }
}
