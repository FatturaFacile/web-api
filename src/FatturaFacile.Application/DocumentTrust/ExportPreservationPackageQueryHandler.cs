// <copyright file="ExportPreservationPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="ExportPreservationPackageQuery"/>: the package is checked first and a package that is not intact is not
/// exported (409); the archive holds manifest.json, package.sha256 and the files, in sequence.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="logger">The access log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportPreservationPackageQueryHandler(
    IRepository<PreservationPackage> packages,
    PreservationVerifier verifier,
    PreservationAccessLogger logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportPreservationPackageQuery, PreservationExportDto>
{
    /// <summary>The media type of the archive.</summary>
    public const string ContentType = "application/zip";

    /// <inheritdoc/>
    public Task<PreservationExportDto> Handle(ExportPreservationPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string SafeName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string([.. Path.GetFileName(name.Replace('\\', '/')).Select(c => Array.IndexOf(invalid, c) >= 0 ? '_' : c)]);
        return string.IsNullOrWhiteSpace(cleaned) ? "file" : cleaned;
    }

    private static byte[] Archive(PreservationPackage package, IReadOnlyList<PreservationInspectedFile> files)
    {
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(zip, "manifest.json", Encoding.UTF8.GetBytes(package.ManifestJson ?? string.Empty));
            Write(zip, "package.sha256", Encoding.UTF8.GetBytes(package.PackageHash ?? string.Empty));
            foreach (var file in files)
            {
                Write(zip, string.Create(CultureInfo.InvariantCulture, $"files/{file.Item.Sequence:D4}-{SafeName(file.Item.FileName)}"), file.Content.Span);
            }
        }

        return stream.ToArray();
    }

    private static void Write(ZipArchive zip, string name, ReadOnlySpan<byte> content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var target = entry.Open();
        target.Write(content);
    }

    private async Task<PreservationExportDto> HandleCoreAsync(ExportPreservationPackageQuery request, CancellationToken cancellationToken)
    {
        var package = await packages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Closed, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotClosed();
        }

        var inspection = await verifier.InspectAsync(package, cancellationToken).ConfigureAwait(false);
        var verification = await verifier.RecordAsync(package, inspection, PreservationVerificationTriggers.Export, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["result"] = verification.Result, ["items"] = inspection.CheckedItems };
        await logger.RecordAsync(package.Id, PreservationAccessLogger.ExportAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!inspection.IsIntact)
        {
            throw TrustErrors.IntegrityFailed();
        }

        var prefix = (package.PackageHash ?? string.Empty)[..Math.Min(8, package.PackageHash?.Length ?? 0)];
        return new PreservationExportDto(Archive(package, inspection.Files), ContentType, $"preservation-{package.Id:N}-{prefix}.zip");
    }
}
