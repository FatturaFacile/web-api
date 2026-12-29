// <copyright file="GetMrnLotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetMrnLotQuery"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="movements">The discharges.</param>
/// <param name="views">The lot views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMrnLotQueryHandler(
    IRepository<BondedMrnLot> lots,
    IRepository<CustomsDischargeMovement> movements,
    BondedViews views,
    IMapper mapper)
    : IRequestHandler<GetMrnLotQuery, MrnLotDto>
{
    /// <inheritdoc/>
    public Task<MrnLotDto> Handle(GetMrnLotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrnLotDto> HandleCoreAsync(GetMrnLotQuery request, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BondedWarehouseErrors.LotNotFound();
        var view = (await views.LotsAsync([lot], cancellationToken).ConfigureAwait(false))[0];
        var found = await movements.ListAsync(m => m.MrnLotId == request.Id, cancellationToken).ConfigureAwait(false);
        view.Discharges = mapper.Map<List<DischargeMovementDto>>(found.OrderBy(m => m.DischargeDate).ThenBy(m => m.CreatedAt).ThenBy(m => m.Id).ToList());
        return view;
    }
}
