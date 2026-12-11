// <copyright file="RmaGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// The columns of the return authorisation list a grid request can sort and filter by.
/// </summary>
public static class RmaGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<Rma> Map { get; } = new GridColumnMap<Rma>()
        .Add("id", r => r.Id)
        .Add("rma_number", r => r.RmaNumber)
        .Add("status", r => r.Status)
        .Add("contact_id", r => r.ContactId)
        .Add("invoice_id", r => r.InvoiceId)
        .Add("reason_code", r => r.ReasonCode)
        .Add("requested_on", r => r.RequestedOn)
        .Add("created_at", r => r.CreatedAt);
}
