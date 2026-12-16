// <copyright file="DisputeGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>The grid columns of the disputes.</summary>
public static class DisputeGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditDispute> Map { get; } = new GridColumnMap<CreditDispute>()
        .Add("id", e => e.Id)
        .Add("customer_id", e => e.CustomerId)
        .Add("case_id", e => e.CaseId)
        .Add("invoice_id", e => e.InvoiceId)
        .Add("reason_code", e => e.ReasonCode)
        .Add("status", e => e.Status)
        .Add("opened_on", e => e.OpenedOn);
}
