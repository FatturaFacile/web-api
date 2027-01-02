// <copyright file="PortalInvoiceMatchLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The quantities of an order line.</summary>
/// <param name="LineNumber">The line.</param>
/// <param name="Description">The goods.</param>
/// <param name="Uom">The unit.</param>
/// <param name="UnitPrice">The price.</param>
/// <param name="QuantityOrdered">Ordered less cancelled.</param>
/// <param name="QuantityReceived">Received less returned.</param>
/// <param name="QuantityInvoiced">Invoiced.</param>
/// <param name="QuantityToInvoice">Still to invoice.</param>
/// <param name="QuantityOverInvoiced">Invoiced beyond received.</param>
/// <param name="ReceivedValue">Value received.</param>
/// <param name="Flags">The discrepancies.</param>
public sealed record PortalInvoiceMatchLineDto(int LineNumber, string? Description, string? Uom, string UnitPrice, string QuantityOrdered, string QuantityReceived, string QuantityInvoiced, string QuantityToInvoice, string QuantityOverInvoiced, string ReceivedValue, IReadOnlyList<string> Flags);
