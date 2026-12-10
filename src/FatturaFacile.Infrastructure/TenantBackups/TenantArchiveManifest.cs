// <copyright file="TenantArchiveManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// The "manifest.json" of an archive: what it holds and the checksum of the data, signed by the server (Laravel "manifest.json").
/// </summary>
public sealed class TenantArchiveManifest
{
    /// <summary>Gets or sets the version of the archive format.</summary>
    [JsonPropertyName("format_version")]
    public int FormatVersion { get; set; }

    /// <summary>Gets or sets the tenant the archive belongs to.</summary>
    [JsonPropertyName("tenant_id")]
    public string? TenantId { get; set; }

    /// <summary>Gets or sets when the archive was generated (UTC, ISO 8601).</summary>
    [JsonPropertyName("generated_at")]
    public string? GeneratedAt { get; set; }

    /// <summary>Gets or sets the number of rows of every table.</summary>
    [JsonPropertyName("tables")]
    public IDictionary<string, int>? Tables { get; set; }

    /// <summary>Gets or sets the files of the archive (none yet).</summary>
    [JsonPropertyName("files")]
    public IList<string>? Files { get; set; }

    /// <summary>Gets or sets the SHA-256 of the data file, in hexadecimal.</summary>
    [JsonPropertyName("data_sha256")]
    public string? DataSha256 { get; set; }
}
