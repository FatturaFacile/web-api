// <copyright file="DownloadSafetyDataSheetVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Handles <see cref="DownloadSafetyDataSheetVersionQuery"/> (the legacy "SafetyDataSheetController::download").
/// </summary>
/// <param name="versions">The sheet revisions.</param>
/// <param name="storage">The file storage.</param>
public sealed class DownloadSafetyDataSheetVersionQueryHandler(IRepository<SafetyDataSheetVersion> versions, SafetySheetFileStorage storage)
    : IRequestHandler<DownloadSafetyDataSheetVersionQuery, SafetySheetFile>
{
    /// <inheritdoc/>
    public Task<SafetySheetFile> Handle(DownloadSafetyDataSheetVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetySheetFile> HandleCoreAsync(DownloadSafetyDataSheetVersionQuery query, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(query.VersionId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SafetyDataSheetVersion), query.VersionId);
        return await storage.LoadAsync(version.StoragePath, version.OriginalName, version.MimeType, cancellationToken).ConfigureAwait(false);
    }
}
