// <copyright file="PlacePreservationHoldCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="PlacePreservationHoldCommand"/>: owners and administrators hold a package that was not disposed of and is not held yet.</summary>
/// <param name="packages">The packages.</param>
/// <param name="holds">The legal holds.</param>
/// <param name="access">Who may do what.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PlacePreservationHoldCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationPackageHold> holds,
    TrustAccess access,
    TrustAudit audit,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PlacePreservationHoldCommand, PreservationHoldDto>
{
    /// <inheritdoc/>
    public Task<PreservationHoldDto> Handle(PlacePreservationHoldCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationHoldDto> HandleCoreAsync(PlacePreservationHoldCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var package = await packages.GetByIdAsync(request.PackageId, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (string.Equals(package.Status, PreservationPackageStatuses.Disposed, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageDisposed();
        }

        var packageId = package.Id;
        if (await holds.AnyAsync(h => h.PackageId == packageId && h.ReleasedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw TrustErrors.HoldActive();
        }

        var hold = new PreservationPackageHold
        {
            PackageId = package.Id,
            Reason = request.Reason!.Trim(),
            PlacedBy = userId,
            PlacedAt = clock.UtcNow,
        };
        await holds.AddAsync(hold, cancellationToken).ConfigureAwait(false);
        await audit.AppendPackageAsync(
            TrustAudit.HoldPlaced,
            package,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = hold.Reason },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PreservationHoldDto>(hold);
    }
}
