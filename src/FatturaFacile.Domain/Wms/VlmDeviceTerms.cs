// <copyright file="VlmDeviceTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The editable values of a vertical lift module.
/// </summary>
public sealed record VlmDeviceTerms
{
    /// <summary>Gets the code, unique in the warehouse.</summary>
    public required string Code { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the maker, see <see cref="WmsVlmVendors"/>.</summary>
    public required string Vendor { get; init; }

    /// <summary>Gets the warehouse zone the lift serves.</summary>
    public Guid? WarehouseZoneId { get; init; }

    /// <summary>Gets the gateway endpoint.</summary>
    public string? EndpointUrl { get; init; }

    /// <summary>Gets a value indicating whether the lift takes requests.</summary>
    public bool IsActive { get; init; } = true;

    /// <summary>Gets the gateway overrides (paths, operation words, status words), a JSON object.</summary>
    public string? SettingsJson { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
