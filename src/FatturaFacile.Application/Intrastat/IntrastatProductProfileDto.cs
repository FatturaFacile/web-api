// <copyright file="IntrastatProductProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>What INTRASTAT needs to know about a product.</summary>
public sealed record IntrastatProductProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the name of the product.</summary>
    public string? ProductName { get; init; }

    /// <summary>Gets whether the product is goods or a service.</summary>
    public string SupplyKind { get; init; } = string.Empty;

    /// <summary>Gets the CN8 code of the goods.</summary>
    public string? Cn8Code { get; init; }

    /// <summary>Gets the net mass of one unit, in kilograms.</summary>
    public decimal? NetMassKg { get; init; }

    /// <summary>Gets the supplementary units in one unit of the product.</summary>
    public decimal? SupplementaryUnitsPerUnit { get; init; }

    /// <summary>Gets the CPA code of the service.</summary>
    public string? ServiceCode { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountryCode { get; init; }

    /// <summary>Gets the province of origin.</summary>
    public string? OriginProvinceCode { get; init; }

    /// <summary>Gets when the profile was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
