// <copyright file="DropshipmentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The columns of the dropshipment list that the grid protocol can filter, sort and group.
/// </summary>
public static class DropshipmentListing
{
    /// <summary>
    /// Gets the column map of the dropshipments.
    /// </summary>
    public static GridColumnMap<PurchaseOrderDropship> Columns { get; } = new GridColumnMap<PurchaseOrderDropship>()
        .Add("id", d => d.Id)
        .Add("purchase_order_id", d => d.PurchaseOrderId)
        .Add("sales_order_id", d => d.SalesOrderId)
        .Add("status", d => d.Status)
        .Add("recipient_name", d => d.RecipientName)
        .Add("recipient_city", d => d.RecipientCity)
        .Add("recipient_country_code", d => d.RecipientCountryCode)
        .Add("ddt_number", d => d.DdtNumber)
        .Add("vat_scheme", d => d.VatScheme)
        .Add("billing_authorized", d => d.BillingAuthorized)
        .Add("created_at", d => d.CreatedAt);
}
