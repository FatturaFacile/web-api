// <copyright file="RegisteredAccessDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>A new reader with its secret, shown only once.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="AreaId">The area.</param>
/// <param name="Name">The name.</param>
/// <param name="DeviceKey">The public key.</param>
/// <param name="Direction">The direction.</param>
/// <param name="IsActive">Whether it is active.</param>
/// <param name="Secret">The secret.</param>
public sealed record RegisteredAccessDeviceDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("area_id")] Guid AreaId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("device_key")] string DeviceKey,
    [property: JsonPropertyName("direction")] string Direction,
    [property: JsonPropertyName("is_active")] bool IsActive,
    [property: JsonPropertyName("secret")] string Secret);
