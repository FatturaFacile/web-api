// <copyright file="ReleasePreservationHoldCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ReleasePreservationHoldCommand"/>: owners and administrators release the hold; a package that is not held answers released: false.</summary>
/// <param name="packages">The packages.</param>
/// <param name="holds">The legal holds.</param>
/// <param name="access">Who may do what.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleasePreservationHoldCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationPackageHold> holds,
    TrustAccess access,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReleasePreservationHoldCommand, PreservationHoldReleaseDto>
{
    /// <inheritdoc/>
    public Task<PreservationHoldReleaseDto> Handle(ReleasePreservationHoldCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationHoldReleaseDto> HandleCoreAsync(ReleasePreservationHoldCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var package = await packages.GetByIdAsync(request.PackageId, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        var packageId = package.Id;
        var active = await holds.ListAsync(h => h.PackageId == packageId && h.ReleasedAt == null, cancellationToken).ConfigureAwait(false);
        if (active.Count == 0)
        {
            return new PreservationHoldReleaseDto(Released: false);
        }

        var now = clock.UtcNow;
        foreach (var hold in active)
        {
            hold.ReleasedAt = now;
            hold.ReleasedBy = userId;
            holds.Update(hold);
        }

        await audit.AppendPackageAsync(
            TrustAudit.HoldReleased,
            package,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["holds"] = active.Count },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PreservationHoldReleaseDto(Released: true);
    }
}
