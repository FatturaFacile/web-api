// <copyright file="DeleteLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="DeleteLotCommand"/>.</summary>
/// <param name="lots">The lots.</param>
/// <param name="views">The perimeters.</param>
/// <param name="lotViews">The lot views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLotCommandHandler(IRepository<InventoryProfitLot> lots, PerimeterViews views, GroupLotViews lotViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLotCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteLotCommand request, CancellationToken cancellationToken)
    {
        var lot = await lotViews.RequireAsync(request.LotId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(lot.PerimeterId, cancellationToken).ConfigureAwait(false);
        lots.Remove(lot);
        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "lot_deleted", new { lot_id = lot.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
