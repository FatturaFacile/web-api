// <copyright file="ShippingCarrierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// A shipping carrier (the legacy "ShippingCarrierResource"): the secrets are never part of it, only the names of the settings that
/// hold a value.
/// </summary>
/// <param name="Id">The carrier.</param>
/// <param name="TenantId">The owning tenant (null for a shared carrier).</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Driver">The driver code.</param>
/// <param name="ContractNumber">The contract number.</param>
/// <param name="TrackingUrlTemplate">The tracking URL template.</param>
/// <param name="IsActive">Whether the carrier can be used.</param>
/// <param name="ConfiguredCredentials">The names of the settings that hold a value.</param>
/// <param name="Sender">The address of the sender, if set.</param>
/// <param name="BaseUrl">The base URL of the carrier API, if set.</param>
/// <param name="ServiceCode">The service code, if set.</param>
/// <param name="LabelFormat">The label format, if set.</param>
/// <param name="CreatedAt">When the carrier was created.</param>
public sealed record ShippingCarrierDto(
    Guid Id,
    Guid? TenantId,
    string Code,
    string Name,
    string Driver,
    string? ContractNumber,
    string? TrackingUrlTemplate,
    bool IsActive,
    IReadOnlyList<string> ConfiguredCredentials,
    IReadOnlyDictionary<string, string?>? Sender,
    string? BaseUrl,
    string? ServiceCode,
    string? LabelFormat,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Maps a carrier.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <returns>The DTO.</returns>
    public static ShippingCarrierDto From(ShippingCarrier carrier, JsonObject credentials)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        ArgumentNullException.ThrowIfNull(credentials);
        IReadOnlyDictionary<string, string?>? sender = credentials[CarrierDrivers.SenderKey] is JsonObject address
            ? address.ToDictionary(p => p.Key, p => p.Value?.ToString(), StringComparer.Ordinal)
            : null;
        return new ShippingCarrierDto(
            carrier.Id,
            carrier.TenantId,
            carrier.Code,
            carrier.Name,
            carrier.Driver,
            carrier.ContractNumber,
            carrier.TrackingUrlTemplate,
            carrier.IsActive,
            CarrierCredentialVault.ConfiguredKeys(credentials),
            sender,
            CarrierCredentialVault.Text(credentials, "base_url"),
            CarrierCredentialVault.Text(credentials, "service_code"),
            CarrierCredentialVault.Text(credentials, "label_format"),
            carrier.CreatedAt);
    }
}
