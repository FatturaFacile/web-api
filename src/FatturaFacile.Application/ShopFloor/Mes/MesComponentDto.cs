// <copyright file="MesComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A component of the order.</summary>
public sealed record MesComponentDto
{
    /// <summary>Gets the component.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the required quantity.</summary>
    public string RequiredQuantity { get; init; } = "0.0000";

    /// <summary>Gets the consumed quantity.</summary>
    public string ConsumedQuantity { get; init; } = "0.0000";

    /// <summary>Gets a value indicating whether it is lot-tracked.</summary>
    public bool LotTracked { get; init; }
}
