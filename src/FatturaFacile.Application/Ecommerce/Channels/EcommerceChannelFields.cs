// <copyright file="EcommerceChannelFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// The fields of a channel as received; a field that is not sent keeps its value.
/// </summary>
public abstract record EcommerceChannelFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the platform.</summary>
    public Optional<string?> Driver { get; init; }

    /// <summary>Gets the root URL of the shop API.</summary>
    public Optional<string?> ApiUrl { get; init; }

    /// <summary>Gets the credentials; the sent ones are merged over the stored ones.</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Credentials { get; init; }

    /// <summary>Gets the secret that signs the webhooks; generated on creation when missing.</summary>
    public Optional<string?> WebhookSecret { get; init; }

    /// <summary>Gets whether the channel is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets whether the stock is pushed to the shop.</summary>
    public Optional<bool?> SyncStockEnabled { get; init; }

    /// <summary>Gets whether the orders of the shop are imported.</summary>
    public Optional<bool?> SyncOrdersEnabled { get; init; }

    /// <summary>Gets the settings; the sent ones are merged over the stored ones.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Settings { get; init; }
}
