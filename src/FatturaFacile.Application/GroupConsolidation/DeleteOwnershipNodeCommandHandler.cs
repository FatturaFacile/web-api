// <copyright file="DeleteOwnershipNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="DeleteOwnershipNodeCommand"/>.</summary>
/// <param name="nodes">The nodes.</param>
/// <param name="rates">The rates.</param>
/// <param name="views">The views.</param>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="eraser">Removes what the node holds.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeleteOwnershipNodeCommandHandler(IRepository<OwnershipNode> nodes, IRepository<PerimeterExchangeRate> rates, PerimeterViews views, OwnershipNodeViews nodeViews, PerimeterAuditor auditor, GroupDataEraser eraser, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOwnershipNodeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOwnershipNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOwnershipNodeCommand request, CancellationToken cancellationToken)
    {
        var node = await nodeViews.RequireAsync(request.NodeId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(node.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (await nodes.AnyAsync(n => n.ParentNodeId == node.Id, cancellationToken).ConfigureAwait(false))
        {
            throw GroupConsolidationErrors.NodeHasChildren();
        }

        foreach (var rate in await rates.ListAsync(r => r.NodeId == node.Id, cancellationToken).ConfigureAwait(false))
        {
            rates.Remove(rate);
        }

        await eraser.EraseNodeAsync(perimeter.Id, node.Id, cancellationToken).ConfigureAwait(false);
        nodes.Remove(node);
        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "node_deleted", new { code = node.Code, name = node.Name }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
