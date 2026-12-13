// <copyright file="MandateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>The grid columns of the mandates.</summary>
public static class MandateGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DirectDebitMandate> Map { get; } = new GridColumnMap<DirectDebitMandate>()
        .Add("id", e => e.Id)
        .Add("customer_id", e => e.CustomerId)
        .Add("scheme_type", e => e.SchemeType)
        .Add("status", e => e.Status)
        .Add("sequence_type", e => e.SequenceType)
        .Add("unique_mandate_reference", e => e.UniqueMandateReference)
        .Add("debtor_name", e => e.DebtorName)
        .Add("debtor_iban", e => e.DebtorIban)
        .Add("signed_at", e => e.SignedAt)
        .Add("created_at", e => e.CreatedAt);
}
