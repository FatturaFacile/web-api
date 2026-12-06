// <copyright file="DispatchOrderInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The fields of a dispatch request (Laravel "DispatchPurchaseOrderRequest").
/// </summary>
public sealed record DispatchOrderInput
{
    /// <summary>
    /// Gets the channel (pdf, email, edi or peppol).
    /// </summary>
    public string? Channel { get; init; }

    /// <summary>
    /// Gets the recipient (at most 190 characters); the channels other than a PDF need one.
    /// </summary>
    public string? Recipient { get; init; }
}
