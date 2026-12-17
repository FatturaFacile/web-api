// <copyright file="SetCalendarExceptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Writes a dated exception and returns the resulting day.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="exceptions">The exceptions.</param>
/// <param name="planner">The planner.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetCalendarExceptionCommandHandler(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingCalendarDay> exceptions,
    WorkCenterCapacityPlanner planner,
    IUnitOfWork unitOfWork) : IRequestHandler<SetCalendarExceptionCommand, CapacityDayDto>
{
    /// <inheritdoc/>
    public Task<CapacityDayDto> Handle(SetCalendarExceptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CapacityDayDto> HandleCoreAsync(SetCalendarExceptionCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var date = request.CalendarDate.Value!.Value;
        var exception = (await exceptions.ListAsync(e => e.WorkCenterId == center.Id && e.CalendarDate == date, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (exception is null)
        {
            exception = new ManufacturingCalendarDay { WorkCenterId = center.Id, CalendarDate = date };
            await exceptions.AddAsync(exception, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            exceptions.Update(exception);
        }

        exception.AvailableHours = MasterDataRules.Round(request.AvailableHours.Value!.Value);
        exception.Reason = request.Reason.Value;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await planner.ListAsync(center, date, date, cancellationToken).ConfigureAwait(false))[0];
    }
}
