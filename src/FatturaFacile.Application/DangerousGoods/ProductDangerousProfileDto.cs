// <copyright file="ProductDangerousProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The dangerous goods profile of a product.</summary>
public sealed record ProductDangerousProfileDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ProductId value.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets a value indicating whether the IsDangerousGood value.</summary>
    public bool IsDangerousGood { get; init; }

    /// <summary>Gets the AdrUnCatalogId value.</summary>
    public Guid? AdrUnCatalogId { get; init; }

    /// <summary>Gets the CatalogEntry value.</summary>
    public AdrUnCatalogEntryDto? CatalogEntry { get; init; }

    /// <summary>Gets the CustomTechnicalNameIt value.</summary>
    public string? CustomTechnicalNameIt { get; init; }

    /// <summary>Gets the CustomTechnicalNameDe value.</summary>
    public string? CustomTechnicalNameDe { get; init; }

    /// <summary>Gets the CustomTechnicalNameFr value.</summary>
    public string? CustomTechnicalNameFr { get; init; }

    /// <summary>Gets the CustomTechnicalNameEn value.</summary>
    public string? CustomTechnicalNameEn { get; init; }

    /// <summary>Gets the NetExplosiveMassKg value.</summary>
    public decimal? NetExplosiveMassKg { get; init; }

    /// <summary>Gets the DensityKgL value.</summary>
    public decimal? DensityKgL { get; init; }

    /// <summary>Gets the ContentPerUnit value.</summary>
    public decimal? ContentPerUnit { get; init; }

    /// <summary>Gets the ContentUnit value.</summary>
    public string? ContentUnit { get; init; }

    /// <summary>Gets a value indicating whether the IsLimitedQuantity value.</summary>
    public bool IsLimitedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the IsExceptedQuantity value.</summary>
    public bool IsExceptedQuantity { get; init; }

    /// <summary>Gets the GhsPictograms value.</summary>
    public IReadOnlyList<string> GhsPictograms { get; init; } = [];

    /// <summary>Gets the SignalWord value.</summary>
    public string SignalWord { get; init; } = string.Empty;

    /// <summary>Gets the HazardStatements value.</summary>
    public IReadOnlyList<string> HazardStatements { get; init; } = [];

    /// <summary>Gets the PrecautionaryStatements value.</summary>
    public IReadOnlyList<string> PrecautionaryStatements { get; init; } = [];

    /// <summary>Gets the UfiCode value.</summary>
    public string? UfiCode { get; init; }

    /// <summary>Gets the SwissRpcSzid value.</summary>
    public string? SwissRpcSzid { get; init; }

    /// <summary>Gets the CasNumbers value.</summary>
    public IReadOnlyList<string> CasNumbers { get; init; } = [];

    /// <summary>Gets the EcNumbers value.</summary>
    public IReadOnlyList<string> EcNumbers { get; init; } = [];

    /// <summary>Gets the StorageClassTrgs510 value.</summary>
    public string? StorageClassTrgs510 { get; init; }

    /// <summary>Gets the SuvaVkfNotes value.</summary>
    public string? SuvaVkfNotes { get; init; }
}
