// <copyright file="OutputLabelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The GS1-128 label of the output lot.</summary>
public sealed record OutputLabelDto
{
    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid LotId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string LotNumber { get; init; } = string.Empty;

    /// <summary>Gets the GTIN-14.</summary>
    public string Gtin { get; init; } = string.Empty;

    /// <summary>Gets the expiry date.</summary>
    public DateOnly? ExpirationDate { get; init; }

    /// <summary>Gets the text with application identifiers.</summary>
    public string HumanReadable { get; init; } = string.Empty;

    /// <summary>Gets the encoded data with the symbology identifier.</summary>
    public string Data { get; init; } = string.Empty;

    /// <summary>Gets the symbology.</summary>
    public string Symbology { get; init; } = "gs1-128";

    /// <summary>Gets the format: svg or png.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the SVG markup or the base64 PNG.</summary>
    public string Content { get; init; } = string.Empty;
}
