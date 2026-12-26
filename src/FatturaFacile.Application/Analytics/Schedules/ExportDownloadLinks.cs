// <copyright file="ExportDownloadLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The signed, expiring links of the stored files. The signature carries the company and the run.</summary>
/// <param name="protector">The secret protector.</param>
/// <param name="time">The clock.</param>
public sealed class ExportDownloadLinks(ISecretProtector protector, TimeProvider time)
{
    private const string Purpose = "analytics-export";

    /// <summary>Gets how long a link works.</summary>
    public static TimeSpan Lifetime { get; } = TimeSpan.FromDays(7);

    /// <summary>The path of a file.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="runId">The run.</param>
    /// <returns>The signed path.</returns>
    public string Create(Guid tenantId, Guid runId)
    {
        var expires = time.GetUtcNow().Add(Lifetime).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var signature = protector.Protect($"{Purpose}|{tenantId:N}|{runId:N}|{expires}");
        return $"/api/v1/report-downloads/analytics/{runId:D}?signature={Uri.EscapeDataString(signature)}";
    }

    /// <summary>Checks a signature.</summary>
    /// <param name="runId">The run the link names.</param>
    /// <param name="signature">The signature.</param>
    /// <returns>The company, or null when the link is altered or expired.</returns>
    public Guid? Validate(Guid runId, string? signature)
    {
        if (string.IsNullOrEmpty(signature) || signature.Length > 2000)
        {
            return null;
        }

        string plain;
        try
        {
            plain = protector.Unprotect(signature);
        }
        catch (CryptographicException)
        {
            return null;
        }

        var parts = plain.Split('|');
        if (parts.Length != 4 || !Names(parts, runId) || !Guid.TryParseExact(parts[1], "N", out var tenantId))
        {
            return null;
        }

        var alive = long.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var expires)
            && expires >= time.GetUtcNow().ToUnixTimeSeconds();
        return alive ? tenantId : null;
    }

    private static bool Names(string[] parts, Guid runId) =>
        string.Equals(parts[0], Purpose, StringComparison.Ordinal)
        && string.Equals(parts[2], runId.ToString("N"), StringComparison.Ordinal);
}
