// <copyright file="CmmsAssetFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>The fields sent to create or change an asset.</summary>
public abstract record CmmsAssetFields
{
    /// <summary>Gets the hierarchy level.</summary>
    public Optional<string?> AssetLevel { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the manufacturer.</summary>
    public Optional<string?> Manufacturer { get; init; }

    /// <summary>Gets the model.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the criticality.</summary>
    public Optional<string?> Criticality { get; init; }

    /// <summary>Gets the operational status.</summary>
    public Optional<string?> OperationalStatus { get; init; }

    /// <summary>Gets the location.</summary>
    public Optional<string?> Location { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<string?> Department { get; init; }

    /// <summary>Gets the barcode.</summary>
    public Optional<string?> Barcode { get; init; }

    /// <summary>Gets the meter type.</summary>
    public Optional<string?> MeterType { get; init; }

    /// <summary>Gets the meter unit.</summary>
    public Optional<string?> MeterUnit { get; init; }

    /// <summary>Gets the manufacture year.</summary>
    public Optional<int?> ManufactureYear { get; init; }

    /// <summary>Gets the installation date.</summary>
    public Optional<DateOnly?> InstallationDate { get; init; }

    /// <summary>Gets the warranty expiry.</summary>
    public Optional<DateOnly?> WarrantyExpiresAt { get; init; }

    /// <summary>Gets the running hours per day.</summary>
    public Optional<decimal?> OperatingHoursPerDay { get; init; }

    /// <summary>Gets the technical specifications.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Specs { get; init; }
}
