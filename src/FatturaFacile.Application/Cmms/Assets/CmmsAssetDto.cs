// <copyright file="CmmsAssetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>An asset of the maintenance registry.</summary>
public sealed record CmmsAssetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the materialized path.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the depth, from 1.</summary>
    public int Depth { get; init; }

    /// <summary>Gets the hierarchy level.</summary>
    public string AssetLevel { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public string? Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the manufacture year.</summary>
    public int? ManufactureYear { get; init; }

    /// <summary>Gets the installation date.</summary>
    public DateOnly? InstallationDate { get; init; }

    /// <summary>Gets the warranty expiry.</summary>
    public DateOnly? WarrantyExpiresAt { get; init; }

    /// <summary>Gets the criticality.</summary>
    public string Criticality { get; init; } = string.Empty;

    /// <summary>Gets the operational status.</summary>
    public string OperationalStatus { get; init; } = string.Empty;

    /// <summary>Gets the location.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the technical specifications.</summary>
    public JsonElement Specs { get; init; }

    /// <summary>Gets the barcode.</summary>
    public string? Barcode { get; init; }

    /// <summary>Gets the meter type.</summary>
    public string? MeterType { get; init; }

    /// <summary>Gets the meter unit.</summary>
    public string? MeterUnit { get; init; }

    /// <summary>Gets the latest meter reading.</summary>
    public decimal CurrentReading { get; init; }

    /// <summary>Gets the time of the latest reading.</summary>
    public DateTime? LastReadingAt { get; init; }

    /// <summary>Gets the running hours per day.</summary>
    public decimal OperatingHoursPerDay { get; init; }

    /// <summary>Gets the number of direct children.</summary>
    public int ChildrenCount { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the change time.</summary>
    public DateTime? UpdatedAt { get; init; }
}
