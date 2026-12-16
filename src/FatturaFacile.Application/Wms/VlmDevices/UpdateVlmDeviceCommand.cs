// <copyright file="UpdateVlmDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Changes a vertical lift module ("PUT /api/v1/wms/vlm/devices/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record UpdateVlmDeviceCommand(Guid DeviceId) : ICommand<VlmDeviceDto>, IVlmDeviceBody
{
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
