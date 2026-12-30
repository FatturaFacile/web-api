// <copyright file="AdrEvaluationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>A line of an ADR evaluation.</summary>
public sealed record AdrEvaluationLineDto
{
    /// <summary>Gets the Key value.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the ProductId value.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the UnNumber value.</summary>
    public string UnNumber { get; init; } = string.Empty;

    /// <summary>Gets the HazardClass value.</summary>
    public string HazardClass { get; init; } = string.Empty;

    /// <summary>Gets the Labels value.</summary>
    public IReadOnlyList<string> Labels { get; init; } = [];

    /// <summary>Gets the PackingGroup value.</summary>
    public string? PackingGroup { get; init; }

    /// <summary>Gets the TransportCategory value.</summary>
    public int TransportCategory { get; init; }

    /// <summary>Gets the TunnelCode value.</summary>
    public string? TunnelCode { get; init; }

    /// <summary>Gets the NetQuantity value.</summary>
    public decimal NetQuantity { get; init; }

    /// <summary>Gets the QuantityBasis value.</summary>
    public string QuantityBasis { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the IsLimitedQuantity value.</summary>
    public bool IsLimitedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the IsExceptedQuantity value.</summary>
    public bool IsExceptedQuantity { get; init; }

    /// <summary>Gets the OfficialDescription value.</summary>
    public string OfficialDescription { get; init; } = string.Empty;
}
