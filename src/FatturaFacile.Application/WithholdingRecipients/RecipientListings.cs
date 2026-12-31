// <copyright file="RecipientListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The grid columns of the lists of the module.</summary>
public static class RecipientListings
{
    /// <summary>Gets the columns of the recipients.</summary>
    public static GridColumnMap<RecipientProfile> Recipients { get; } = new GridColumnMap<RecipientProfile>()
        .Add("id", x => x.Id)
        .Add("display_name", x => x.DisplayName)
        .Add("regime", x => x.Regime)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("tax_code", x => x.TaxCode)
        .Add("vat_number", x => x.VatNumber)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the settlements.</summary>
    public static GridColumnMap<RecipientSettlement> Settlements { get; } = new GridColumnMap<RecipientSettlement>()
        .Add("id", x => x.Id)
        .Add("document_number", x => x.DocumentNumber)
        .Add("payment_date", x => x.PaymentDate)
        .Add("service_date", x => x.ServiceDate)
        .Add("regime", x => x.Regime)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("tax_year", x => x.TaxYear)
        .Add("accrual_month", x => x.AccrualMonth)
        .Add("payment_reference", x => x.PaymentReference)
        .Add("created_at", x => x.CreatedAt);
}
