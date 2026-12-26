// <copyright file="WebhookUrlRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The shape a webhook URL must have; the addresses of its host are checked by the transport.</summary>
public static class WebhookUrlRules
{
    /// <summary>The longest URL.</summary>
    public const int MaxLength = 2000;

    private const int HttpsPort = 443;

    private const int FirstUnprivilegedPort = 1024;

    /// <summary>Checks the shape of a URL.</summary>
    /// <param name="url">The URL.</param>
    /// <param name="parsed">The parsed URL when it is acceptable.</param>
    /// <returns>What is wrong, or null.</returns>
    [SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "The text of the user is validated.")]
    public static string? Problem(string? url, out Uri? parsed)
    {
        parsed = null;
        if (string.IsNullOrWhiteSpace(url) || url.Length > MaxLength || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            return "Only https URLs are accepted.";
        }

        if (uri.UserInfo.Length > 0)
        {
            return "The URL must not contain credentials.";
        }

        if (uri.Port is not HttpsPort and < FirstUnprivilegedPort)
        {
            return "The port must be 443 or 1024 and above.";
        }

        parsed = uri;
        return null;
    }
}
