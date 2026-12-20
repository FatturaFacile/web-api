// <copyright file="DeletePreservationPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="DeletePreservationPackageCommand"/>: only an open package that is under no legal hold can go; its documents are
/// removed and their vault copies are destroyed once the change is saved.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents.</param>
/// <param name="holds">The legal holds.</param>
/// <param name="access">Who may do what.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="vault">The vault.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePreservationPackageCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    IRepository<PreservationPackageHold> holds,
    TrustAccess access,
    TrustAudit audit,
    IDmsVault vault,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePreservationPackageCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var package = await packages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Open, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotOpen();
        }

        var packageId = package.Id;
        if (await holds.AnyAsync(h => h.PackageId == packageId && h.ReleasedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw TrustErrors.PackageHeld();
        }

        var rows = await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            items.Remove(row);
        }

        packages.Remove(package);
        await audit.AppendPackageAsync(
            TrustAudit.PackageDeleted,
            package,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = package.Name, ["items"] = rows.Count },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await vault.DeleteAsync(row.StoragePath).ConfigureAwait(false);
        }

        return Unit.Value;
    }
}
