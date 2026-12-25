// <copyright file="DeletePerimeterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="DeletePerimeterCommand"/>.</summary>
/// <param name="perimeters">The perimeters.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="rates">The rates.</param>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="eraser">Removes what the perimeter holds.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeletePerimeterCommandHandler(IRepository<GroupPerimeter> perimeters, IRepository<OwnershipNode> nodes, IRepository<PerimeterExchangeRate> rates, PerimeterViews views, PerimeterAuditor auditor, GroupDataEraser eraser, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePerimeterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePerimeterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeletePerimeterCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var rate in await rates.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            rates.Remove(rate);
        }

        foreach (var node in await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            nodes.Remove(node);
        }

        await eraser.ErasePerimeterAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
        perimeters.Remove(perimeter);
        await auditor.RecordAsync(perimeter.Id, "perimeter_deleted", new { code = perimeter.Code }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
