// <copyright file="DockConfigurationHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Lookups, settings, loading docks, slot estimate and availability.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="settings">The settings.</param>
/// <param name="planner">The planner.</param>
/// <param name="settingRows">The setting rows.</param>
/// <param name="doors">The doors.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="crossDocks">The cross-docking orders.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DockConfigurationHandlers(
    DockCatalog catalog,
    DockSettingsReader settings,
    DockSlotPlanner planner,
    IRepository<DockSchedulingSetting> settingRows,
    IRepository<DockDoor> doors,
    IRepository<DockSchedulingDock> profiles,
    IRepository<DockAppointment> calendar,
    IRepository<CrossDockOrder> crossDocks,
    IRepository<Warehouse> warehouses,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetDockLookupsQuery, DockLookupsDto>,
    IRequestHandler<GetDockSettingsQuery, DockSettingsDto>,
    IRequestHandler<UpdateDockSettingsCommand, DockSettingsDto>,
    IRequestHandler<ListLoadingDocksQuery, IReadOnlyList<LoadingDockDto>>,
    IRequestHandler<GetLoadingDockQuery, LoadingDockDto>,
    IRequestHandler<SaveLoadingDockCommand, LoadingDockDto>,
    IRequestHandler<DeleteLoadingDockCommand, Unit>,
    IRequestHandler<EstimateDockSlotQuery, SlotEstimate>,
    IRequestHandler<GetDockAvailabilityQuery, DockAvailabilityDto>
{
    /// <inheritdoc/>
    public async Task<DockLookupsDto> Handle(GetDockLookupsQuery request, CancellationToken cancellationToken)
    {
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        return new DockLookupsDto(
            DockStatuses.DockTypes,
            DockStatuses.Equipment,
            DockStatuses.Directions,
            DockStatuses.All,
            DockStatuses.ReferenceTypes,
            DockStatuses.Languages,
            DockStatuses.Liabilities,
            DockStatuses.Milestones,
            await catalog.WarehousesAsync(cancellationToken).ConfigureAwait(false),
            current.GracePeriodMinutes,
            Thresholds(current.GracePeriodMinutes));
    }

    /// <inheritdoc/>
    public Task<DockSettingsDto> Handle(GetDockSettingsQuery request, CancellationToken cancellationToken) => settings.GetAsync(cancellationToken);

    /// <inheritdoc/>
    public Task<DockSettingsDto> Handle(UpdateDockSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<LoadingDockDto>> Handle(ListLoadingDocksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<LoadingDockDto> Handle(GetLoadingDockQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<LoadingDockDto> Handle(SaveLoadingDockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteLoadingDockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SlotEstimate> Handle(EstimateDockSlotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAvailabilityDto> Handle(GetDockAvailabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DockThresholdsDto Thresholds(int grace) => new(Math.Max(1, grace - 30), Math.Max(1, grace - 5));

    private static LoadingDockDto Map(DockUnit unit, string? warehouseName) => new(
        unit.Door.Id,
        unit.Door.WarehouseId,
        warehouseName,
        unit.Door.Code,
        unit.Name,
        unit.DockType,
        unit.Profile?.HourlyCapacityPallets,
        unit.Profile?.MaxVehicleLengthM,
        unit.Equipment,
        unit.Hours,
        unit.Rules,
        unit.Door.IsActive);

    private async Task<LoadingDockDto> PresentAsync(DockUnit unit, CancellationToken cancellationToken) =>
        Map(unit, (await warehouses.GetByIdAsync(unit.Door.WarehouseId, cancellationToken).ConfigureAwait(false))?.Name);

    private async Task<DockSettingsDto> HandleCoreAsync(UpdateDockSettingsCommand request, CancellationToken cancellationToken)
    {
        var rows = await settingRows.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : new DockSchedulingSetting { TenantId = tenants.TenantId };
        row.GracePeriodMinutes = request.GracePeriodMinutes ?? row.GracePeriodMinutes;
        row.LateArrivalToleranceMinutes = request.LateArrivalToleranceMinutes ?? row.LateArrivalToleranceMinutes;
        row.BookingLinkTtlHours = request.BookingLinkTtlHours ?? row.BookingLinkTtlHours;
        if (rows.Count == 0)
        {
            await settingRows.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settingRows.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DockSettingsDto(row.GracePeriodMinutes, row.LateArrivalToleranceMinutes, row.BookingLinkTtlHours);
    }

    private async Task<IReadOnlyList<LoadingDockDto>> HandleCoreAsync(ListLoadingDocksQuery request, CancellationToken cancellationToken)
    {
        var units = await catalog.ListAsync(request.WarehouseId, request.IsActive, cancellationToken).ConfigureAwait(false);
        var names = (await catalog.WarehousesAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        return [.. units.Select(u => Map(u, names.GetValueOrDefault(u.Door.WarehouseId)))];
    }

    private async Task<LoadingDockDto> HandleCoreAsync(GetLoadingDockQuery request, CancellationToken cancellationToken) =>
        await PresentAsync(await catalog.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<LoadingDockDto> HandleCoreAsync(SaveLoadingDockCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var unit = request.Id is { } id ? await catalog.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var warehouseId = unit?.Door.WarehouseId ?? input.WarehouseId ?? Guid.Empty;
        if (unit is not null && input.WarehouseId is { } other && other != warehouseId)
        {
            throw DockErrors.Rule("dock_warehouse_fixed", "The warehouse of a dock cannot be changed.");
        }

        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false)
            ?? throw DockErrors.Rule("dock_warehouse_required", "A warehouse or a dock is required.");
        var code = input.Code?.Trim() ?? unit!.Door.Code;
        var excluded = unit?.Door.Id ?? Guid.Empty;
        if (await doors.AnyAsync(d => d.WarehouseId == warehouseId && d.Code == code && d.Id != excluded, cancellationToken).ConfigureAwait(false))
        {
            throw DockErrors.Rule("dock_code_taken", "A dock with this code already exists in the warehouse.", ("code", code));
        }

        var door = unit?.Door;
        if (door is null)
        {
            door = new DockDoor(warehouseId, code, input.Name, WmsDockDirections.Both, input.IsActive ?? true, notes: null);
            door.AssignTenant(tenants.TenantId);
            door.AssignCompany(warehouse.CompanyId);
            await doors.AddAsync(door, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            door.Change(code, input.Name ?? door.Name, door.Direction, input.IsActive ?? door.IsActive, door.Notes);
        }

        var profile = unit?.Profile;
        if (profile is null)
        {
            profile = new DockSchedulingDock { TenantId = tenants.TenantId, CompanyId = door.CompanyId, DockDoorId = door.Id };
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        profile.DockType = input.DockType ?? profile.DockType;
        profile.HourlyCapacityPallets = input.HourlyCapacityPallets ?? profile.HourlyCapacityPallets;
        profile.MaxVehicleLengthM = input.MaxVehicleLengthM ?? profile.MaxVehicleLengthM;
        profile.RequiredEquipment = input.RequiredEquipment is null ? profile.RequiredEquipment : DockTime.Write(input.RequiredEquipment);
        profile.OperatingHours = input.OperatingHours is null ? profile.OperatingHours : DockTime.Write(input.OperatingHours);
        profile.SlotRules = input.SlotCalculationRules is null ? profile.SlotRules : DockTime.Write(input.SlotCalculationRules);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(new DockUnit(door, profile), warehouse.Name);
    }

    private async Task<Unit> HandleCoreAsync(DeleteLoadingDockCommand request, CancellationToken cancellationToken)
    {
        var unit = await catalog.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var doorId = unit.Door.Id;
        if (await calendar.AnyAsync(
            a => a.DockDoorId == doorId && (a.Status == WmsDockAppointmentStatuses.Scheduled || a.Status == WmsDockAppointmentStatuses.CheckedIn) && a.EndsAt >= now,
            cancellationToken).ConfigureAwait(false))
        {
            throw DockErrors.Conflict("dock_has_open_appointments", "The dock has appointments that are not completed yet.", ("code", unit.Door.Code));
        }

        if (await crossDocks.AnyAsync(
            o => (o.Status == WmsCrossDockStatuses.Planned || o.Status == WmsCrossDockStatuses.Received) && (o.InboundDoorId == doorId || o.OutboundDoorId == doorId),
            cancellationToken).ConfigureAwait(false))
        {
            throw DockErrors.Conflict("dock_has_open_appointments", "The dock has appointments that are not completed yet.", ("code", unit.Door.Code));
        }

        if (unit.Profile is { } profile)
        {
            profiles.Remove(profile);
        }

        doors.Remove(unit.Door);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }

    private async Task<SlotEstimate> HandleCoreAsync(EstimateDockSlotQuery request, CancellationToken cancellationToken)
    {
        var unit = request.LoadingDockId is { } id ? await catalog.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var pallets = request.PalletCount ?? 0;
        var parcels = request.ParcelCount ?? 0;
        return unit?.Estimate(pallets, parcels) ?? SlotDurationCalculator.Calculate(pallets, parcels, rules: null, hourlyCapacityPallets: null);
    }

    private async Task<DockAvailabilityDto> HandleCoreAsync(GetDockAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var day = DockTime.ParseDay(request.Date)!.Value;
        var pallets = request.PalletCount ?? 0;
        var parcels = request.ParcelCount ?? 0;
        var units = (await catalog.ListAsync(request.WarehouseId, isActive: true, cancellationToken).ConfigureAwait(false))
            .Where(u => (request.LoadingDockId is null || u.Door.Id == request.LoadingDockId) && u.Takes(request.RequiresColdChain, request.Equipment))
            .ToList();
        var rows = new List<DockAvailabilityRowDto>();
        foreach (var unit in units)
        {
            var duration = unit.Estimate(pallets, parcels).DurationMinutes;
            rows.Add(new DockAvailabilityRowDto(
                new DockAvailabilityRefDto(unit.Door.Id, unit.Door.Code, unit.Name, unit.DockType),
                duration,
                DockSlotPlanner.OpenWindows(unit, day),
                await planner.SlotsAsync(unit, day, duration, request.ExcludeAppointmentId, cancellationToken).ConfigureAwait(false),
                await planner.BlocksAsync(unit.Door.Id, day, request.ExcludeAppointmentId, cancellationToken).ConfigureAwait(false)));
        }

        var first = rows.Count > 0 ? rows[0].DurationMinutes : SlotDurationCalculator.Calculate(pallets, parcels, rules: null, hourlyCapacityPallets: null).DurationMinutes;
        return new DockAvailabilityDto(day, first, rows);
    }
}
