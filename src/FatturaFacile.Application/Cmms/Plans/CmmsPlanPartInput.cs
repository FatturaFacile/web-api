// <copyright file="CmmsPlanPartInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A planned spare part as sent.</summary>
public sealed record CmmsPlanPartInput
{
    /// <summary>Gets the catalogue product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the quantity, one when left out.</summary>
    public decimal? Quantity { get; init; }
}
