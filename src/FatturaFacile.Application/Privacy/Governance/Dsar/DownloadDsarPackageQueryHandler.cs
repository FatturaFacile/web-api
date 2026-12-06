// <copyright file="DownloadDsarPackageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="DownloadDsarPackageQuery"/>.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="store">The artifact store.</param>
public sealed class DownloadDsarPackageQueryHandler(IRepository<DsarRequest> requests, IPrivacyArtifactStore store)
    : IRequestHandler<DownloadDsarPackageQuery, DsarPackageFile>
{
    /// <inheritdoc/>
    public Task<DsarPackageFile> Handle(DownloadDsarPackageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DsarPackageFile> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), id);
        var content = dsar.ExportArtifactPath is { } path ? await store.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null;
        return content is null
            ? throw new ConflictException("dsar_package_not_ready", "The package is not ready.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["package_status"] = dsar.PackageStatus })
            : new DsarPackageFile(content, $"dsar_package_{dsar.RequestNumber}.zip");
    }
}
