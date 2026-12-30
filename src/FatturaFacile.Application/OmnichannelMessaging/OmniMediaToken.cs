// <copyright file="OmniMediaToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The temporary credential of a document download: it names one message and an expiry and cannot be forged.</summary>
/// <param name="secrets">The secret protector.</param>
/// <param name="clock">The clock.</param>
public sealed class OmniMediaToken(ISecretProtector secrets, IDateTimeProvider clock)
{
    private const string Purpose = "omni-media";

    /// <summary>Builds the temporary address of the document of a message.</summary>
    /// <param name="publicBase">The public address of the API.</param>
    /// <param name="messageId">The message.</param>
    /// <param name="lifetime">How long the address works.</param>
    /// <returns>The address.</returns>
    public Uri Address(Uri publicBase, Guid messageId, TimeSpan lifetime)
    {
        ArgumentNullException.ThrowIfNull(publicBase);
        var expires = (clock.UtcNow + lifetime).Ticks.ToString(CultureInfo.InvariantCulture);
        var token = secrets.Protect($"{Purpose}|{messageId:N}|{expires}");
        return new Uri($"{publicBase.AbsoluteUri.TrimEnd('/')}/api/v1/webhooks/omnichannel/media/{messageId:D}?token={Uri.EscapeDataString(token)}");
    }

    /// <summary>Whether a token grants the document of a message now.</summary>
    /// <param name="token">The token.</param>
    /// <param name="messageId">The message.</param>
    /// <returns>True when valid.</returns>
    public bool Grants(string? token, Guid messageId)
    {
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        string[] parts;
        try
        {
            parts = secrets.Unprotect(token).Split('|');
        }
        catch (Exception exception) when (exception is CryptographicException or FormatException)
        {
            return false;
        }

        return parts is [Purpose, var id, var expires]
            && string.Equals(id, messageId.ToString("N"), StringComparison.Ordinal)
            && long.TryParse(expires, NumberStyles.None, CultureInfo.InvariantCulture, out var ticks)
            && ticks > clock.UtcNow.Ticks;
    }
}
