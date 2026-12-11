// <copyright file="RmaDraftLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A line of a return authorisation to check against its source document.
/// </summary>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="SalesOrderItemId">The sales order line.</param>
/// <param name="Quantity">The quantity to return.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ReasonCode">The reason code of the line.</param>
public sealed record RmaDraftLine(Guid? InvoiceItemId, Guid? SalesOrderItemId, decimal Quantity, string? SerialNumber, string? LotNumber, string? ReasonCode);
