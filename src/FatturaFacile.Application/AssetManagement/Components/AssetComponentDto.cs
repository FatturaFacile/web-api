// <copyright file="AssetComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>A part of an asset (Laravel "AssetComponentResource").</summary>
public sealed record AssetComponentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset the component belongs to.</summary>
    public Guid ParentAssetId { get; init; }

    /// <summary>Gets the asset record of the component.</summary>
    public Guid? ComponentAssetId { get; init; }

    /// <summary>Gets the component code.</summary>
    public string ComponentCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the cost allocated to the component, with two decimals.</summary>
    public string? CostAllocation { get; init; }

    /// <summary>Gets the useful life in months.</summary>
    public int? UsefulLifeMonths { get; init; }

    /// <summary>Gets the condition.</summary>
    public string Condition { get; init; } = string.Empty;

    /// <summary>Gets the status: active, replaced, detached or failed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the installation date.</summary>
    public DateOnly? InstalledDate { get; init; }
}
