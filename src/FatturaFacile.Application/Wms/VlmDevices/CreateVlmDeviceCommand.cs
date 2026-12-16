// <copyright file="CreateVlmDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Registers a vertical lift module ("POST /api/v1/wms/vlm/devices"). The callback secret is issued and shown once.
/// </summary>
public sealed record CreateVlmDeviceCommand : ICommand<VlmDeviceCreatedDto>, IVlmDeviceBody
{
    /// <summary>Gets the warehouse the lift stands in.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <inheritdoc />
    public Optional<string?> Code { get; init; }

    /// <inheritdoc />
    public Optional<string?> Name { get; init; }

    /// <inheritdoc />
    public Optional<string?> Vendor { get; init; }

    /// <inheritdoc />
    public Optional<string?> EndpointUrl { get; init; }

    /// <inheritdoc />
    public Optional<string?> AuthToken { get; init; }

    /// <inheritdoc />
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc />
    public Optional<JsonElement?> Settings { get; init; }

    /// <inheritdoc />
    public Optional<string?> Notes { get; init; }
}
