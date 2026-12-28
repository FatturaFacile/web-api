// <copyright file="SiemClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.Siem;

/// <summary>Derives the platform, the fingerprint and the masked e-mail of a client.</summary>
public static class SiemClient
{
    /// <summary>The platform from the header "X-Client-Platform", else from the user agent.</summary>
    /// <param name="client">The client.</param>
    /// <returns>One of <see cref="Domain.Siem.ClientPlatforms"/>.</returns>
    public static string Platform(ISiemClientContext client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.Header("X-Client-Platform")?.ToUpperInvariant() switch
        {
            "WEB" or "ANGULAR" or "SPA" => Domain.Siem.ClientPlatforms.Web,
            "WPF" or "WPFDESKTOP" or "DESKTOP" => Domain.Siem.ClientPlatforms.WpfDesktop,
            "FLUTTER" or "MOBILE" or "FLUTTERMOBILE" => Domain.Siem.ClientPlatforms.FlutterMobile,
            "API" or "PUBLICAPI" => Domain.Siem.ClientPlatforms.PublicApi,
            _ => FromAgent((client.UserAgent ?? string.Empty).ToUpperInvariant()),
        };
    }

    /// <summary>A stable identifier of the device.</summary>
    /// <param name="client">The client.</param>
    /// <returns>A SHA-256 in hexadecimal.</returns>
    public static string Fingerprint(ISiemClientContext client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var device = Truncate(client.Header("X-Device-Id"), 128);
        var text = string.Join('|', device, client.UserAgent, client.Header("Accept-Language"), Platform(client));
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Masks an e-mail: enough to recognise the account, not enough to harvest addresses.</summary>
    /// <param name="email">The e-mail.</param>
    /// <returns>"j***@example.com", or <see langword="null"/> without e-mail.</returns>
    public static string? MaskEmail(string? email) => string.IsNullOrWhiteSpace(email) ? null : Masked(email);

    /// <summary>Cuts a text to a length.</summary>
    /// <param name="value">The text.</param>
    /// <param name="length">The longest length.</param>
    /// <returns>The cut text.</returns>
    public static string? Truncate(string? value, int length) => value is not null && value.Length > length ? value[..length] : value;

    private static string Masked(string email)
    {
        var value = email.Trim().ToLower(CultureInfo.InvariantCulture);
        var at = value.IndexOf('@', StringComparison.Ordinal);
        return at < 0 ? value[..1] + "***" : value[..Math.Min(1, at)] + "***@" + Truncate(value[(at + 1)..], 120);
    }

    private static string FromAgent(string agent)
    {
        return agent.Contains("WPF", StringComparison.Ordinal) || agent.Contains("FATTURAFACILE-DESKTOP", StringComparison.Ordinal)
            ? Domain.Siem.ClientPlatforms.WpfDesktop
            : FromMobileOrBrowser(agent);
    }

    private static string FromMobileOrBrowser(string agent) =>
        Mentions(agent, "DART/", "FATTURAFACILE-MOBILE", "OKHTTP", "CFNETWORK") ? Domain.Siem.ClientPlatforms.FlutterMobile : FromBrowser(agent);

    private static string FromBrowser(string agent) =>
        agent.Contains("MOZILLA/", StringComparison.Ordinal) ? Domain.Siem.ClientPlatforms.Web : Domain.Siem.ClientPlatforms.PublicApi;

    private static bool Mentions(string agent, params string[] markers) => Array.Exists(markers, marker => agent.Contains(marker, StringComparison.Ordinal));
}
