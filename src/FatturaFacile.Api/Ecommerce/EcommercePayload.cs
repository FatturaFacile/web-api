// <copyright file="EcommercePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ecommerce.Channels;
using FluentValidation;

namespace FatturaFacile.Api.Ecommerce;

/// <summary>
/// Reads the JSON bodies of the e-commerce channels, reporting values of the wrong type with the validation errors.
/// </summary>
public static class EcommercePayload
{
    /// <summary>Reads a new channel.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateEcommerceChannelCommand> CreateAsync(JsonElement body, IValidator<CreateEcommerceChannelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new CreateEcommerceChannelCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a channel.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEcommerceChannelCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateEcommerceChannelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new UpdateEcommerceChannelCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a synchronization request.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="body">The body; an empty body means the default filters.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncEcommerceChannelCommand> SyncAsync(Guid id, JsonElement body, IValidator<SyncEcommerceChannelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncEcommerceChannelCommand(id) { Filters = reader.ReadStringList(body, "filters") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : EcommerceChannelFields =>
        command with
        {
            Name = reader.ReadString(body, "name"),
            Driver = reader.ReadString(body, "driver"),
            ApiUrl = reader.ReadString(body, "api_url"),
            Credentials = reader.ReadStringMap(body, "credentials"),
            WebhookSecret = reader.ReadString(body, "webhook_secret"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SyncStockEnabled = reader.ReadBoolean(body, "sync_stock_enabled"),
            SyncOrdersEnabled = reader.ReadBoolean(body, "sync_orders_enabled"),
            Settings = reader.ReadObject(body, "settings"),
        };
}
