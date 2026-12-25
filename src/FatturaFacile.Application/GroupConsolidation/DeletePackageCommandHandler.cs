// <copyright file="DeletePackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="DeletePackageCommand"/>.</summary>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="views">The views.</param>
/// <param name="packages">The packages.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeletePackageCommandHandler(OwnershipNodeViews nodeViews, PerimeterViews views, GroupPackageStore packages, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePackageCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeletePackageCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeViews.RequireAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(node.PerimeterId, cancellationToken).ConfigureAwait(false);
        await packages.RemoveAsync(node.Id, cancellationToken).ConfigureAwait(false);
        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "package_deleted", new { node_id = node.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
