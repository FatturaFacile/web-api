// <copyright file="DeleteWorkCenterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Deletes a work center and its calendar.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="operations">The routing operations.</param>
/// <param name="machines">The machines.</param>
/// <param name="shifts">The weekly calendar.</param>
/// <param name="exceptions">The dated exceptions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWorkCenterCommandHandler(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingOperation> operations,
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingWorkCenterShift> shifts,
    IRepository<ManufacturingCalendarDay> exceptions,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteWorkCenterCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWorkCenterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var id = center.Id;
        if (await centers.AnyAsync(c => c.ParentWorkCenterId == id, cancellationToken).ConfigureAwait(false)
            || await machines.AnyAsync(m => m.WorkCenterId == id, cancellationToken).ConfigureAwait(false)
            || await operations.AnyAsync(o => o.WorkCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.WorkCenterInUse();
        }

        foreach (var shift in await shifts.ListAsync(s => s.WorkCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            shifts.Remove(shift);
        }

        foreach (var exception in await exceptions.ListAsync(e => e.WorkCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            exceptions.Remove(exception);
        }

        centers.Remove(center);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
