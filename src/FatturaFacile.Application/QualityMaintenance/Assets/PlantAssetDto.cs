// <copyright file="PlantAssetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>A fixed asset with its plant profile.</summary>
public sealed record PlantAssetDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentAssetId { get; init; }

    /// <summary>Gets the accounting status.</summary>
    public string AssetStatus { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a profile exists.</summary>
    public bool HasProfile { get; init; }

    /// <summary>Gets the criticality.</summary>
    public string Criticality { get; init; } = string.Empty;

    /// <summary>Gets the operational status.</summary>
    public string OperationalStatus { get; init; } = string.Empty;

    /// <summary>Gets the node type.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the manufacturer.</summary>
    public string? Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the running hours.</summary>
    public string OperatingHours { get; init; } = string.Empty;

    /// <summary>Gets the cycle count.</summary>
    public long CycleCount { get; init; }

    /// <summary>Gets the hours meter.</summary>
    public string HoursMeterCode { get; init; } = string.Empty;

    /// <summary>Gets the cycles meter.</summary>
    public string CyclesMeterCode { get; init; } = string.Empty;

    /// <summary>Gets the spare parts.</summary>
    public JsonElement? SpareParts { get; init; }

    /// <summary>Gets the technical specifications.</summary>
    public JsonElement? TechnicalSpecs { get; init; }

    /// <summary>Gets the number of open work orders.</summary>
    public int OpenWorkOrders { get; init; }

    /// <summary>Gets the children, in the tree view.</summary>
    public IReadOnlyList<PlantAssetDto>? Children { get; init; }
}
