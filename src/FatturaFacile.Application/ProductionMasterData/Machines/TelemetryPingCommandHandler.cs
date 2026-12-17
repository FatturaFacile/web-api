// <copyright file="TelemetryPingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Records a telemetry ping.</summary>
/// <param name="machines">The machines.</param>
/// <param name="logs">The production counters.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TelemetryPingCommandHandler(
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingOeeLog> logs,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    IMapper mapper) : IRequestHandler<TelemetryPingCommand, MachineDto>
{
    /// <inheritdoc/>
    public Task<MachineDto> Handle(TelemetryPingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MachineDto> HandleCoreAsync(TelemetryPingCommand request, CancellationToken cancellationToken)
    {
        var machine = await machines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.MachineNotFound();
        if (!machine.IsIndustria40Enabled && !machine.IsTransizione50Enabled)
        {
            throw MasterDataErrors.MachineWithoutTelemetry();
        }

        if (!TelemetryKey.Matches(request.TelemetryEndpointKey.Value!, machine.TelemetryKeyHash))
        {
            throw MasterDataErrors.TelemetryKeyMismatch();
        }

        machine.TelemetryLastSeenAt = request.RecordedAt.Value ?? clock.GetUtcNow().UtcDateTime;
        machine.TelemetryStatus = request.Status.Value ?? "online";
        if (request.PeriodStart.Value is { } start && request.PeriodEnd.Value is { } end)
        {
            await logs.AddAsync(
                new ManufacturingOeeLog
                {
                    WorkCenterId = machine.WorkCenterId,
                    MachineId = machine.Id,
                    Source = "telemetry",
                    PeriodStart = start,
                    PeriodEnd = end,
                    UnplannedDowntimeMinutes = request.UnplannedDowntimeMinutes.Value ?? 0m,
                    LossCategory = request.LossCategory.Value,
                    GoodUnits = request.GoodUnits.Value ?? 0m,
                    ScrapUnits = request.ScrapUnits.Value ?? 0m,
                    ReworkUnits = request.ReworkUnits.Value ?? 0m,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MachineDto>(machine);
    }
}
