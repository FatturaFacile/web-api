// <copyright file="RecordOeeLogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Handles <see cref="RecordOeeLogCommand"/>.</summary>
/// <param name="logs">The logs.</param>
/// <param name="machines">The machines.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordOeeLogCommandHandler(
    IRepository<ManufacturingOeeLog> logs,
    IRepository<ManufacturingMachine> machines,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordOeeLogCommand, ProductionOeeLogDto>
{
    /// <inheritdoc/>
    public Task<ProductionOeeLogDto> Handle(RecordOeeLogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOeeLogDto> HandleCoreAsync(RecordOeeLogCommand request, CancellationToken cancellationToken)
    {
        var centerId = request.WorkCenterId.Value!.Value;
        if (request.MachineCenterId.Value is { } machineId
            && !await machines.AnyAsync(m => m.Id == machineId && m.WorkCenterId == centerId, cancellationToken).ConfigureAwait(false))
        {
            throw ShopControlErrors.ForeignMachine();
        }

        var log = new ManufacturingOeeLog
        {
            WorkCenterId = centerId,
            MachineId = request.MachineCenterId.Value,
            Source = request.Source.Value ?? "manual",
            PeriodStart = request.PeriodStart.Value!.Value,
            PeriodEnd = request.PeriodEnd.Value!.Value,
            PlannedDowntimeMinutes = MasterDataRules.Round(request.PlannedDowntimeMinutes.Value ?? 0m),
            UnplannedDowntimeMinutes = MasterDataRules.Round(request.UnplannedDowntimeMinutes.Value ?? 0m),
            LossCategory = request.LossCategory.Value,
            GoodUnits = MasterDataRules.Round(request.GoodUnits.Value ?? 0m),
            ScrapUnits = MasterDataRules.Round(request.ScrapUnits.Value ?? 0m),
            ReworkUnits = MasterDataRules.Round(request.ReworkUnits.Value ?? 0m),
            Notes = request.Notes.Value,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProductionOeeLogDto>(log);
    }
}
