// <copyright file="RtiBillingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Demurrage runs, buyouts, approval and invoicing. Must run inside a transaction when it writes.</summary>
/// <param name="billings">Demurrage billings of the company.</param>
/// <param name="billingLines">The billing lines.</param>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="allocations">Links between returns and the dispatches they close.</param>
/// <param name="deposits">Deposit ledger of the company.</param>
/// <param name="units">Serialized units of the company.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="texts">Reads the seeded texts.</param>
/// <param name="numbers">Issues the document numbers.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="issuer">The issuer.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">Supplies the current time.</param>
/// <param name="unitOfWork">Saves the changes.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiBillingService(
    IRepository<RtiDemurrageBilling> billings,
    IRepository<RtiDemurrageBillingLine> billingLines,
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiMovementAllocation> allocations,
    IRepository<RtiDepositEntry> deposits,
    IRepository<RtiSerializedUnit> units,
    RtiViews views,
    RtiTexts texts,
    RtiNumbers numbers,
    RtiBalanceProjector balances,
    InvoiceIssuer issuer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The day by day calculation of a run.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the lines per counterparty and currency.</returns>
    public Task<IReadOnlyList<RtiBillingGroup>> CalculateAsync(RtiBillingRunInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CalculateCoreAsync(input, cancellationToken);
    }

    /// <summary>Creates the draft billings of a run.</summary>
    /// <param name="input">Values sent by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing rows.</returns>
    public Task<IReadOnlyList<RtiBillingDto>> GenerateAsync(RtiBillingRunInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return GenerateCoreAsync(input, cancellationToken);
    }

    /// <summary>Draft buyout billings of the containers declared lost; the deposit kept is deducted without VAT.</summary>
    /// <param name="lost">The lost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing rows.</returns>
    public Task<IReadOnlyList<RtiBillingDto>> BuyoutAsync(IReadOnlyList<RtiCustodyMovement> lost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lost);
        return BuyoutCoreAsync(lost, cancellationToken);
    }

    /// <summary>The view of a billing with its lines.</summary>
    /// <param name="billing">Raises the billings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing.</returns>
    public Task<RtiBillingDto> ViewAsync(RtiDemurrageBilling billing, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(billing);
        return ViewCoreAsync(billing, cancellationToken);
    }

    /// <summary>One billing of the active company.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the demurrage billing.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the operation is refused.</exception>
    public async Task<RtiDemurrageBilling> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await billings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("BILLING_NOT_FOUND");

    /// <summary>Approves a draft.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public async Task<RtiBillingDto> ApproveAsync(Guid id, CancellationToken cancellationToken)
    {
        var billing = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(billing.Status, RtiVocabulary.Draft, StringComparison.Ordinal))
        {
            throw RtiViolations.Rule("BILLING_NOT_DRAFT", ("status", billing.Status));
        }

        billing.Status = RtiVocabulary.Approved;
        billing.ApprovedByUserId = currentUser.UserId;
        billing.ApprovedAt = clock.UtcNow;
        billings.Update(billing);
        return await ViewAsync(billing, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels an open billing and frees what it had taken.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public async Task<RtiBillingDto> CancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var billing = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (!RtiVocabulary.Among(billing.Status, RtiVocabulary.Draft, RtiVocabulary.Approved))
        {
            throw RtiViolations.Rule("BILLING_NOT_CANCELLABLE", ("status", billing.Status));
        }

        var lines = await billingLines.ListAsync(l => l.BillingId == billing.Id, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            if (line.AllocationId is { } allocationId && await allocations.GetByIdAsync(allocationId, cancellationToken).ConfigureAwait(false) is { } allocation)
            {
                allocation.BillingId = null;
                allocations.Update(allocation);
            }
            else if (string.Equals(billing.BillingType, RtiVocabulary.MonthlyDemurrageRental, StringComparison.Ordinal) && line.MovementId is { } movementId
                && await movements.GetByIdAsync(movementId, cancellationToken).ConfigureAwait(false) is { } movement)
            {
                movement.DemurrageBilledDays = Math.Max(0, movement.DemurrageBilledDays - line.BillableDays);
                movements.Update(movement);
            }
        }

        foreach (var entry in await deposits.ListAsync(e => e.BillingId == billing.Id, cancellationToken).ConfigureAwait(false))
        {
            entry.BillingId = null;
            deposits.Update(entry);
        }

        billing.Status = RtiVocabulary.Cancelled;
        billings.Update(billing);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var typeId in lines.Select(l => l.ContainerTypeId).Distinct())
        {
            await balances.RefreshAsync(billing.CounterpartyType, billing.CounterpartyId, typeId, cancellationToken).ConfigureAwait(false);
        }

        return RtiBillingDto.From(billing, lines);
    }

    /// <summary>Issues the sales invoice of an approved billing.</summary>
    /// <param name="id">Identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the billing.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public async Task<RtiBillingDto> InvoiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var billing = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(billing.Status, RtiVocabulary.Approved, StringComparison.Ordinal))
        {
            throw RtiViolations.Rule("BILLING_NOT_APPROVED", ("status", billing.Status));
        }

        var buyout = string.Equals(billing.BillingType, RtiVocabulary.LostAssetBuyout, StringComparison.Ordinal);
        var lines = await billingLines.ListAsync(l => l.BillingId == billing.Id, cancellationToken).ConfigureAwait(false);
        var drafts = lines.OrderBy(l => l.Id).Select(l => Draft(l, buyout, billing.TaxRate)).ToList();
        var notes = await texts.TextAsync(
            buyout ? "DOC.INVOICE_NOTE_BUYOUT" : "DOC.INVOICE_NOTE_DEMURRAGE",
            cancellationToken,
            ("number", billing.BillingNumber),
            ("from", billing.PeriodStart.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
            ("to", billing.PeriodEnd.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))).ConfigureAwait(false);
        var (date, due) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            billing.CounterpartyId,
            InvoiceTypes.Standard,
            date,
            billing.Currency,
            issued => BillingOverrides.None.Apply(issued, due, notes),
            drafts,
            cancellationToken).ConfigureAwait(false);
        billing.Status = RtiVocabulary.Invoiced;
        billing.GeneratedInvoiceId = invoice.Id;
        billing.GeneratedInvoiceNumber = invoice.InvoiceNumber;
        billings.Update(billing);
        return RtiBillingDto.From(billing, lines);
    }

    private static InvoiceLineDraft Draft(RtiDemurrageBillingLine line, bool buyout, decimal taxRate)
    {
        if (!buyout)
        {
            var days = Math.Round(line.Quantity * line.BillableDays, 3, MidpointRounding.AwayFromZero);
            return new InvoiceLineDraft(line.Description, days, line.DailyRate, taxRate);
        }

        var price = line.LineTotal;
        if (line.Quantity > 0m)
        {
            price = Math.Round(line.LineTotal / line.Quantity, 4, MidpointRounding.AwayFromZero);
        }

        var rate = line.LineTotal < 0m ? 0m : taxRate;
        return new InvoiceLineDraft(line.Description, line.Quantity, price, rate);
    }

    private async Task<RtiDemurrageBilling> NewAsync(string kind, string counterpartyType, Guid counterpartyId, string currency, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        new()
        {
            BillingNumber = await numbers.NextAsync("rtb", cancellationToken).ConfigureAwait(false),
            BillingType = kind,
            CounterpartyType = counterpartyType,
            CounterpartyId = counterpartyId,
            Currency = currency,
            TaxRate = RtiDepositService.OrdinaryRate(currency),
            PeriodStart = from,
            PeriodEnd = to,
        };

    private async Task<RtiDemurrageBillingLine?> LineAsync(
        string key,
        RtiContainerType type,
        RtiCustodyMovement movement,
        (decimal Quantity, int Held, int AlreadyBilled) open,
        Guid? allocationId,
        CancellationToken cancellationToken)
    {
        var (quantity, held, alreadyBilled) = open;
        var free = movement.FreeDaysApplied + movement.GraceDaysApplied;
        var billable = DemurrageMath.BillableDays(held, movement.FreeDaysApplied, movement.GraceDaysApplied, alreadyBilled);
        var total = DemurrageMath.Amount(quantity, billable, movement.DailyRateApplied);
        return total <= 0m
            ? null
            : new RtiDemurrageBillingLine
            {
                MovementId = movement.Id,
                AllocationId = allocationId,
                UnitId = movement.UnitId,
                ContainerTypeId = type.Id,
                Description = await texts.TextAsync(key, cancellationToken, ("type", type.Name), ("movement", movement.MovementNumber), ("days", held), ("free", free), ("billable", billable)).ConfigureAwait(false),
                DaysHeld = held,
                FreeDaysDeducted = free,
                BillableDays = billable,
                DailyRate = movement.DailyRateApplied,
                Quantity = quantity,
                LineTotal = total,
            };
    }

    private async Task<IReadOnlyList<RtiBillingGroup>> CalculateCoreAsync(RtiBillingRunInput input, CancellationToken cancellationToken)
    {
        var end = input.PeriodEnd!.Value;
        var types = await views.TypesAsync(cancellationToken).ConfigureAwait(false);
        var all = await movements.ListAsync(m => m.CounterpartyId != null, cancellationToken).ConfigureAwait(false);
        var wanted = all.Where(m => (input.CounterpartyType is null || string.Equals(m.CounterpartyType, input.CounterpartyType, StringComparison.Ordinal)) && (input.CounterpartyId is null || m.CounterpartyId == input.CounterpartyId)).ToList();
        var lines = new List<(RtiCustodyMovement Source, RtiDemurrageBillingLine Line)>();
        foreach (var m in wanted.Where(m => !m.IsFullyClosed && m.RemainingOpenQuantity > 0m && m.MovementDate <= end && RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal)).OrderBy(m => m.MovementDate))
        {
            var type = types[m.ContainerTypeId];
            if (string.Equals(type.BillingCycle, RtiVocabulary.OnReturn, StringComparison.Ordinal))
            {
                continue;
            }

            var held = DemurrageMath.DaysHeld(m.MovementDate, end);
            var line = await LineAsync("DOC.LINE_OPEN", type, m, (m.RemainingOpenQuantity, held, m.DemurrageBilledDays), allocationId: null, cancellationToken).ConfigureAwait(false);
            if (line is not null)
            {
                lines.Add((m, line));
            }
        }

        var byId = wanted.ToDictionary(m => m.Id);
        var returned = await allocations.ListAsync(a => a.BillingId == null && a.ReturnedOn <= end, cancellationToken).ConfigureAwait(false);
        foreach (var a in returned.OrderBy(a => a.ReturnedOn))
        {
            if (!byId.TryGetValue(a.OutboundMovementId, out var outbound))
            {
                continue;
            }

            var line = await LineAsync("DOC.LINE_RETURNED", types[a.ContainerTypeId], outbound, (a.Quantity, a.DaysHeld, a.AlreadyBilledDays), a.Id, cancellationToken).ConfigureAwait(false);
            if (line is not null)
            {
                lines.Add((outbound, line));
            }
        }

        var groups = lines
            .GroupBy(l => (Type: l.Source.CounterpartyType!, Id: l.Source.CounterpartyId!.Value, l.Source.Currency))
            .OrderBy(g => g.Key.Id)
            .ThenBy(g => g.Key.Currency, StringComparer.Ordinal);
        return [.. groups.Select(g => new RtiBillingGroup(g.Key.Type, g.Key.Id, g.Key.Currency, [.. g.Select(l => l.Line)]))];
    }

    private async Task<IReadOnlyList<RtiBillingDto>> GenerateCoreAsync(RtiBillingRunInput input, CancellationToken cancellationToken)
    {
        var created = new List<RtiBillingDto>();
        foreach (var group in await CalculateAsync(input, cancellationToken).ConfigureAwait(false))
        {
            var billing = await NewAsync(RtiVocabulary.MonthlyDemurrageRental, group.CounterpartyType, group.CounterpartyId, group.Currency, input.PeriodStart!.Value, input.PeriodEnd!.Value, cancellationToken).ConfigureAwait(false);
            billing.TotalAmount = group.Lines.Sum(l => l.LineTotal);
            await billings.AddAsync(billing, cancellationToken).ConfigureAwait(false);
            foreach (var line in group.Lines)
            {
                line.BillingId = billing.Id;
                await billingLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
                if (line.AllocationId is { } allocationId)
                {
                    var allocation = await allocations.GetByIdAsync(allocationId, cancellationToken).ConfigureAwait(false);
                    allocation!.BillingId = billing.Id;
                    allocations.Update(allocation);
                }
                else
                {
                    var movement = await movements.GetByIdAsync(line.MovementId!.Value, cancellationToken).ConfigureAwait(false);
                    movement!.DemurrageBilledDays += line.BillableDays;
                    movements.Update(movement);
                }
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            foreach (var typeId in group.Lines.Select(l => l.ContainerTypeId).Distinct())
            {
                await balances.RefreshAsync(group.CounterpartyType, group.CounterpartyId, typeId, cancellationToken).ConfigureAwait(false);
            }

            created.Add(RtiBillingDto.From(billing, group.Lines));
        }

        return created;
    }

    private async Task<IReadOnlyList<RtiBillingDto>> BuyoutCoreAsync(IReadOnlyList<RtiCustodyMovement> lost, CancellationToken cancellationToken)
    {
        var types = await views.TypesAsync(cancellationToken).ConfigureAwait(false);
        var created = new List<RtiBillingDto>();
        foreach (var group in lost.Where(m => m.CounterpartyId is not null).GroupBy(m => (Type: m.CounterpartyType!, Id: m.CounterpartyId!.Value, m.Currency)))
        {
            var billing = await NewAsync(RtiVocabulary.LostAssetBuyout, group.Key.Type, group.Key.Id, group.Key.Currency, group.Min(m => m.MovementDate), group.Max(m => m.MovementDate), cancellationToken).ConfigureAwait(false);
            var lines = new List<RtiDemurrageBillingLine>();
            foreach (var m in group)
            {
                var type = types[m.ContainerTypeId];
                var price = m.ReplacementPriceApplied ?? type.ReplacementValue;
                var serial = m.UnitId is { } unitId ? (await units.GetByIdAsync(unitId, cancellationToken).ConfigureAwait(false))?.SerialNumber : null;
                lines.Add(new RtiDemurrageBillingLine
                {
                    BillingId = billing.Id,
                    MovementId = m.Id,
                    UnitId = m.UnitId,
                    ContainerTypeId = m.ContainerTypeId,
                    Description = await texts.TextAsync("DOC.LINE_BUYOUT", cancellationToken, ("type", type.Name), ("serial", serial ?? m.MovementNumber)).ConfigureAwait(false),
                    Quantity = m.Quantity,
                    LineTotal = Math.Round(m.Quantity * price, 2, MidpointRounding.AwayFromZero),
                });
                var forfeits = await deposits.ListAsync(e => e.MovementId == m.Id && e.EntryType == RtiVocabulary.Forfeit && e.BillingId == null, cancellationToken).ConfigureAwait(false);
                foreach (var forfeit in forfeits)
                {
                    lines.Add(new RtiDemurrageBillingLine
                    {
                        BillingId = billing.Id,
                        MovementId = m.Id,
                        UnitId = m.UnitId,
                        ContainerTypeId = m.ContainerTypeId,
                        Description = await texts.TextAsync("DOC.LINE_DEPOSIT_APPLIED", cancellationToken, ("type", type.Name), ("number", forfeit.EntryNumber)).ConfigureAwait(false),
                        Quantity = forfeit.Quantity,
                        LineTotal = -forfeit.Amount,
                    });
                    forfeit.BillingId = billing.Id;
                    deposits.Update(forfeit);
                }
            }

            billing.TotalAmount = lines.Sum(l => l.LineTotal);
            await billings.AddAsync(billing, cancellationToken).ConfigureAwait(false);
            foreach (var line in lines)
            {
                await billingLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            created.Add(RtiBillingDto.From(billing, lines));
        }

        return created;
    }

    private async Task<RtiBillingDto> ViewCoreAsync(RtiDemurrageBilling billing, CancellationToken cancellationToken)
    {
        var lines = await billingLines.ListAsync(l => l.BillingId == billing.Id, cancellationToken).ConfigureAwait(false);
        return RtiBillingDto.From(billing, lines.OrderBy(l => l.Id));
    }
}
