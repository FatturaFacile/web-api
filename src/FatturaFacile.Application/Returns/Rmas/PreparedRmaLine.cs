// <copyright file="PreparedRmaLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A line of a return authorisation priced from its source line.
/// </summary>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="SalesOrderItemId">The sales order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description of the source line.</param>
/// <param name="Quantity">The quantity to return, to four decimals.</param>
/// <param name="UnitPrice">The net unit price of the sale.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ReasonCode">The reason code of the line.</param>
public sealed record PreparedRmaLine(
    Guid? InvoiceItemId,
    Guid? SalesOrderItemId,
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    string? SerialNumber,
    string? LotNumber,
    string? ReasonCode)
{
    /// <summary>
    /// Builds the line of a return authorisation.
    /// </summary>
    /// <param name="rmaId">The return.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The line.</returns>
    public RmaLine ToLine(Guid rmaId, Guid? tenantId)
    {
        var line = new RmaLine(rmaId, ProductId, Description, Quantity, UnitPrice);
        line.AssignTenant(tenantId);
        line.SetSources(InvoiceItemId, SalesOrderItemId);
        line.SetDetails(SerialNumber, LotNumber, ReasonCode);
        return line;
    }
}
