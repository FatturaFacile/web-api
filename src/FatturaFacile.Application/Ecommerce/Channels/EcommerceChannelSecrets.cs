// <copyright file="EcommerceChannelSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Protects and reveals the credentials and the webhook secret of a channel, and turns a channel into the context a
/// driver works with.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class EcommerceChannelSecrets(ISecretProtector protector)
{
    /// <summary>The length of a generated webhook secret.</summary>
    public const int GeneratedSecretLength = 40;

    private const string SecretAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Generates a webhook secret.</summary>
    /// <returns>A random alphanumeric secret.</returns>
    public static string GenerateWebhookSecret() => RandomNumberGenerator.GetString(SecretAlphabet, GeneratedSecretLength);

    /// <summary>Reads the settings of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The settings, detached from the document.</returns>
    public static IReadOnlyDictionary<string, JsonElement> ReadSettings(EcommerceChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return ParseSettings(channel.SettingsJson);
    }

    /// <summary>Reads a settings document.</summary>
    /// <param name="json">The JSON object, or null.</param>
    /// <returns>The settings, detached from the document.</returns>
    public static IReadOnlyDictionary<string, JsonElement> ParseSettings(string? json)
    {
        Dictionary<string, JsonElement> empty = [with(StringComparer.Ordinal)];
        return string.IsNullOrWhiteSpace(json) || JsonNode.Parse(json) is not JsonObject
            ? empty
            : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? empty;
    }

    /// <summary>Protects credentials for storage.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The protected JSON object.</returns>
    public string ProtectCredentials(IReadOnlyDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return protector.Protect(JsonSerializer.Serialize(credentials));
    }

    /// <summary>Protects a webhook secret for storage.</summary>
    /// <param name="secret">The secret.</param>
    /// <returns>The protected secret.</returns>
    public string ProtectSecret(string secret)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        return protector.Protect(secret);
    }

    /// <summary>Reveals the credentials of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The credentials.</returns>
    public IReadOnlyDictionary<string, string> RevealCredentials(EcommerceChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        var json = protector.Unprotect(channel.ProtectedCredentials);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [with(StringComparer.Ordinal)];
    }

    /// <summary>Reveals the webhook secret of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The secret, or null when the channel has none.</returns>
    public string? RevealSecret(EcommerceChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return channel.ProtectedWebhookSecret is { } value ? protector.Unprotect(value) : null;
    }

    /// <summary>Builds the context a driver works with.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The context, with the credentials and the secret revealed.</returns>
    public EcommerceChannelContext ContextOf(EcommerceChannel channel)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return new EcommerceChannelContext(channel.Id, channel.Driver, channel.ApiUrl, RevealCredentials(channel), ReadSettings(channel), RevealSecret(channel));
    }
}
