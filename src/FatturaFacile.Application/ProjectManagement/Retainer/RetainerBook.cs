// <copyright file="RetainerBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>
/// The prepaid retainer / hour bank (monte ore) of a billing contract (Mod 081): the allowance plus the top-ups, burned down by the
/// approved billable hours of the project, oldest first. An entry is burned whole and only while the balance covers it, so an entry the
/// bank cannot cover stays to be billed as time and materials. When the balance falls to the low balance threshold the contract records
/// the alert once, until a top-up lifts the balance back above it. The caller owns the transaction.
/// </summary>
/// <param name="ledger">The retainer movements.</param>
/// <param name="contracts">The billing contracts.</param>
/// <param name="entries">The time entries.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class RetainerBook(
    IRepository<PrjRetainerLedgerEntry> ledger,
    IRepository<PrjBillingContract> contracts,
    IRepository<PrjTimeEntry> entries,
    PrjJournal journal,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Refuses a contract that has no prepaid retainer.</summary>
    /// <param name="contract">The contract.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The model does not draw on a retainer.</exception>
    public static void EnsureRetainer(PrjBillingContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        if (!PrjBillingVocabulary.UsesRetainer(contract.BillingModel))
        {
            throw BillingErrors.NotARetainer();
        }
    }

    /// <summary>Gets the balance of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public Task<RetainerBalanceDto> BalanceAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return BalanceCoreAsync(contract, cancellationToken);
    }

    /// <summary>Gets the latest movements of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="limit">How many movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements, most recent first.</returns>
    public Task<IReadOnlyList<PrjRetainerLedgerEntry>> LatestAsync(PrjBillingContract contract, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return LatestCoreAsync(contract, limit, cancellationToken);
    }

    /// <summary>Gets the time entries a contract's prepaid bank burned (none for contracts without a retainer).</summary>
    /// <param name="contract">The contract, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the entries.</returns>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Callers need O(1) membership tests.")]
    public async Task<HashSet<Guid>> CoveredEntryIdsAsync(PrjBillingContract? contract, CancellationToken cancellationToken)
    {
        return contract is null || !PrjBillingVocabulary.UsesRetainer(contract.BillingModel)
            ? []
            : await ConsumedEntryIdsAsync(contract.Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the time entries the bank burned.</summary>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the entries.</returns>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Callers need O(1) membership tests.")]
    public async Task<HashSet<Guid>> ConsumedEntryIdsAsync(Guid contractId, CancellationToken cancellationToken)
    {
        var found = await ledger
            .ListAsync(e => e.BillingContractId == contractId && e.EntryType == PrjBillingVocabulary.RetainerConsumption && e.SourceType == PrjBillingVocabulary.RetainerSourceTimesheet, cancellationToken)
            .ConfigureAwait(false);
        return [.. found.Where(e => e.SourceId is not null).Select(e => e.SourceId!.Value)];
    }

    /// <summary>Adds prepaid hours or amount received from the customer.</summary>
    /// <param name="project">The project.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="hours">The hours.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="date">The date.</param>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The contract has no retainer.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">Nothing is topped up.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of one movement.")]
    public Task<PrjRetainerLedgerEntry> TopUpAsync(PrjProject project, PrjBillingContract contract, decimal hours, decimal amount, DateOnly date, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(contract);
        return TopUpCoreAsync(project, contract, hours, amount, date, note, cancellationToken);
    }

    /// <summary>Burns the approved billable hours up to a date against the bank.</summary>
    /// <param name="project">The project.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="upTo">The last day burned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was burned.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The contract has no retainer.</exception>
    public Task<RetainerConsumptionDto> ConsumeAsync(PrjProject project, PrjBillingContract contract, DateOnly upTo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(contract);
        return ConsumeCoreAsync(project, contract, upTo, cancellationToken);
    }

    private static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<RetainerBalanceDto> BalanceCoreAsync(PrjBillingContract contract, CancellationToken cancellationToken) =>
        (await TotalsAsync(contract, cancellationToken).ConfigureAwait(false)).ToDto(contract);

    private async Task<IReadOnlyList<PrjRetainerLedgerEntry>> LatestCoreAsync(PrjBillingContract contract, int limit, CancellationToken cancellationToken)
    {
        var found = await ledger.ListAsync(e => e.BillingContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(e => e.EntryDate).ThenByDescending(e => e.CreatedAt).Take(limit)];
    }

    private async Task<RetainerTotals> TotalsAsync(PrjBillingContract contract, CancellationToken cancellationToken) =>
        RetainerTotals.Of(contract, await ledger.ListAsync(e => e.BillingContractId == contract.Id, cancellationToken).ConfigureAwait(false));

    private async Task<PrjRetainerLedgerEntry> TopUpCoreAsync(PrjProject project, PrjBillingContract contract, decimal hours, decimal amount, DateOnly date, string? note, CancellationToken cancellationToken)
    {
        if (hours <= 0m && amount <= 0m)
        {
            throw BillingErrors.TopUpEmpty();
        }

        EnsureRetainer(contract);
        var before = await TotalsAsync(contract, cancellationToken).ConfigureAwait(false);
        var entry = new PrjRetainerLedgerEntry
        {
            ProjectId = project.Id,
            BillingContractId = contract.Id,
            EntryType = PrjBillingVocabulary.RetainerTopUp,
            EntryDate = date,
            Hours = CostFigures.Unit(hours),
            Amount = CostFigures.Unit(amount),
            BalanceHoursAfter = CostFigures.Unit(before.RemainingHours + hours),
            BalanceAmountAfter = CostFigures.Unit(before.RemainingAmount + amount),
            Note = note,
        };
        entry.AssignCompany(project.CompanyId);
        await ledger.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        var after = RetainerTotals.Of(contract, [.. await ledger.ListAsync(e => e.BillingContractId == contract.Id, cancellationToken).ConfigureAwait(false), entry]);
        if (contract.LowBalanceAlertedAt is not null && !after.IsLow)
        {
            contract.LowBalanceAlertedAt = null;
            contracts.Update(contract);
        }

        await journal.RecordAsync(
            project,
            "retainer_top_up",
            $"Retainer topped up by {Text(entry.Hours)} h / {Text(entry.Amount)}",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["remaining_hours"] = CostFigures.Amount(after.RemainingHours), ["remaining_amount"] = CostFigures.Amount(after.RemainingAmount) },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entry;
    }

    private async Task<RetainerConsumptionDto> ConsumeCoreAsync(PrjProject project, PrjBillingContract contract, DateOnly upTo, CancellationToken cancellationToken)
    {
        EnsureRetainer(contract);
        var totals = await TotalsAsync(contract, cancellationToken).ConfigureAwait(false);
        var consumed = await ConsumedEntryIdsAsync(contract.Id, cancellationToken).ConfigureAwait(false);
        var waiting = (await entries
            .ListAsync(e => e.ProjectId == project.Id && e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable && e.InvoiceId == null && e.WorkDate <= upTo, cancellationToken)
            .ConfigureAwait(false)).Where(e => !consumed.Contains(e.Id)).OrderBy(e => e.WorkDate).ThenBy(e => e.Id).ToList();
        var remainingHours = totals.RemainingHours;
        var remainingAmount = totals.RemainingAmount;
        var burnedHours = 0m;
        var burnedAmount = 0m;
        var ids = new List<Guid>();
        foreach (var sheet in waiting)
        {
            if ((totals.ByHours ? sheet.HoursWorked : sheet.TotalCharge) > (totals.ByHours ? remainingHours : remainingAmount))
            {
                break;
            }

            remainingHours -= sheet.HoursWorked;
            remainingAmount -= sheet.TotalCharge;
            burnedHours += sheet.HoursWorked;
            burnedAmount += sheet.TotalCharge;
            ids.Add(sheet.Id);
            var entry = new PrjRetainerLedgerEntry
            {
                ProjectId = project.Id,
                BillingContractId = contract.Id,
                EntryType = PrjBillingVocabulary.RetainerConsumption,
                SourceType = PrjBillingVocabulary.RetainerSourceTimesheet,
                SourceId = sheet.Id,
                EntryDate = sheet.WorkDate,
                Hours = CostFigures.Unit(sheet.HoursWorked),
                Amount = CostFigures.Unit(sheet.TotalCharge),
                BalanceHoursAfter = CostFigures.Unit(remainingHours),
                BalanceAmountAfter = CostFigures.Unit(remainingAmount),
            };
            entry.AssignCompany(project.CompanyId);
            await ledger.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        if (ids.Count > 0)
        {
            await RaiseLowBalanceAsync(contract, cancellationToken).ConfigureAwait(false);
            await journal.RecordAsync(
                project,
                "retainer_consumed",
                $"Retainer burned by {Text(CostFigures.Amount(burnedHours))} h",
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["timesheets"] = ids.Count },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new RetainerConsumptionDto { ConsumedHours = CostFigures.Amount(burnedHours), ConsumedAmount = CostFigures.Amount(burnedAmount), TimesheetIds = ids };
    }

    private async Task RaiseLowBalanceAsync(PrjBillingContract contract, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var totals = await TotalsAsync(contract, cancellationToken).ConfigureAwait(false);
        if (!totals.IsLow || contract.LowBalanceAlertedAt is not null)
        {
            return;
        }

        contract.LowBalanceAlertedAt = clock.GetUtcNow().UtcDateTime;
        contracts.Update(contract);
    }
}
