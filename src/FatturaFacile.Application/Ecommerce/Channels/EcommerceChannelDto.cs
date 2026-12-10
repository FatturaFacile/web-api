// <copyright file="EcommerceChannelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// A channel as the API shows it: the credentials never leave the API, only their names are listed.
/// </summary>
/// <param name="Id">The channel.</param>
/// <param name="Name">The name.</param>
/// <param name="Driver">The platform.</param>
/// <param name="ApiUrl">The root URL of the shop API.</param>
/// <param name="IsActive">Whether the channel is in use.</param>
/// <param name="SyncStockEnabled">Whether the stock is pushed.</param>
/// <param name="SyncOrdersEnabled">Whether the orders are imported.</param>
/// <param name="LastSyncAt">The last successful order pull.</param>
/// <param name="Settings">The settings.</param>
/// <param name="CredentialKeys">The names of the configured credentials.</param>
/// <param name="CreatedAt">When the channel was created.</param>
public sealed record EcommerceChannelDto(
    Guid Id,
    string Name,
    string Driver,
    string? ApiUrl,
    bool IsActive,
    bool SyncStockEnabled,
    bool SyncOrdersEnabled,
    DateTime? LastSyncAt,
    IReadOnlyDictionary<string, JsonElement> Settings,
    IReadOnlyList<string> CredentialKeys,
    DateTime? CreatedAt)
{
    /// <summary>Gets the path of the public webhook of the channel; the API adds the host to make "webhook_url".</summary>
    [JsonIgnore]
    public string WebhookPath => "/api/v1/webhooks/ecommerce/" + Id.ToString("D");

    /// <summary>Gets the absolute address of the public webhook of the channel.</summary>
    public string? WebhookUrl { get; init; }

    /// <summary>Gets the webhook secret, shown once when the channel is created.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WebhookSecret { get; init; }
}
