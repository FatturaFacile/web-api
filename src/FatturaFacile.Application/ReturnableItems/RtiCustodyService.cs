// <copyright file="RtiCustodyService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Posts custody movements; closes pool custody first in, first out. Must run inside a transaction.</summary>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="allocations">Links between returns and the dispatches they close.</param>
/// <param name="units">Serialized units of the company.</param>
/// <param name="rules">Free-days rules to choose from.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="numbers">Issues the document numbers.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="deposits">Deposit ledger of the company.</param>
/// <param name="calendar">Calendar of the company.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">Saves the changes.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiCustodyService(
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiMovementAllocation> allocations,
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiDemurrageRule> rules,
    RtiViews views,
    RtiNumbers numbers,
    RtiBalanceProjector balances,
    RtiDepositService deposits,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    /// <summary>Sends containers out.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the custody movement rows.</returns>
    public Task<IReadOnlyList<RtiCustodyMovement>> DispatchAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return DispatchCoreAsync(input, cancellationToken);
    }

    /// <summary>Takes containers back.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the custody movement rows.</returns>
    public Task<IReadOnlyList<RtiCustodyMovement>> ReturnAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ReturnCoreAsync(input, cancellationToken);
    }

    /// <summary>Declares containers lost: custody closes and a buyout movement is posted at the frozen replacement price.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the custody movement rows.</returns>
    public Task<IReadOnlyList<RtiCustodyMovement>> DeclareLostAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return DeclareLostCoreAsync(input, cancellationToken);
    }

    /// <summary>Moves containers between warehouses; no custody effect.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the custody movement rows.</returns>
    public Task<IReadOnlyList<RtiCustodyMovement>> TransferAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return TransferCoreAsync(input, cancellationToken);
    }

    /// <summary>Reconciles a pool balance: a positive delta adds custody, a negative one removes it.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the custody movement.</returns>
    public Task<RtiCustodyMovement> AdjustAsync(RtiAdjustInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return AdjustCoreAsync(input, cancellationToken);
    }

    /// <summary>The unit scanned by serial number, QR code or RFID EPC.</summary>
    /// <param name="code">Code looked up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the serialized unit.</returns>
    public Task<RtiSerializedUnit> UnitAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return UnitCoreAsync(code, cancellationToken);
    }

    private static string ReturnType(string counterparty) =>
        string.Equals(counterparty, RtiVocabulary.Supplier, StringComparison.Ordinal) ? RtiVocabulary.ReturnFromSupplier : RtiVocabulary.ReturnFromCustomer;

    private static IReadOnlyList<RtiMovementItemInput> Items(RtiMovementInput input) =>
        input.Items is { Count: > 0 } items ? items : throw RtiViolations.Rule("NO_ITEMS");

    private static decimal Quantity(decimal? value)
    {
        var quantity = Math.Round(value.GetValueOrDefault(), 3, MidpointRounding.AwayFromZero);
        return quantity > 0m ? quantity : throw RtiViolations.Rule("QUANTITY_POSITIVE");
    }

    private static (string Type, Guid Id) Counterparty(RtiMovementInput input) =>
        input is { CounterpartyType: { Length: > 0 } type, CounterpartyId: { } id } ? (type, id) : throw RtiViolations.Rule("COUNTERPARTY_REQUIRED");

    private static void Open(RtiCustodyMovement movement, DemurrageTerms terms)
    {
        movement.FreeDaysApplied = terms.FreeDays;
        movement.GraceDaysApplied = terms.GraceDays;
        movement.FreeUntilDate = movement.MovementDate.AddDays(terms.FreeDays + terms.GraceDays);
        movement.DailyRateApplied = terms.DailyRate;
        movement.BuyoutThresholdDaysApplied = terms.BuyoutThresholdDays;
        movement.ReplacementPriceApplied = terms.ReplacementPrice;
        movement.Currency = terms.Currency;
        movement.RemainingOpenQuantity = movement.Quantity;
    }

    private static void CopyTerms(RtiCustodyMovement source, RtiCustodyMovement target)
    {
        target.FreeDaysApplied = source.FreeDaysApplied;
        target.GraceDaysApplied = source.GraceDaysApplied;
        target.DailyRateApplied = source.DailyRateApplied;
        target.BuyoutThresholdDaysApplied = source.BuyoutThresholdDaysApplied;
        target.ReplacementPriceApplied = source.ReplacementPriceApplied;
        target.Currency = source.Currency;
    }

    private async Task SettleAsync(List<RtiCustodyMovement> posted, CancellationToken cancellationToken)
    {
        foreach (var key in posted.Where(m => m.CounterpartyId is not null).Select(m => (m.CounterpartyType!, m.CounterpartyId!.Value, m.ContainerTypeId)).Distinct().ToList())
        {
            await balances.RefreshAsync(key.Item1, key.Value, key.ContainerTypeId, cancellationToken).ConfigureAwait(false);
        }

        await deposits.ApplyAsync(posted, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DateOnly> DayAsync(DateOnly? stated, CancellationToken cancellationToken) =>
        stated ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The values of one record.")]
    private async Task<RtiCustodyMovement> NewAsync(
        string movementType,
        Guid typeId,
        decimal quantity,
        DateOnly on,
        string? counterparty,
        Guid? counterpartyId,
        RtiMovementInput input,
        string? itemNotes,
        CancellationToken cancellationToken)
    {
        var notes = string.Join('\n', new[] { input.Notes, itemNotes }.Where(n => !string.IsNullOrWhiteSpace(n)));
        return new RtiCustodyMovement
        {
            MovementNumber = await numbers.NextAsync("rtm", cancellationToken).ConfigureAwait(false),
            MovementType = movementType,
            ContainerTypeId = typeId,
            Quantity = quantity,
            CounterpartyType = counterparty,
            CounterpartyId = counterpartyId,
            WarehouseId = input.WarehouseId,
            LinkedDocumentType = input.LinkedDocumentType,
            LinkedDocumentId = input.LinkedDocumentId,
            MovementDate = on,
            HazardOrAllergenNotes = input.HazardOrAllergenNotes,
            PerformedByUserId = currentUser.UserId,
            Notes = notes.Length == 0 ? null : notes,
        };
    }

    private async Task<RtiContainerType> PoolTypeAsync(Guid? id, CancellationToken cancellationToken)
    {
        var type = await views.TypeAsync(id.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        if (!string.Equals(type.TrackingMode, RtiVocabulary.PoolQuantitative, StringComparison.Ordinal))
        {
            throw RtiViolations.Rule("TYPE_IS_SERIALIZED", ("container_type", type.Code));
        }

        return type.IsActive ? type : throw RtiViolations.Rule("TYPE_INACTIVE", ("container_type", type.Code));
    }

    private async Task<RtiSerializedUnit> OutUnitAsync(string code, CancellationToken cancellationToken)
    {
        var unit = await UnitAsync(code, cancellationToken).ConfigureAwait(false);
        return RtiVocabulary.IsOutside(unit.Status)
            ? unit
            : throw RtiViolations.Rule("UNIT_NOT_OUT", ("serial_number", unit.SerialNumber), ("status", unit.Status));
    }

    private async Task<RtiCustodyMovement> CloseUnitAsync(RtiSerializedUnit unit, DateOnly on, Guid returnMovementId, CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(m => m.UnitId == unit.Id && !m.IsFullyClosed, cancellationToken).ConfigureAwait(false);
        var open = rows.Where(m => RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal)).OrderByDescending(m => m.MovementDate).FirstOrDefault()
            ?? throw RtiViolations.Rule("NO_OPEN_CUSTODY", ("serial_number", unit.SerialNumber));
        await AllocateAsync(open, 1m, on, returnMovementId, waive: false, cancellationToken).ConfigureAwait(false);
        return open;
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The values of one record.")]
    private async Task<RtiCustodyMovement> CloseFifoAsync(
        string counterparty,
        Guid counterpartyId,
        RtiContainerType type,
        decimal quantity,
        DateOnly on,
        Guid returnMovementId,
        bool waive,
        CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(
            m => m.CounterpartyType == counterparty && m.CounterpartyId == counterpartyId && m.ContainerTypeId == type.Id && !m.IsFullyClosed,
            cancellationToken).ConfigureAwait(false);
        var lots = rows.Where(m => m.RemainingOpenQuantity > 0m && RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal))
            .OrderBy(m => m.MovementDate).ThenBy(m => m.MovementNumber, StringComparer.Ordinal).ToList();
        var held = lots.Sum(m => m.RemainingOpenQuantity);
        if (quantity > held)
        {
            throw RtiViolations.Rule("RETURN_EXCEEDS_CUSTODY", ("container_type", type.Code), ("requested", quantity), ("in_custody", held));
        }

        var left = quantity;
        foreach (var lot in lots)
        {
            if (left <= 0m)
            {
                break;
            }

            var take = Math.Min(left, lot.RemainingOpenQuantity);
            await AllocateAsync(lot, take, on, returnMovementId, waive, cancellationToken).ConfigureAwait(false);
            left -= take;
        }

        return lots[0];
    }

    private async Task AllocateAsync(RtiCustodyMovement lot, decimal quantity, DateOnly on, Guid returnMovementId, bool waive, CancellationToken cancellationToken)
    {
        if (lot.MovementDate > on)
        {
            throw RtiViolations.Rule("RETURN_BEFORE_OUTBOUND", ("movement_number", lot.MovementNumber), ("outbound_at", lot.MovementDate));
        }

        var daysHeld = DemurrageMath.DaysHeld(lot.MovementDate, on);
        await allocations.AddAsync(
            new RtiMovementAllocation
            {
                OutboundMovementId = lot.Id,
                ReturnMovementId = returnMovementId,
                ContainerTypeId = lot.ContainerTypeId,
                Quantity = quantity,
                OutboundOn = lot.MovementDate,
                ReturnedOn = on,
                DaysHeld = daysHeld,
                AlreadyBilledDays = waive ? daysHeld : lot.DemurrageBilledDays,
            },
            cancellationToken).ConfigureAwait(false);
        lot.RemainingOpenQuantity -= quantity;
        lot.IsFullyClosed = lot.RemainingOpenQuantity <= 0m;
        movements.Update(lot);
    }

    private async Task<IReadOnlyList<RtiCustodyMovement>> DispatchCoreAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        var items = Items(input);
        var counterparty = input.CounterpartyType!;
        var counterpartyId = input.CounterpartyId!.Value;
        _ = await views.ContactAsync(counterpartyId, "counterparty_id", cancellationToken).ConfigureAwait(false);
        await views.EnsureWarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        var on = await DayAsync(input.MovementDate, cancellationToken).ConfigureAwait(false);
        var ruleSet = await rules.ListAsync(r => r.CounterpartyType == counterparty && r.IsActive, cancellationToken).ConfigureAwait(false);
        var outbound = string.Equals(counterparty, RtiVocabulary.Supplier, StringComparison.Ordinal) ? RtiVocabulary.OutboundToSupplier : RtiVocabulary.OutboundToCustomer;
        var posted = new List<RtiCustodyMovement>();
        foreach (var item in items)
        {
            var hazard = ContaminationPolicy.Normalize(item.HazardClass ?? input.HazardClass);
            var allergens = (item.AllergenFlags ?? input.AllergenFlags ?? [])
                .Select(a => ContaminationPolicy.Normalize(a)).OfType<string>().Distinct(StringComparer.Ordinal).ToList();
            RtiSerializedUnit? unit = null;
            RtiContainerType type;
            if (!string.IsNullOrWhiteSpace(item.Unit))
            {
                unit = await UnitAsync(item.Unit, cancellationToken).ConfigureAwait(false);
                if (RtiVocabulary.IsOutside(unit.Status))
                {
                    throw RtiViolations.Rule("UNIT_ALREADY_OUT", ("unit_id", unit.Id), ("serial_number", unit.SerialNumber), ("status", unit.Status), ("holder_type", unit.HolderType), ("holder_id", unit.HolderId));
                }

                type = await views.TypeAsync(unit.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                RtiSanitationService.EnsureDispatchable(unit, type, hazard, allergens, item.FoodContact ?? input.FoodContact ?? false, on);
            }
            else
            {
                type = await PoolTypeAsync(item.ContainerTypeId, cancellationToken).ConfigureAwait(false);
            }

            var movement = await NewAsync(outbound, type.Id, unit is null ? Quantity(item.Quantity) : 1m, on, counterparty, counterpartyId, input, item.Notes, cancellationToken).ConfigureAwait(false);
            movement.UnitId = unit?.Id;
            movement.ContainedProductId = item.ContainedProductId ?? input.ContainedProductId;
            movement.HazardClass = hazard;
            movement.AllergenFlags = allergens.Count == 0 ? null : string.Join(',', allergens);
            Open(movement, DemurrageRuleResolver.Resolve(ruleSet, type, counterparty, counterpartyId, on));
            await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
            if (unit is not null)
            {
                UnitLifecycle.MoveTo(unit, string.Equals(counterparty, RtiVocabulary.Supplier, StringComparison.Ordinal) ? RtiVocabulary.AtSupplier : RtiVocabulary.AtCustomer);
                unit.HolderType = counterparty;
                unit.HolderId = counterpartyId;
                unit.WarehouseId = null;
                unit.LastProductId = movement.ContainedProductId;
                unit.LastHazardClass = hazard;
                unit.AllergenFlags = movement.AllergenFlags;
                unit.LastMovementOn = on;
                units.Update(unit);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            posted.Add(movement);
        }

        await SettleAsync(posted, cancellationToken).ConfigureAwait(false);
        return posted;
    }

    private async Task<IReadOnlyList<RtiCustodyMovement>> ReturnCoreAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        var items = Items(input);
        await views.EnsureWarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        var on = await DayAsync(input.MovementDate, cancellationToken).ConfigureAwait(false);
        var posted = new List<RtiCustodyMovement>();
        foreach (var item in items)
        {
            RtiCustodyMovement movement;
            if (!string.IsNullOrWhiteSpace(item.Unit))
            {
                var unit = await OutUnitAsync(item.Unit, cancellationToken).ConfigureAwait(false);
                var counterparty = unit.HolderType;
                var counterpartyId = unit.HolderId.GetValueOrDefault();
                if (input.CounterpartyId is { } stated && stated != counterpartyId)
                {
                    throw RtiViolations.Rule("UNIT_NOT_HELD_BY_COUNTERPARTY", ("serial_number", unit.SerialNumber), ("holder_id", counterpartyId));
                }

                var type = await views.TypeAsync(unit.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                movement = await NewAsync(ReturnType(counterparty), type.Id, 1m, on, counterparty, counterpartyId, input, item.Notes, cancellationToken).ConfigureAwait(false);
                movement.UnitId = unit.Id;
                movement.IsFullyClosed = true;
                await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
                _ = await CloseUnitAsync(unit, on, movement.Id, cancellationToken).ConfigureAwait(false);
                RtiSanitationService.ApplyReturn(unit, type, on, item.Quarantine ?? false);
                unit.HolderType = RtiVocabulary.Warehouse;
                unit.HolderId = null;
                unit.WarehouseId = input.WarehouseId;
                unit.LastMovementOn = on;
                units.Update(unit);
            }
            else
            {
                var (counterparty, counterpartyId) = Counterparty(input);
                var type = await PoolTypeAsync(item.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                var quantity = Quantity(item.Quantity);
                movement = await NewAsync(ReturnType(counterparty), type.Id, quantity, on, counterparty, counterpartyId, input, item.Notes, cancellationToken).ConfigureAwait(false);
                movement.IsFullyClosed = true;
                await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
                _ = await CloseFifoAsync(counterparty, counterpartyId, type, quantity, on, movement.Id, waive: false, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            posted.Add(movement);
        }

        await SettleAsync(posted, cancellationToken).ConfigureAwait(false);
        return posted;
    }

    private async Task<IReadOnlyList<RtiCustodyMovement>> DeclareLostCoreAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        var items = Items(input);
        var on = await DayAsync(input.MovementDate, cancellationToken).ConfigureAwait(false);
        var posted = new List<RtiCustodyMovement>();
        foreach (var item in items)
        {
            RtiCustodyMovement movement;
            if (!string.IsNullOrWhiteSpace(item.Unit))
            {
                var unit = await OutUnitAsync(item.Unit, cancellationToken).ConfigureAwait(false);
                var counterparty = unit.HolderType;
                movement = await NewAsync(RtiVocabulary.DeclaredLostBuyout, unit.ContainerTypeId, 1m, on, counterparty, unit.HolderId, input, item.Notes, cancellationToken).ConfigureAwait(false);
                movement.UnitId = unit.Id;
                movement.IsFullyClosed = true;
                var source = await CloseUnitAsync(unit, on, movement.Id, cancellationToken).ConfigureAwait(false);
                CopyTerms(source, movement);
                await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
                UnitLifecycle.MoveTo(unit, RtiVocabulary.LostBilled);
                unit.LastMovementOn = on;
                units.Update(unit);
            }
            else
            {
                var (counterparty, counterpartyId) = Counterparty(input);
                var type = await PoolTypeAsync(item.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                var quantity = Quantity(item.Quantity);
                movement = await NewAsync(RtiVocabulary.DeclaredLostBuyout, type.Id, quantity, on, counterparty, counterpartyId, input, item.Notes, cancellationToken).ConfigureAwait(false);
                movement.IsFullyClosed = true;
                var source = await CloseFifoAsync(counterparty, counterpartyId, type, quantity, on, movement.Id, waive: false, cancellationToken).ConfigureAwait(false);
                CopyTerms(source, movement);
                await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            posted.Add(movement);
        }

        await SettleAsync(posted, cancellationToken).ConfigureAwait(false);
        return posted;
    }

    private async Task<IReadOnlyList<RtiCustodyMovement>> TransferCoreAsync(RtiMovementInput input, CancellationToken cancellationToken)
    {
        var items = Items(input);
        await views.EnsureWarehouseAsync(input.WarehouseId, cancellationToken).ConfigureAwait(false);
        var on = await DayAsync(input.MovementDate, cancellationToken).ConfigureAwait(false);
        var posted = new List<RtiCustodyMovement>();
        foreach (var item in items)
        {
            RtiCustodyMovement movement;
            if (!string.IsNullOrWhiteSpace(item.Unit))
            {
                var unit = await UnitAsync(item.Unit, cancellationToken).ConfigureAwait(false);
                if (RtiVocabulary.IsOutside(unit.Status))
                {
                    throw RtiViolations.Rule("UNIT_NOT_IN_HOUSE", ("serial_number", unit.SerialNumber), ("status", unit.Status));
                }

                unit.WarehouseId = input.WarehouseId;
                unit.LastMovementOn = on;
                units.Update(unit);
                movement = await NewAsync(RtiVocabulary.InternalTransfer, unit.ContainerTypeId, 1m, on, counterparty: null, counterpartyId: null, input, item.Notes, cancellationToken).ConfigureAwait(false);
                movement.UnitId = unit.Id;
            }
            else
            {
                var type = await PoolTypeAsync(item.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                movement = await NewAsync(RtiVocabulary.InternalTransfer, type.Id, Quantity(item.Quantity), on, counterparty: null, counterpartyId: null, input, item.Notes, cancellationToken).ConfigureAwait(false);
            }

            movement.IsFullyClosed = true;
            await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            posted.Add(movement);
        }

        return posted;
    }

    private async Task<RtiCustodyMovement> AdjustCoreAsync(RtiAdjustInput input, CancellationToken cancellationToken)
    {
        var counterparty = input.CounterpartyType!;
        var counterpartyId = input.CounterpartyId!.Value;
        _ = await views.ContactAsync(counterpartyId, "counterparty_id", cancellationToken).ConfigureAwait(false);
        var type = await PoolTypeAsync(input.ContainerTypeId, cancellationToken).ConfigureAwait(false);
        var on = await DayAsync(input.MovementDate, cancellationToken).ConfigureAwait(false);
        var delta = input.Delta.GetValueOrDefault();
        if (delta == 0m)
        {
            throw RtiViolations.Rule("QUANTITY_POSITIVE");
        }

        var header = new RtiMovementInput(Notes: input.Notes);
        var movement = await NewAsync(RtiVocabulary.PoolAdjustment, type.Id, delta, on, counterparty, counterpartyId, header, itemNotes: null, cancellationToken).ConfigureAwait(false);
        if (delta > 0m)
        {
            var ruleSet = await rules.ListAsync(r => r.CounterpartyType == counterparty && r.IsActive, cancellationToken).ConfigureAwait(false);
            Open(movement, DemurrageRuleResolver.Resolve(ruleSet, type, counterparty, counterpartyId, on));
            await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            movement.IsFullyClosed = true;
            await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
            _ = await CloseFifoAsync(counterparty, counterpartyId, type, -delta, on, movement.Id, input.WaiveDemurrage ?? false, cancellationToken).ConfigureAwait(false);
        }

        await balances.RefreshAsync(counterparty, counterpartyId, type.Id, cancellationToken).ConfigureAwait(false);
        return movement;
    }

    private async Task<RtiSerializedUnit> UnitCoreAsync(string code, CancellationToken cancellationToken)
    {
        var wanted = code.Trim();
        var epc = wanted.ToUpperInvariant();
        var found = await units.ListAsync(u => u.SerialNumber == wanted || u.QrCode == wanted || u.RfidEpc == epc, cancellationToken).ConfigureAwait(false);
        return found.Count > 0
            ? await units.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? found[0]
            : throw RtiViolations.NotFound("UNIT_NOT_FOUND");
    }
}
