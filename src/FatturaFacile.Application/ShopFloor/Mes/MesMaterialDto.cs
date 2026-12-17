// <copyright file="MesMaterialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>A consumed lot.</summary>
public sealed record MesMaterialDto
{
    /// <summary>Gets the consumption.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the component.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotCode { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime ConsumedAt { get; init; }
}
