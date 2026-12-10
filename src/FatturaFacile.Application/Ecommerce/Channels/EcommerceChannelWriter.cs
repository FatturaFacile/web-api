// <copyright file="EcommerceChannelWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Applies the fields of a create or update request to a channel: credentials and settings are merged over the stored
/// ones and the credentials the driver needs must be present once merged.
/// </summary>
/// <param name="secrets">The secrets of the channels.</param>
public sealed class EcommerceChannelWriter(EcommerceChannelSecrets secrets)
{
    private static readonly IReadOnlyDictionary<string, string[]> RequiredCredentials = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        [EcommerceDrivers.WooCommerce] = ["consumer_key", "consumer_secret"],
        [EcommerceDrivers.Shopify] = ["access_token"],
        [EcommerceDrivers.PrestaShop] = ["api_key"],
    };

    /// <summary>Merges the sent credentials over the stored ones; a null value removes a credential.</summary>
    /// <param name="stored">The stored credentials.</param>
    /// <param name="sent">The sent credentials, or null when none were sent.</param>
    /// <returns>The merged credentials.</returns>
    public static IReadOnlyDictionary<string, string> MergeCredentials(IReadOnlyDictionary<string, string> stored, IReadOnlyDictionary<string, string?>? sent)
    {
        ArgumentNullException.ThrowIfNull(stored);
        var merged = new Dictionary<string, string>(stored, StringComparer.Ordinal);
        foreach (var (key, value) in sent ?? new Dictionary<string, string?>(StringComparer.Ordinal))
        {
            if (value is null)
            {
                _ = merged.Remove(key);
            }
            else
            {
                merged[key] = value;
            }
        }

        return merged;
    }

    /// <summary>Checks that the driver has what it needs to work.</summary>
    /// <param name="driver">The platform.</param>
    /// <param name="credentials">The merged credentials.</param>
    /// <param name="apiUrl">The root URL of the shop API.</param>
    /// <exception cref="Exceptions.RequestValidationException">A required credential or the API URL is missing.</exception>
    public static void RequireWorkingConfiguration(string driver, IReadOnlyDictionary<string, string> credentials, string? apiUrl)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var field in RequiredCredentials.GetValueOrDefault(driver, []).Where(f => !credentials.TryGetValue(f, out var value) || string.IsNullOrEmpty(value)))
        {
            errors[$"credentials.{field}"] = [$"The credential \"{field}\" is required for the {driver} driver."];
        }

        if (string.Equals(driver, EcommerceDrivers.Shopify, StringComparison.Ordinal) && string.IsNullOrEmpty(apiUrl) && !credentials.ContainsKey("shop_domain"))
        {
            errors["credentials.shop_domain"] = [$"The credential \"shop_domain\" is required for the {driver} driver."];
        }

        if ((string.Equals(driver, EcommerceDrivers.WooCommerce, StringComparison.Ordinal) || string.Equals(driver, EcommerceDrivers.PrestaShop, StringComparison.Ordinal)) && string.IsNullOrEmpty(apiUrl))
        {
            errors["api_url"] = ["The channel is missing a required setting: api_url."];
        }

        if (errors.Count > 0)
        {
            throw EcommerceErrors.Invalid(errors);
        }
    }

    /// <summary>Merges the sent settings over the stored ones.</summary>
    /// <param name="stored">The stored settings.</param>
    /// <param name="sent">The sent settings.</param>
    /// <returns>The settings as a JSON object, or null when there are none.</returns>
    public static string? MergeSettings(IReadOnlyDictionary<string, JsonElement> stored, IReadOnlyDictionary<string, JsonElement>? sent)
    {
        ArgumentNullException.ThrowIfNull(stored);
        var merged = new Dictionary<string, JsonElement>(stored, StringComparer.Ordinal);
        foreach (var (key, value) in sent ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
        {
            merged[key] = value;
        }

        return merged.Count == 0 ? null : JsonSerializer.Serialize(merged);
    }

    /// <summary>Applies the sent fields to a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="credentials">The merged credentials.</param>
    public void Apply(EcommerceChannel channel, EcommerceChannelFields fields, IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(credentials);
        if (fields.Name.HasValue)
        {
            channel.Rename(fields.Name.Value!);
        }

        if (fields.Driver.HasValue)
        {
            channel.ChangeDriver(fields.Driver.Value!);
        }

        if (fields.ApiUrl.HasValue)
        {
            channel.SetApiUrl(fields.ApiUrl.Value);
        }

        if (fields.Credentials.HasValue)
        {
            channel.SetProtectedCredentials(secrets.ProtectCredentials(credentials));
        }

        if (fields.WebhookSecret.HasValue)
        {
            channel.SetProtectedWebhookSecret(fields.WebhookSecret.Value is { } secret ? secrets.ProtectSecret(secret) : null);
        }

        channel.SetSwitches(
            fields.IsActive.Value ?? channel.IsActive,
            fields.SyncStockEnabled.Value ?? channel.SyncStockEnabled,
            fields.SyncOrdersEnabled.Value ?? channel.SyncOrdersEnabled);
        if (fields.Settings.HasValue)
        {
            channel.SetSettingsJson(fields.Settings.Value is null ? null : MergeSettings(EcommerceChannelSecrets.ReadSettings(channel), fields.Settings.Value));
        }
    }
}
