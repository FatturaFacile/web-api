// <copyright file="VlmDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// A vertical lift module (Laravel "VlmDeviceResource"). The gateway token and the callback secret are never shown; the secret is
/// returned once, when it is created or rotated.
/// </summary>
/// <param name="Id">The lift.</param>
/// <param name="WarehouseId">The warehouse the lift stands in.</param>
/// <param name="WarehouseZoneId">The zone the lift serves.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Vendor">The maker: "modula", "kardex" or "haenel".</param>
/// <param name="EndpointUrl">The gateway endpoint.</param>
/// <param name="Status">What the last contact with the gateway said: "offline", "idle", "busy" or "error".</param>
/// <param name="IsActive">Whether the lift takes requests.</param>
/// <param name="Settings">The gateway overrides.</param>
/// <param name="HasAuthToken">Whether a gateway token is stored.</param>
/// <param name="HasCallbackSecret">Whether a callback secret is stored.</param>
/// <param name="CallbackUrl">The path the gateway reports to, relative to the host of the API.</param>
/// <param name="LastSeenAt">When the gateway was last heard.</param>
/// <param name="LastError">The last gateway error.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse in brief.</param>
/// <param name="Zone">The zone in brief.</param>
/// <param name="CreatedAt">When the lift was registered.</param>
/// <param name="UpdatedAt">When the lift last changed.</param>
public sealed record VlmDeviceDto(
    Guid Id,
    Guid WarehouseId,
    Guid? WarehouseZoneId,
    string Code,
    string Name,
    string Vendor,
    string? EndpointUrl,
    string Status,
    bool IsActive,
    JsonNode? Settings,
    bool HasAuthToken,
    bool HasCallbackSecret,
    string CallbackUrl,
    DateTime? LastSeenAt,
    string? LastError,
    string? Notes,
    WmsRefDto? Warehouse,
    WmsRefDto? Zone,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
