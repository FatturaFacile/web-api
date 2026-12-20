// <copyright file="ClosePreservationPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="ClosePreservationPackageCommand"/>: the manifest lists every document with its hash, the SHA-256 of the manifest
/// seals the package and the default retention starts; no time stamp is requested (the settings of the module come with T1-213).
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ClosePreservationPackageCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    TrustAccess access,
    PreservationPackagePresenter presenter,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ClosePreservationPackageCommand, PreservationPackageDto>
{
    /// <inheritdoc/>
    public Task<PreservationPackageDto> Handle(ClosePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationPackageDto> HandleCoreAsync(ClosePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        var userId = access.RequireUser();
        var package = await packages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Open, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotOpen();
        }

        var packageId = package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        if (rows.Count == 0)
        {
            throw TrustErrors.PackageEmpty();
        }

        var now = clock.UtcNow;
        package.ManifestJson = PreservationManifest.Build(package, rows);
        package.PackageHash = PreservationManifest.HashOf(package.ManifestJson);
        package.ItemsCount = rows.Count;
        package.TotalBytes = rows.Sum(i => i.SizeBytes);
        package.Status = PreservationPackageStatuses.Closed;
        package.ClosedAt = now;
        package.ClosedBy = userId;
        package.RetentionYears = PreservationRetention.DefaultYears;
        package.RetentionSource = PreservationRetention.DefaultSource;
        package.RetentionUntil = PreservationRetention.Until(package.PeriodTo, DateOnly.FromDateTime(now));
        packages.Update(package);
        await audit.AppendPackageAsync(
            TrustAudit.PackageClosed,
            package,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationPackageStatuses.Open },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["status"] = package.Status,
                ["items"] = package.ItemsCount,
                ["package_hash"] = package.PackageHash,
                ["retention_until"] = package.RetentionUntil.Value.ToString("O", CultureInfo.InvariantCulture),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(package, cancellationToken).ConfigureAwait(false);
    }
}
