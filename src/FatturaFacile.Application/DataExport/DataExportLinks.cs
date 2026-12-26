// <copyright file="DataExportLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.DataExport;

/// <summary>The signed, expiring download links of stored exports. The signature carries the tenant and the export.</summary>
/// <param name="protector">The secret protector.</param>
/// <param name="time">The clock.</param>
public sealed class DataExportLinks(ISecretProtector protector, TimeProvider time)
{
    /// <summary>How long a link works, in minutes.</summary>
    public const int LifetimeMinutes = 60;

    private const string Purpose = "data-export";

    /// <summary>The path of the file of an export.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="jobId">The export.</param>
    /// <returns>The signed path.</returns>
    public string Create(Guid tenantId, Guid jobId)
    {
        var expires = time.GetUtcNow().AddMinutes(LifetimeMinutes).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var signature = protector.Protect($"{Purpose}|{tenantId:N}|{jobId:N}|{expires}");
        return $"/api/v1/export-downloads/{jobId:D}?signature={Uri.EscapeDataString(signature)}";
    }

    /// <summary>Checks a signature.</summary>
    /// <param name="jobId">The export the link names.</param>
    /// <param name="signature">The signature.</param>
    /// <returns>The tenant, or null when the link is altered or expired.</returns>
    public Guid? Validate(Guid jobId, string? signature)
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
        catch (Exception exception) when (exception is CryptographicException or FormatException)
        {
            return null;
        }

        var parts = plain.Split('|');
        if (parts.Length != 4
            || !string.Equals(parts[0], Purpose, StringComparison.Ordinal)
            || !string.Equals(parts[2], jobId.ToString("N"), StringComparison.Ordinal)
            || !Guid.TryParseExact(parts[1], "N", out var tenantId))
        {
            return null;
        }

        var alive = long.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var expires)
            && expires >= time.GetUtcNow().ToUnixTimeSeconds();
        return alive ? tenantId : null;
    }
}
