// <copyright file="ReturnLineRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// A line of a return as the eligibility evaluator reads it: the line of the invoice or of the delivery note it returns, or a
/// product, and the quantity.
/// </summary>
/// <param name="InvoiceItemId">The invoice line.</param>
/// <param name="DeliveryNoteItemId">The delivery note line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity to return.</param>
/// <param name="Description">The description given by the caller.</param>
public sealed record ReturnLineRequest(Guid? InvoiceItemId, Guid? DeliveryNoteItemId, Guid? ProductId, decimal Quantity, string? Description);
