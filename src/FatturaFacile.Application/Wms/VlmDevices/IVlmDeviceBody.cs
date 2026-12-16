// <copyright file="IVlmDeviceBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// The fields shared by the registration and the update of a vertical lift module.
/// </summary>
public interface IVlmDeviceBody
{
    /// <summary>Gets the zone the lift serves.</summary>
    public Optional<Guid?> WarehouseZoneId { get; }

    /// <summary>Gets the code, unique in the warehouse.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the maker.</summary>
    public Optional<string?> Vendor { get; }

    /// <summary>Gets the gateway endpoint.</summary>
    public Optional<string?> EndpointUrl { get; }

    /// <summary>Gets the gateway token.</summary>
    public Optional<string?> AuthToken { get; }

    /// <summary>Gets a value indicating whether the lift takes requests.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the gateway overrides (paths, operation words, status words), a JSON object.</summary>
    public Optional<JsonElement?> Settings { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
