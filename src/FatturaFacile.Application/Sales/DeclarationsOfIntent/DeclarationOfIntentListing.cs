// <copyright file="DeclarationOfIntentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Listing rules of the declarations of intent: the grid columns.
/// </summary>
public static class DeclarationOfIntentListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<DeclarationOfIntent> Columns { get; } = new GridColumnMap<DeclarationOfIntent>()
        .Add("id", d => d.Id)
        .Add("contact_id", d => d.ContactId)
        .Add("direction", d => d.Direction)
        .Add("protocol_number", d => d.ProtocolNumber)
        .Add("receipt_date", d => d.ReceiptDate)
        .Add("year", d => d.Year)
        .Add("plafond_amount", d => d.PlafondAmount)
        .Add("consumed_amount", d => d.ConsumedAmount)
        .Add("valid_from", d => d.ValidFrom)
        .Add("valid_to", d => d.ValidTo)
        .Add("created_at", d => d.CreatedAt);
}
