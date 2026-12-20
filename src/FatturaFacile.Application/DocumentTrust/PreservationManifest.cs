// <copyright file="PreservationManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Writes the manifest of a package and the hash that seals it.</summary>
public static class PreservationManifest
{
    /// <summary>Builds the manifest of a package.</summary>
    /// <param name="package">The package.</param>
    /// <param name="items">The documents of the package.</param>
    /// <returns>The manifest, as JSON.</returns>
    public static string Build(PreservationPackage package, IEnumerable<PreservationItem> items)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(items);
        return PreservationJson.Write(new PreservationManifestDocument(package.DocumentClass, package.Name, package.PeriodFrom, package.PeriodTo, [.. Entries(items)]));
    }

    /// <summary>Lists the manifest entries of documents, in sequence.</summary>
    /// <param name="items">The documents.</param>
    /// <returns>The entries.</returns>
    public static IEnumerable<PreservationManifestEntry> Entries(IEnumerable<PreservationItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.OrderBy(i => i.Sequence).ThenBy(i => i.Id).Select(i => new PreservationManifestEntry(
            i.Sequence,
            i.FileName,
            i.MimeType,
            i.SizeBytes,
            i.Sha256,
            i.DocumentType,
            i.DocumentDate,
            i.DocumentNumber,
            i.CounterpartName,
            i.CounterpartVatNumber,
            i.SourceType,
            i.SourceId));
    }

    /// <summary>Hashes a manifest.</summary>
    /// <param name="manifest">The manifest, as JSON.</param>
    /// <returns>The SHA-256, in lower case hexadecimal.</returns>
    public static string HashOf(string manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(manifest)));
    }
}
