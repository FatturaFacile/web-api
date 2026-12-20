// <copyright file="ClosePreservationPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="ClosePreservationPackageCommand"/>: the package is sealed by <see cref="PreservationPackageSealer"/> (manifest, hash,
/// retention of its class from the settings and the time stamp of the authority of the company).
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="sealer">The sealer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ClosePreservationPackageCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    TrustAccess access,
    PreservationPackageSealer sealer,
    PreservationPackagePresenter presenter,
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

        await sealer.SealAsync(package, rows, userId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(package, cancellationToken).ConfigureAwait(false);
    }
}
