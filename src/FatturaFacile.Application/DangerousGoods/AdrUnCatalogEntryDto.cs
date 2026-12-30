// <copyright file="AdrUnCatalogEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>An entry of the UN catalogue.</summary>
public sealed record AdrUnCatalogEntryDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the CatalogKey value.</summary>
    public string CatalogKey { get; init; } = string.Empty;

    /// <summary>Gets the UnNumber value.</summary>
    public string UnNumber { get; init; } = string.Empty;

    /// <summary>Gets the ProperShippingNameIt value.</summary>
    public string ProperShippingNameIt { get; init; } = string.Empty;

    /// <summary>Gets the ProperShippingNameDe value.</summary>
    public string ProperShippingNameDe { get; init; } = string.Empty;

    /// <summary>Gets the ProperShippingNameFr value.</summary>
    public string ProperShippingNameFr { get; init; } = string.Empty;

    /// <summary>Gets the ProperShippingNameEn value.</summary>
    public string ProperShippingNameEn { get; init; } = string.Empty;

    /// <summary>Gets the HazardClass value.</summary>
    public string HazardClass { get; init; } = string.Empty;

    /// <summary>Gets the ClassificationCode value.</summary>
    public string? ClassificationCode { get; init; }

    /// <summary>Gets the PackingGroup value.</summary>
    public string? PackingGroup { get; init; }

    /// <summary>Gets the Labels value.</summary>
    public IReadOnlyList<string> Labels { get; init; } = [];

    /// <summary>Gets the TunnelRestrictionCode value.</summary>
    public string? TunnelRestrictionCode { get; init; }

    /// <summary>Gets the TransportCategory value.</summary>
    public int TransportCategory { get; init; }

    /// <summary>Gets the QuantityBasis value.</summary>
    public string QuantityBasis { get; init; } = string.Empty;

    /// <summary>Gets the LqMaxQuantity value.</summary>
    public decimal? LqMaxQuantity { get; init; }

    /// <summary>Gets the LqUnit value.</summary>
    public string? LqUnit { get; init; }

    /// <summary>Gets the EqCode value.</summary>
    public string? EqCode { get; init; }

    /// <summary>Gets the SpecialProvisions value.</summary>
    public IReadOnlyList<string> SpecialProvisions { get; init; } = [];

    /// <summary>Gets a value indicating whether the EnvironmentalHazard value.</summary>
    public bool EnvironmentalHazard { get; init; }

    /// <summary>Gets a value indicating whether the RequiresTechnicalName value.</summary>
    public bool RequiresTechnicalName { get; init; }

    /// <summary>Gets a value indicating whether the IsGlobal value.</summary>
    public bool IsGlobal { get; init; }
}
