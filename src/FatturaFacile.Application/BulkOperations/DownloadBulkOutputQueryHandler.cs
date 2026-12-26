// <copyright file="DownloadBulkOutputQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="DownloadBulkOutputQuery"/>.</summary>
/// <param name="reader">The operation reader.</param>
/// <param name="files">The file store.</param>
/// <param name="guard">The scope guard.</param>
public sealed class DownloadBulkOutputQueryHandler(BulkOperationReader reader, IBulkFileStore files, BulkScopeGuard guard) : IRequestHandler<DownloadBulkOutputQuery, BulkFile>
{
    /// <inheritdoc/>
    public Task<BulkFile> Handle(DownloadBulkOutputQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static EntityNotFoundException Missing() => new("bulk_export_not_found", "There is no file to download.", parameters: null);

    private async Task<BulkFile> HandleCoreAsync(DownloadBulkOutputQuery request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var scope = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson).Scope;
        if (!string.Equals(operation.Type, BulkOperationTypes.Export, StringComparison.Ordinal)
            || operation.OutputPath is null
            || !guard.Covers(operation.EntityType, scope))
        {
            throw Missing();
        }

        var content = await files.ReadAsync(operation.OutputPath, cancellationToken).ConfigureAwait(false) ?? throw Missing();
        var contentType = operation.OutputPath.EndsWith(".xlsx", StringComparison.Ordinal) ? BulkFile.Xlsx : BulkFile.Csv;
        return new BulkFile(content, contentType, operation.FileName!);
    }
}
