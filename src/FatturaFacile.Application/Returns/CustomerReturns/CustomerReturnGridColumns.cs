// <copyright file="CustomerReturnGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The columns of the customer return grid.
/// </summary>
public static class CustomerReturnGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<CustomerReturn> Map { get; } = new GridColumnMap<CustomerReturn>()
        .Add("id", r => r.Id)
        .Add("rma_number", r => r.RmaNumber)
        .Add("status", r => r.Status)
        .Add("channel", r => r.Channel)
        .Add("contact_id", r => r.ContactId)
        .Add("invoice_id", r => r.InvoiceId)
        .Add("reason_code", r => r.ReasonCode)
        .Add("requested_on", r => r.RequestedOn)
        .Add("created_at", r => r.CreatedAt);
}
