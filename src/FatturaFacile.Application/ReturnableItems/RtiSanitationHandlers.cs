// <copyright file="RtiSanitationHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Sanitation queue and cycles.</summary>
/// <param name="units">Serialized units of the company.</param>
/// <param name="cycles">Sanitation cycles of the company.</param>
/// <param name="sanitation">The sanitation.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="calendar">Calendar of the company.</param>
/// <param name="clock">Supplies the current time.</param>
public sealed class RtiSanitationHandlers(
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiSanitationCycle> cycles,
    RtiSanitationService sanitation,
    RtiViews views,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
    : IRequestHandler<ListRtiSanitationQueueQuery, GridPagedResult<RtiUnitDto>>,
    IRequestHandler<ListRtiCyclesQuery, GridPagedResult<RtiCycleDto>>,
    IRequestHandler<OpenRtiCycleCommand, RtiCycleDto>,
    IRequestHandler<StartRtiCycleCommand, RtiCycleDto>,
    IRequestHandler<CompleteRtiCycleCommand, RtiCycleDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RtiUnitDto>> Handle(ListRtiSanitationQueueQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiCycleDto>> Handle(ListRtiCyclesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = cycles.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(c => c.Status == request.Status);
        }

        if (request.UnitId is { } unit)
        {
            query = query.Where(c => c.UnitId == unit);
        }

        return views.PageAsync(query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id), request.Page, request.PerPage, RtiCycleDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiCycleDto> Handle(OpenRtiCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiCycleDto> Handle(StartRtiCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiCycleDto> Handle(CompleteRtiCycleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RtiSerializedUnit> UnitAsync(Guid id, CancellationToken cancellationToken) =>
        await units.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("UNIT_NOT_FOUND");

    private async Task<RtiSanitationCycle> CycleAsync(Guid id, CancellationToken cancellationToken) =>
        await cycles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("CYCLE_NOT_FOUND");

    private async Task<GridPagedResult<RtiUnitDto>> HandleCoreAsync(ListRtiSanitationQueueQuery request, CancellationToken cancellationToken)
    {
        var horizon = (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).AddDays(Math.Clamp(request.DueWithinDays ?? 30, 0, 3650));
        string[] waiting = [RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.InSanitation, RtiVocabulary.QuarantinedIncompatible, RtiVocabulary.InspectionExpired];
        string[] retired = [RtiVocabulary.LostBilled, RtiVocabulary.Scrapped];
        var query = units.Query().Where(u => waiting.Contains(u.Status) || (u.NextInspectionDueOn <= horizon && !retired.Contains(u.Status)));
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(u => u.Status == request.Status);
        }

        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(u => u.ContainerTypeId == typeId);
        }

        return await views.PageAsync(query.OrderBy(u => u.LastMovementOn).ThenBy(u => u.SerialNumber), request.Page, request.PerPage, RtiUnitDto.From, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiCycleDto> HandleCoreAsync(OpenRtiCycleCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var unit = await UnitAsync(input.RtiSerializedUnitId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        if (RtiVocabulary.IsOutside(unit.Status))
        {
            throw RtiViolations.Rule("UNIT_NOT_IN_HOUSE", ("serial_number", unit.SerialNumber), ("status", unit.Status));
        }

        if (await cycles.AnyAsync(c => c.UnitId == unit.Id && (c.Status == RtiVocabulary.Scheduled || c.Status == RtiVocabulary.InProgress), cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Rule("CYCLE_ALREADY_OPEN", ("serial_number", unit.SerialNumber));
        }

        var start = input.Start ?? true;
        var residue = string.Join(" / ", new[] { unit.LastHazardClass, unit.AllergenFlags }.Where(p => !string.IsNullOrEmpty(p)));
        var cycle = new RtiSanitationCycle
        {
            UnitId = unit.Id,
            CycleType = input.CycleType!,
            Status = start ? RtiVocabulary.InProgress : RtiVocabulary.Scheduled,
            PreviousProductId = input.PreviousProductId ?? unit.LastProductId,
            PreviousHazardOrAllergen = input.PreviousHazardOrAllergen ?? (residue.Length == 0 ? null : residue),
            StartedAt = start ? clock.UtcNow : null,
            PerformedBy = input.PerformedBy,
            Notes = input.Notes,
        };
        await cycles.AddAsync(cycle, cancellationToken).ConfigureAwait(false);
        if (start)
        {
            UnitLifecycle.MoveTo(unit, RtiVocabulary.InSanitation);
            units.Update(unit);
        }

        return RtiCycleDto.From(cycle);
    }

    private async Task<RtiCycleDto> HandleCoreAsync(StartRtiCycleCommand request, CancellationToken cancellationToken)
    {
        var cycle = await CycleAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(cycle.Status, RtiVocabulary.Scheduled, StringComparison.Ordinal))
        {
            throw RtiViolations.Rule("CYCLE_NOT_OPEN", ("status", cycle.Status));
        }

        var unit = await UnitAsync(cycle.UnitId, cancellationToken).ConfigureAwait(false);
        UnitLifecycle.MoveTo(unit, RtiVocabulary.InSanitation);
        units.Update(unit);
        cycle.Status = RtiVocabulary.InProgress;
        cycle.StartedAt = clock.UtcNow;
        cycles.Update(cycle);
        return RtiCycleDto.From(cycle);
    }

    private async Task<RtiCycleDto> HandleCoreAsync(CompleteRtiCycleCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var cycle = await CycleAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RtiVocabulary.Among(cycle.Status, RtiVocabulary.Scheduled, RtiVocabulary.InProgress))
        {
            throw RtiViolations.Rule("CYCLE_NOT_OPEN", ("status", cycle.Status));
        }

        var passed = string.Equals(input.Outcome, RtiVocabulary.Passed, StringComparison.Ordinal);
        if (passed && RtiVocabulary.IsInspection(cycle.CycleType) && string.IsNullOrWhiteSpace(input.CertificateNumber))
        {
            throw RtiViolations.Rule("CERTIFICATE_REQUIRED");
        }

        var unit = await UnitAsync(cycle.UnitId, cancellationToken).ConfigureAwait(false);
        var type = await views.TypeAsync(unit.ContainerTypeId, cancellationToken).ConfigureAwait(false);
        cycle.Status = input.Outcome!;
        cycle.CompletedAt = input.CompletedAt ?? clock.UtcNow;
        cycle.StartedAt ??= cycle.CompletedAt;
        cycle.CertificateNumber = input.CertificateNumber ?? cycle.CertificateNumber;
        cycle.PerformedBy = input.PerformedBy ?? cycle.PerformedBy;
        cycle.Notes = input.Notes ?? cycle.Notes;
        sanitation.ApplyOutcome(unit, type, cycle, passed, input.NextInspectionValidUntil);
        units.Update(unit);
        cycles.Update(cycle);
        return RtiCycleDto.From(cycle);
    }
}
