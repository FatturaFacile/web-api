// <copyright file="SyncDriverVolumesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>
/// Handles <see cref="SyncDriverVolumesCommand"/>. Only the warehouse movements have a source in the server database: it has no shop floor
/// logs and no payroll profiles, so pools driven by those keep their volume.
/// </summary>
/// <param name="pools">The pools.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncDriverVolumesCommandHandler(
    IRepository<AbcActivityPool> pools, IRepository<CostAllocationDriver> drivers, IRepository<StockMovement> movements, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncDriverVolumesCommand, SyncDriversResultDto>
{
    private const string WarehouseSource = "WMS_MOD051";

    /// <inheritdoc/>
    public Task<SyncDriversResultDto> Handle(SyncDriverVolumesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SyncDriversResultDto> HandleCoreAsync(SyncDriverVolumesCommand request, CancellationToken cancellationToken)
    {
        var from = new DateTime(request.PeriodYear.Value!.Value, request.PeriodMonth.Value!.Value, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddMonths(1);
        var volume = await movements.CountAsync(m => m.ExecutedAt >= from && m.ExecutedAt < to, cancellationToken).ConfigureAwait(false);
        if (volume == 0)
        {
            return new SyncDriversResultDto(0);
        }

        var warehouseDrivers = (await drivers.ListAsync(d => d.SourceModule == WarehouseSource, cancellationToken).ConfigureAwait(false))
            .Select(d => (Guid?)d.Id)
            .ToList();
        var driven = await pools.ListAsync(p => warehouseDrivers.Contains(p.DriverId), cancellationToken).ConfigureAwait(false);
        foreach (var pool in driven)
        {
            pool.TotalDriverVolume = volume;
            pool.CalculatedRatePerDriverUnit = ActivityCostMath.PoolRate(pool.TotalActivityCost, pool.TotalDriverVolume);
            pools.Update(pool);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SyncDriversResultDto(driven.Count);
    }
}
