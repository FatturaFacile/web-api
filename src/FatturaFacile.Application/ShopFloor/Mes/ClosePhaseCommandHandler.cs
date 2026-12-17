// <copyright file="ClosePhaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mes;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Closes the phase: its times and pieces confirm the operation as completed.</summary>
/// <param name="runner">The runner.</param>
/// <param name="intervals">The intervals.</param>
/// <param name="store">The store.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="operations">The operations.</param>
/// <param name="declarations">The declarations.</param>
public sealed class ClosePhaseCommandHandler(
    MesPhaseRunner runner,
    MesPhaseIntervals intervals,
    ProductionOrderStore store,
    ProductionConfirmationRecorder recorder,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingMesDeclaration> declarations) : IRequestHandler<ClosePhaseCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(ClosePhaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Minutes(long seconds) => ProductionAmounts.Money(seconds / 60m);

    private Task<MesPhaseDto> HandleCoreAsync(ClosePhaseCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.Close, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(ClosePhaseCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.Close, cancellationToken).ConfigureAwait(false);
        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        var order = await store.RequireOpenAsync(phase.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        var operation = await operations.GetByIdAsync(phase.ProductionOrderOperationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        var logs = await intervals.CloseAsync(phase.Id, at, cancellationToken).ConfigureAwait(false);
        var input = await InputAsync(phase.Id, logs, at, request.PostingDate.Value, cancellationToken).ConfigureAwait(false);
        var confirmation = await recorder.RecordAsync(order, operation, input, cancellationToken).ConfigureAwait(false);
        store.Save(order);
        phase.Status = MesPhaseStatus.Closed;
        phase.ResumeTo = null;
        phase.ClosedAt = at;
        phase.ConfirmationId = confirmation.Id;
        runner.Save(phase);
        return phase;
    }

    private async Task<ProductionConfirmationInput> InputAsync(Guid phaseId, IReadOnlyList<ManufacturingMesTimeLog> logs, DateTime at, DateOnly? postingDate, CancellationToken cancellationToken)
    {
        var summary = MesTimeCalculator.Summarize(logs.Select(l => new MesInterval(l.Category, l.OperatorId?.ToString(), l.MachineAttended, l.StartedAt, l.EndedAt)), at);
        var declared = await declarations.ListAsync(d => d.PhaseId == phaseId, cancellationToken).ConfigureAwait(false);
        var reasons = string.Join(", ", declared.Where(d => d.DefectReason is not null).Select(d => MesWire.ToWire(d.DefectReason!.Value)).Distinct(StringComparer.Ordinal));
        return new()
        {
            SetupMinutes = Minutes(summary.SetupSeconds),
            RunMinutes = Minutes(summary.RunSeconds),
            LaborMinutes = Minutes(summary.ManSeconds),
            DowntimeMinutes = Minutes(summary.DowntimeSeconds),
            GoodQuantity = declared.Sum(d => d.GoodQuantity),
            ScrapQuantity = declared.Sum(d => d.ScrapQuantity),
            ScrapReason = reasons.Length > 0 ? reasons : null,
            IsFinal = true,
            PostingDate = postingDate,
        };
    }
}
