// <copyright file="SalesReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// A line of a return request: a quantity of one line of the source document.
/// </summary>
/// <param name="DeliveryNoteItemId">The delivery note line (required without an invoice line).</param>
/// <param name="InvoiceItemId">The invoice line (required without a delivery note line).</param>
/// <param name="Quantity">The returned quantity (required, greater than zero, four decimals).</param>
/// <param name="Condition">The condition of the goods ("resellable" or "damaged"); "resellable" when missing.</param>
/// <param name="Restock">Whether the goods go back into stock when received; true when missing.</param>
public sealed record SalesReturnLineInput(Guid? DeliveryNoteItemId, Guid? InvoiceItemId, decimal? Quantity, string? Condition, bool? Restock);
