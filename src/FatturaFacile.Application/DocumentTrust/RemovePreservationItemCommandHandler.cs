// <copyright file="RemovePreservationItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="RemovePreservationItemCommand"/>: the copy of the document in the vault is destroyed once the change is saved.</summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="vault">The vault.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemovePreservationItemCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    TrustAccess access,
    TrustAudit audit,
    IDmsVault vault,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemovePreservationItemCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemovePreservationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemovePreservationItemCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var package = await packages.GetByIdAsync(request.PackageId, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Open, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotOpen();
        }

        var packageId = package.Id;
        var rows = await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false);
        var item = rows.FirstOrDefault(i => i.Id == request.ItemId) ?? throw TrustErrors.ItemNotFound();
        items.Remove(item);
        package.ItemsCount = rows.Count - 1;
        package.TotalBytes = rows.Where(i => i.Id != item.Id).Sum(i => i.SizeBytes);
        packages.Update(package);
        await audit.AppendPackageAsync(
            TrustAudit.ItemRemoved,
            package,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["source_id"] = item.SourceId, ["sequence"] = item.Sequence },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await vault.DeleteAsync(item.StoragePath).ConfigureAwait(false);
        return Unit.Value;
    }
}
