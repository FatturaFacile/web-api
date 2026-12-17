// <copyright file="GetWorkCenterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Reads a work center.</summary>
/// <param name="centers">The centers.</param>
/// <param name="shifts">The weekly calendar.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWorkCenterQueryHandler(IRepository<ManufacturingWorkCenter> centers, IRepository<ManufacturingWorkCenterShift> shifts, IMapper mapper)
    : IRequestHandler<GetWorkCenterQuery, WorkCenterDto>
{
    /// <inheritdoc/>
    public Task<WorkCenterDto> Handle(GetWorkCenterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkCenterDto> HandleCoreAsync(GetWorkCenterQuery request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var week = await shifts.ListAsync(s => s.WorkCenterId == center.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkCenterDto>(center) with { Shifts = [.. week.OrderBy(s => s.Weekday).Select(mapper.Map<WorkCenterShiftDto>)] };
    }
}
