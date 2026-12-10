// <copyright file="EcommerceChannelContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// What a driver needs to talk to a shop: the revealed credentials and secret together with the settings of a channel.
/// </summary>
/// <param name="ChannelId">The channel.</param>
/// <param name="Driver">The platform.</param>
/// <param name="ApiUrl">The root URL of the shop API.</param>
/// <param name="Credentials">The credentials.</param>
/// <param name="Settings">The settings.</param>
/// <param name="WebhookSecret">The secret that signs the webhooks.</param>
public sealed record EcommerceChannelContext(
    Guid ChannelId,
    string Driver,
    string? ApiUrl,
    IReadOnlyDictionary<string, string> Credentials,
    IReadOnlyDictionary<string, JsonElement> Settings,
    string? WebhookSecret)
{
    /// <summary>Gets a credential.</summary>
    /// <param name="key">The name of the credential.</param>
    /// <returns>The credential.</returns>
    /// <exception cref="EcommerceException">The credential is missing.</exception>
    public string Credential(string key) =>
        Credentials.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value)
            ? value
            : throw EcommerceException.Because(EcommerceException.MissingConfiguration, "field", "credentials." + key);

    /// <summary>Gets a setting as text.</summary>
    /// <param name="key">The name of the setting.</param>
    /// <returns>The value, or null when the setting is missing or empty.</returns>
    public string? Setting(string key)
    {
        if (!Settings.TryGetValue(key, out var value) || value.ValueKind is not (JsonValueKind.String or JsonValueKind.Number))
        {
            return null;
        }

        var text = value.ToString();
        return text.Length > 0 ? text : null;
    }

    /// <summary>Gets the root of the shop API, without a trailing slash.</summary>
    /// <returns>The root.</returns>
    /// <exception cref="EcommerceException">The channel has no API URL.</exception>
    public string RequireApiRoot() =>
        string.IsNullOrEmpty(ApiUrl)
            ? throw EcommerceException.Because(EcommerceException.MissingConfiguration, "field", "api_url")
            : ApiUrl.TrimEnd('/');
}
