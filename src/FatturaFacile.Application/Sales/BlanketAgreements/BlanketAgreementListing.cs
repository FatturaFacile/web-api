// <copyright file="BlanketAgreementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Listing rules of the blanket agreements: the grid columns.
/// </summary>
public static class BlanketAgreementListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<BlanketAgreement> Columns { get; } = new GridColumnMap<BlanketAgreement>()
        .Add("id", a => a.Id)
        .Add("agreement_number", a => a.AgreementNumber)
        .Add("contact_id", a => a.ContactId)
        .Add("currency_code", a => a.CurrencyCode)
        .Add("agreement_type", a => a.AgreementType)
        .Add("valid_from", a => a.ValidFrom)
        .Add("valid_to", a => a.ValidTo)
        .Add("status", a => a.Status)
        .Add("total_committed_amount", a => a.TotalCommittedAmount)
        .Add("total_called_off_amount", a => a.TotalCalledOffAmount)
        .Add("pricing_lock_mode", a => a.PricingLockMode)
        .Add("created_at", a => a.CreatedAt);
}
