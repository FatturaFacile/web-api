// <copyright file="SetWorkCenterCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Replaces the weekly calendar, updating the weekdays already present.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SetWorkCenterCalendarCommandHandler(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingWorkCenterShift> shifts,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SetWorkCenterCalendarCommand, WorkCenterDto>
{
    /// <inheritdoc/>
    public Task<WorkCenterDto> Handle(SetWorkCenterCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkCenterDto> HandleCoreAsync(SetWorkCenterCalendarCommand request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var existing = (await shifts.ListAsync(s => s.WorkCenterId == center.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Weekday);
        var saved = new List<ManufacturingWorkCenterShift>();
        foreach (var day in request.Days.Value!)
        {
            var weekday = day.Weekday.Value!.Value;
            if (existing.Remove(weekday, out var shift))
            {
                shifts.Update(shift);
            }
            else
            {
                shift = new ManufacturingWorkCenterShift { WorkCenterId = center.Id, Weekday = weekday };
                await shifts.AddAsync(shift, cancellationToken).ConfigureAwait(false);
            }

            shift.AvailableHours = MasterDataRules.Round(day.AvailableHours.Value!.Value);
            saved.Add(shift);
        }

        foreach (var stale in existing.Values)
        {
            shifts.Remove(stale);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkCenterDto>(center) with { Shifts = [.. saved.OrderBy(s => s.Weekday).Select(mapper.Map<WorkCenterShiftDto>)] };
    }
}
