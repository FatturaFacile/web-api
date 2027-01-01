// <copyright file="RtiUnitHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Serialized units: register, scan and history.</summary>
/// <param name="units">Serialized units of the company.</param>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="cycles">Sanitation cycles of the company.</param>
/// <param name="custody">Posts the custody movements.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="calendar">Calendar of the company.</param>
public sealed class RtiUnitHandlers(
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiSanitationCycle> cycles,
    RtiCustodyService custody,
    RtiViews views,
    ITenantCalendar calendar)
    : IRequestHandler<ListRtiUnitsQuery, GridPagedResult<RtiUnitDto>>,
    IRequestHandler<GetRtiUnitQuery, RtiUnitDto>,
    IRequestHandler<ScanRtiUnitQuery, RtiScanDto>,
    IRequestHandler<GetRtiUnitTimelineQuery, RtiTimelineDto>,
    IRequestHandler<SaveRtiUnitCommand, RtiUnitDto>,
    IRequestHandler<GenerateRtiUnitsCommand, IReadOnlyList<RtiUnitDto>>,
    IRequestHandler<DeleteRtiUnitCommand, bool>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RtiUnitDto>> Handle(ListRtiUnitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = units.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(u => u.Status == request.Status);
        }

        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(u => u.ContainerTypeId == typeId);
        }

        if (!string.IsNullOrEmpty(request.HolderType))
        {
            query = query.Where(u => u.HolderType == request.HolderType);
        }

        if (request.HolderId is { } holder)
        {
            query = query.Where(u => u.HolderId == holder);
        }

        if (request.WarehouseId is { } warehouse)
        {
            query = query.Where(u => u.WarehouseId == warehouse);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(u => u.SerialNumber.Contains(request.Search) || (u.QrCode != null && u.QrCode.Contains(request.Search)));
        }

        return views.PageAsync(query.OrderBy(u => u.SerialNumber), request.Page, request.PerPage, RtiUnitDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiUnitDto> Handle(GetRtiUnitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiScanDto> Handle(ScanRtiUnitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiTimelineDto> Handle(GetRtiUnitTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiUnitDto> Handle(SaveRtiUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiUnitDto>> Handle(GenerateRtiUnitsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRtiUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RtiSerializedUnit> UnitAsync(Guid id, CancellationToken cancellationToken) =>
        await units.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("UNIT_NOT_FOUND");

    private async Task<RtiContainerType> SerializedTypeAsync(Guid id, CancellationToken cancellationToken)
    {
        var type = await views.TypeAsync(id, cancellationToken).ConfigureAwait(false);
        return string.Equals(type.TrackingMode, RtiVocabulary.Serialized, StringComparison.Ordinal) ? type : throw RtiViolations.Rule("TYPE_NOT_SERIALIZED", ("container_type", type.Code));
    }

    private async Task EnsureFreeAsync(Guid self, string serial, string? qr, string? rfid, CancellationToken cancellationToken)
    {
        if (await units.AnyAsync(u => u.SerialNumber == serial && u.Id != self, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Conflict("SERIAL_EXISTS", ("serial_number", serial));
        }

        if (!string.IsNullOrEmpty(qr) && await units.AnyAsync(u => u.QrCode == qr && u.Id != self, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Conflict("QR_EXISTS", ("qr_code", qr));
        }

        var epc = rfid?.ToUpperInvariant();
        if (!string.IsNullOrEmpty(epc) && await units.AnyAsync(u => u.RfidEpc == epc && u.Id != self, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Conflict("RFID_EXISTS", ("rfid_epc", epc));
        }
    }

    private async Task<RtiSerializedUnit> NewUnitAsync(RtiContainerType type, string serial, RtiUnitInput input, CancellationToken cancellationToken)
    {
        var next = input.NextInspectionDueAt;
        if (next is null && input.LastInspectionAt is { } last && type.InspectionIntervalMonths is { } months)
        {
            next = last.AddMonths(months);
        }

        var unit = new RtiSerializedUnit
        {
            ContainerTypeId = type.Id,
            SerialNumber = serial,
            QrCode = string.IsNullOrEmpty(input.QrCode) ? serial : input.QrCode,
            RfidEpc = string.IsNullOrEmpty(input.RfidEpc) ? null : input.RfidEpc.ToUpperInvariant(),
            WarehouseId = input.WarehouseId,
            LastInspectionOn = input.LastInspectionAt,
            NextInspectionDueOn = next,
            Notes = input.Notes,
        };
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (RtiSanitationService.InspectionOverdue(unit, type, today))
        {
            unit.Status = RtiVocabulary.InspectionExpired;
        }

        await units.AddAsync(unit, cancellationToken).ConfigureAwait(false);
        return unit;
    }

    private async Task<RtiUnitDto> HandleCoreAsync(GetRtiUnitQuery request, CancellationToken cancellationToken) =>
        RtiUnitDto.From(await UnitAsync(request.Id, cancellationToken).ConfigureAwait(false));

    private async Task<RtiScanDto> HandleCoreAsync(ScanRtiUnitQuery request, CancellationToken cancellationToken)
    {
        var unit = await custody.UnitAsync(request.Code, cancellationToken).ConfigureAwait(false);
        var type = await views.TypeAsync(unit.ContainerTypeId, cancellationToken).ConfigureAwait(false);
        string? block = null;
        if (RtiVocabulary.BlocksDispatch(unit.Status))
        {
            block = unit.Status;
        }
        else if (RtiVocabulary.IsOutside(unit.Status))
        {
            block = "already_out";
        }
        else if (RtiSanitationService.InspectionOverdue(unit, type, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)))
        {
            block = "inspection_overdue";
        }

        return new RtiScanDto(RtiUnitDto.From(unit), block is null, block);
    }

    private async Task<RtiTimelineDto> HandleCoreAsync(GetRtiUnitTimelineQuery request, CancellationToken cancellationToken)
    {
        var unit = await UnitAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var moves = await movements.ListAsync(m => m.UnitId == unit.Id, cancellationToken).ConfigureAwait(false);
        var washes = await cycles.ListAsync(c => c.UnitId == unit.Id, cancellationToken).ConfigureAwait(false);
        var events = moves
            .Select(m => new RtiTimelineEventDto("movement", m.MovementDate, m.Id, m.MovementType, m.MovementNumber, Status: null, m.Notes))
            .Concat(washes.Select(c => new RtiTimelineEventDto(
                "cycle",
                (c.CompletedAt ?? c.StartedAt ?? c.CreatedAt) is { } at ? DateOnly.FromDateTime(at) : null,
                c.Id,
                c.CycleType,
                c.CertificateNumber,
                c.Status,
                c.Notes)))
            .OrderBy(e => e.At)
            .ToList();
        var open = moves.FirstOrDefault(m => !m.IsFullyClosed && RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal));
        RtiUnitDemurrageDto? demurrage = null;
        if (open is not null)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var held = DemurrageMath.DaysHeld(open.MovementDate, today);
            demurrage = new RtiUnitDemurrageDto(
                open.MovementNumber,
                open.MovementDate,
                held,
                open.FreeDaysApplied,
                open.GraceDaysApplied,
                open.FreeUntilDate,
                open.FreeDaysApplied + open.GraceDaysApplied - held,
                DemurrageMath.OverdueDays(held, open.FreeDaysApplied, open.GraceDaysApplied),
                DemurrageMath.Amount(1m, DemurrageMath.BillableDays(held, open.FreeDaysApplied, open.GraceDaysApplied, open.DemurrageBilledDays), open.DailyRateApplied),
                open.DailyRateApplied,
                open.Currency);
        }

        return new RtiTimelineDto(RtiUnitDto.From(unit), events, demurrage);
    }

    private async Task<RtiUnitDto> HandleCoreAsync(SaveRtiUnitCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        await views.EnsureWarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        if (request.Id is not { } id)
        {
            var type = await SerializedTypeAsync(input.RtiContainerTypeId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
            await EnsureFreeAsync(Guid.Empty, input.SerialNumber!, input.QrCode, input.RfidEpc, cancellationToken).ConfigureAwait(false);
            var created = await NewUnitAsync(type, input.SerialNumber!, input, cancellationToken).ConfigureAwait(false);
            return RtiUnitDto.From(created);
        }

        var unit = await UnitAsync(id, cancellationToken).ConfigureAwait(false);
        await EnsureFreeAsync(unit.Id, input.SerialNumber ?? unit.SerialNumber, input.QrCode, input.RfidEpc, cancellationToken).ConfigureAwait(false);
        if (input.Status is { } status && !string.Equals(status, unit.Status, StringComparison.Ordinal))
        {
            if (RtiVocabulary.IsOutside(status) || RtiVocabulary.IsOutside(unit.Status))
            {
                throw RtiViolations.Rule("STATUS_MANAGED_BY_CUSTODY", ("serial_number", unit.SerialNumber));
            }

            UnitLifecycle.MoveTo(unit, status);
        }

        unit.SerialNumber = input.SerialNumber ?? unit.SerialNumber;
        unit.QrCode = input.QrCode ?? unit.QrCode;
        unit.RfidEpc = input.RfidEpc?.ToUpperInvariant() ?? unit.RfidEpc;
        unit.WarehouseId = input.WarehouseId ?? unit.WarehouseId;
        unit.LastInspectionOn = input.LastInspectionAt ?? unit.LastInspectionOn;
        unit.NextInspectionDueOn = input.NextInspectionDueAt ?? unit.NextInspectionDueOn;
        unit.NextSanitationDueOn = input.NextSanitationDueAt ?? unit.NextSanitationDueOn;
        unit.Notes = input.Notes ?? unit.Notes;
        units.Update(unit);
        return RtiUnitDto.From(unit);
    }

    private async Task<IReadOnlyList<RtiUnitDto>> HandleCoreAsync(GenerateRtiUnitsCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        await views.EnsureWarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        var type = await SerializedTypeAsync(input.RtiContainerTypeId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var prefix = (input.Prefix ?? type.Code).Trim().ToUpperInvariant();
        var start = input.Start ?? 1;
        var format = "D" + (input.Padding ?? 6).ToString(CultureInfo.InvariantCulture);
        var serials = Enumerable.Range(0, input.Count.GetValueOrDefault())
            .Select(i => prefix + "-" + (start + i).ToString(format, CultureInfo.InvariantCulture))
            .ToList();
        var taken = await units.ListAsync(u => serials.Contains(u.SerialNumber), cancellationToken).ConfigureAwait(false);
        if (taken.Count > 0)
        {
            throw RtiViolations.Conflict("SERIAL_EXISTS", ("serial_number", taken[0].SerialNumber), ("conflicts", taken.Count));
        }

        var fields = new RtiUnitInput(WarehouseId: input.WarehouseId, LastInspectionAt: input.LastInspectionAt, NextInspectionDueAt: input.NextInspectionDueAt, Notes: input.Notes);
        var created = new List<RtiUnitDto>();
        foreach (var serial in serials)
        {
            created.Add(RtiUnitDto.From(await NewUnitAsync(type, serial, fields, cancellationToken).ConfigureAwait(false)));
        }

        return created;
    }

    private async Task<bool> HandleCoreAsync(DeleteRtiUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = await UnitAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (RtiVocabulary.IsOutside(unit.Status) || await movements.AnyAsync(m => m.UnitId == unit.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RtiViolations.Rule("UNIT_HAS_HISTORY", ("serial_number", unit.SerialNumber));
        }

        units.Remove(unit);
        return true;
    }
}
