// <copyright file="ExportPreservationItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the distribution package (PDD) of one document of a sealed batch, after the file was read back and compared with its sealed hash.</summary>
/// <param name="loader">The loader of the documents.</param>
/// <param name="reader">The reader of the files.</param>
/// <param name="logger">The access log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportPreservationItemQueryHandler(
    PreservationItemLoader loader,
    PreservationItemReader reader,
    PreservationAccessLogger logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportPreservationItemQuery, PreservationExportDto>
{
    /// <inheritdoc/>
    public Task<PreservationExportDto> Handle(ExportPreservationItemQuery request, CancellationToken cancellationToken)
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

    private static async Task WriteAsync(ZipArchive zip, string name, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        var target = await entry.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using (target.ConfigureAwait(false))
        {
            await target.WriteAsync(content, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<PreservationExportDto> HandleCoreAsync(ExportPreservationItemQuery request, CancellationToken cancellationToken)
    {
        var loaded = await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var batch = loaded.Batch.RequireSealed().Batch;
        var item = loaded.Item;
        var file = await reader.ReadAsync(item, cancellationToken).ConfigureAwait(false);
        var proof = await loader.ProveAsync(loaded, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["batch_id"] = batch.Id,
            ["item_id"] = item.Id,
            ["result"] = file.IsIntact ? "passed" : "failed",
        };
        await logger.RecordAsync(item.PackageId, PreservationAccessLogger.ExportAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!file.IsIntact)
        {
            throw TrustErrors.IntegrityFailed();
        }

        var description = new
        {
            item_id = item.Id,
            batch_id = batch.Id,
            batch_number = batch.BatchNumber,
            jurisdiction = batch.Jurisdiction,
            sequence = item.Sequence,
            file_name = item.FileName,
            mime_type = item.MimeType,
            size = item.SizeBytes,
            sha256 = item.Sha256,
            document_type = item.DocumentType,
            document_number = item.DocumentNumber,
            document_date = item.DocumentDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            counterpart_name = item.CounterpartName,
            merkle_root = batch.MerkleRootSha256,
            pda_sha256 = batch.PdaSha256,
            leaf_index = proof.LeafIndex,
            leaf_count = proof.LeafCount,
            merkle_proof = proof.Steps,
        };
        var stream = new MemoryStream();
        await using (stream.ConfigureAwait(false))
        {
            var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
            await using (zip.ConfigureAwait(false))
            {
                await WriteAsync(zip, "item.json", Encoding.UTF8.GetBytes(PreservationJson.Write(description)), cancellationToken).ConfigureAwait(false);
                await WriteAsync(zip, "item.sha256", Encoding.UTF8.GetBytes(item.Sha256), cancellationToken).ConfigureAwait(false);
                await WriteAsync(zip, "files/" + SafeName(item.FileName), file.Content, cancellationToken).ConfigureAwait(false);
            }
        }

        var name = string.Create(CultureInfo.InvariantCulture, $"pdd-{batch.BatchNumber}-{item.Sequence:D4}.zip");
        return new PreservationExportDto(stream.ToArray(), ExportPreservationPackageQueryHandler.ContentType, name);
    }
}
