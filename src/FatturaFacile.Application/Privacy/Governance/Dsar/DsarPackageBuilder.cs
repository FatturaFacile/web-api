// <copyright file="DsarPackageBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Builds the portable data package of a request (Laravel "DsarPortablePackageService"): a ZIP archive with the JSON export
/// of the request and of the personal data held about the subject, and a manifest with the SHA-256 digest of every file.
/// The PDF report of the Laravel package is not produced.
/// </summary>
public sealed class DsarPackageBuilder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true,
    };

    /// <summary>
    /// Builds the archive.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="export">The personal data of the subject.</param>
    /// <param name="generatedAt">The instant of the export (UTC).</param>
    /// <returns>The ZIP content.</returns>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "An injected seam of the generate package handler, replaceable in tests.")]
    public byte[] Build(DsarRequest request, DsarSubjectExport export, DateTime generatedAt)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(export);
        var number = request.RequestNumber;
        var payload = JsonSerializer.SerializeToUtf8Bytes(
            new
            {
                request = new { request.RequestNumber, request.SubjectType, request.SubjectEmail, request.SubjectFullName, request.RequestType, request.ReceivedAt, request.StatutoryDeadlineAt },
                generated_at = generatedAt,
                data = export.Tables,
            },
            Options);
        var exportName = $"dsar_export_{number}.json";
        var manifest = JsonSerializer.SerializeToUtf8Bytes(
            new { algorithm = "SHA-256", files = new Dictionary<string, string>(StringComparer.Ordinal) { [exportName] = Convert.ToHexStringLower(SHA256.HashData(payload)) } },
            Options);
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true, Encoding.UTF8))
        {
            Add(archive, exportName, payload);
            Add(archive, "manifest.sig", manifest);
        }

        return stream.ToArray();
    }

    private static void Add(ZipArchive archive, string name, byte[] content)
    {
        var entry = archive.CreateEntry(name);
        using var target = entry.Open();
        target.Write(content);
    }
}
