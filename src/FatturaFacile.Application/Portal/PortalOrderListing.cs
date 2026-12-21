// <copyright file="PortalOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Grid column mappings for customer portal sales orders.
/// </summary>
public static class PortalOrderListing
{
    /// <summary>Gets the grid columns for portal sales orders.</summary>
    public static GridColumnMap<SalesOrder> Columns { get; } = new GridColumnMap<SalesOrder>()
        .Add("id", o => o.Id)
        .Add("order_number", o => o.OrderNumber)
        .Add("date", o => o.Date)
        .Add("due_date", o => o.DueDate)
        .Add("currency", o => o.Currency)
        .Add("total_net", o => o.TotalNet)
        .Add("total_tax", o => o.TotalTax)
        .Add("total_gross", o => o.TotalGross)
        .Add("status", o => o.Status);
}
