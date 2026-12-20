// <copyright file="PreservationPackagePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Builds the views of the packages: the latest integrity check, the day of the disposal and the legal hold.</summary>
/// <param name="verifications">The integrity checks.</param>
/// <param name="disposals">The disposals.</param>
/// <param name="holds">The legal holds.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PreservationPackagePresenter(
    IRepository<PreservationVerification> verifications,
    IRepository<PreservationDisposal> disposals,
    IRepository<PreservationPackageHold> holds,
    IMapper mapper)
{
    /// <summary>Loads what the views of some packages need and returns the function that builds them.</summary>
    /// <param name="packageIds">The packages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The function that builds the view of a package.</returns>
    public Task<Func<PreservationPackage, PreservationPackageDto>> BuilderAsync(IReadOnlyCollection<Guid> packageIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(packageIds);
        return BuilderCoreAsync(packageIds, cancellationToken);
    }

    /// <summary>Builds the view of a package.</summary>
    /// <param name="package">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<PreservationPackageDto> PresentAsync(PreservationPackage package, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        return PresentCoreAsync(package, cancellationToken);
    }

    private async Task<PreservationPackageDto> PresentCoreAsync(PreservationPackage package, CancellationToken cancellationToken)
    {
        var build = await BuilderAsync([package.Id], cancellationToken).ConfigureAwait(false);
        return build(package);
    }

    private async Task<Func<PreservationPackage, PreservationPackageDto>> BuilderCoreAsync(IReadOnlyCollection<Guid> packageIds, CancellationToken cancellationToken)
    {
        var ids = packageIds.ToArray();
        var latest = (await verifications.ListAsync(v => ids.Contains(v.PackageId), cancellationToken).ConfigureAwait(false))
            .GroupBy(v => v.PackageId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(v => v.VerifiedAt).ThenByDescending(v => v.Id).First());
        var disposed = (await disposals.ListAsync(d => ids.Contains(d.PackageId), cancellationToken).ConfigureAwait(false))
            .GroupBy(d => d.PackageId)
            .ToDictionary(g => g.Key, g => g.Max(d => d.ExecutedAt));
        var held = (await holds.ListAsync(h => ids.Contains(h.PackageId) && h.ReleasedAt == null, cancellationToken).ConfigureAwait(false))
            .Select(h => h.PackageId)
            .ToHashSet();
        return package => mapper.Map<PreservationPackageDto>(package) with
        {
            LastVerification = latest.TryGetValue(package.Id, out var verification) ? mapper.Map<PreservationVerificationDto>(verification) : null,
            DisposedAt = disposed.TryGetValue(package.Id, out var executedAt) ? executedAt : null,
            OnLegalHold = held.Contains(package.Id),
        };
    }
}
