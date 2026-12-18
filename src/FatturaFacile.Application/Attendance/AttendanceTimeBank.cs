// <copyright file="AttendanceTimeBank.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// The time bank: the flexitime balance and the statutory overtime balance of an employee as the sum of immutable postings. A day is
/// posted once and, when its punches or corrections change, adjusted by the difference with what is already posted, so the balance
/// always equals the timesheets without ever rewriting the history.
/// </summary>
/// <param name="ledgers">The balances.</param>
/// <param name="postings">The postings.</param>
/// <param name="actors">The caller.</param>
public sealed class AttendanceTimeBank(IRepository<AttTimeBankLedger> ledgers, IRepository<AttTimeBankTransaction> postings, TimeActors actors)
{
    private const decimal Percent = 100m;
    private const int Decimals = 2;
    private readonly Dictionary<Guid, AttTimeBankLedger> _loaded = [];
    private readonly Dictionary<(Guid Sheet, string Bucket), Posted> _posted = [];
    private readonly HashSet<Guid> _added = [];

    /// <summary>Reads the balances of an employee without creating them.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored balances, or empty ones that are not stored.</returns>
    public async Task<AttTimeBankLedger> PeekAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _loaded.TryGetValue(userId, out var known)
            ? known
            : (await ledgers.ListAsync(l => l.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new AttTimeBankLedger { UserId = userId };
    }

    /// <summary>Reads the balances of an employee and stores them when they do not exist yet.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances.</returns>
    public async Task<AttTimeBankLedger> LedgerAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (_loaded.TryGetValue(userId, out var known))
        {
            return known;
        }

        var found = (await ledgers.ListAsync(l => l.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is null)
        {
            found = new AttTimeBankLedger { UserId = userId };
            await ledgers.AddAsync(found, cancellationToken).ConfigureAwait(false);
            _ = _added.Add(found.Id);
        }

        _loaded[userId] = found;
        return found;
    }

    /// <summary>Forgets what was read, after the changes of the request were saved.</summary>
    public void Release()
    {
        _loaded.Clear();
        _posted.Clear();
        _added.Clear();
    }

    /// <summary>Posts the flexitime delta and the statutory overtime of a timesheet: only the difference to what is already posted.</summary>
    /// <param name="sheet">The timesheet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task SyncAsync(AttTimesheet sheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        var ledger = await LedgerAsync(sheet.UserId, cancellationToken).ConfigureAwait(false);
        await PostDifferenceAsync(ledger, sheet, AttBuckets.Gleitzeit, sheet.DeltaFlextimeMinutes, cancellationToken).ConfigureAwait(false);
        await PostDifferenceAsync(ledger, sheet, AttBuckets.UeberzeitArg, sheet.SwissUeberzeitMinutes, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Takes paid-out overtime out of the bank at the monthly close.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="bucket">The balance.</param>
    /// <param name="minutes">The minutes paid out.</param>
    /// <param name="closureId">The closure that pays them.</param>
    /// <param name="effectiveDate">The day of the posting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task PayoutAsync(Guid userId, string bucket, int minutes, Guid closureId, DateOnly effectiveDate, CancellationToken cancellationToken)
    {
        if (minutes <= 0)
        {
            return;
        }

        var ledger = await LedgerAsync(userId, cancellationToken).ConfigureAwait(false);
        _ = await AppendAsync(ledger, new Posting(Timesheet: null, closureId, bucket, AttTransactionTypes.PayrollPayout, -minutes, effectiveDate, "overtime_payroll_payout", "monthly_closure", closureId, Notes: null), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a manual posting with its mandatory reason.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="bucket">The balance.</param>
    /// <param name="type">The kind of posting.</param>
    /// <param name="minutes">The minutes, negative to take time out.</param>
    /// <param name="effectiveDate">The day of the posting.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="reference">The record the posting refers to, as kind and identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posting.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One posting, passed as the facts of the record.")]
    public async Task<AttTimeBankTransaction> AdjustAsync(
        Guid userId,
        string bucket,
        string type,
        int minutes,
        DateOnly effectiveDate,
        string reason,
        string? notes,
        (string? Type, Guid? Id) reference,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reason);
        var ledger = await LedgerAsync(userId, cancellationToken).ConfigureAwait(false);
        return await AppendAsync(ledger, new Posting(Timesheet: null, Closure: null, bucket, type, minutes, effectiveDate, reason.Trim(), reference.Type, reference.Id, notes), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the telework counters of the year from the days with worked time.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="year">The year.</param>
    /// <param name="teleworkDays">The remote days.</param>
    /// <param name="workingDays">The days with worked time.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SetTeleworkAsync(Guid userId, int year, int teleworkDays, int workingDays, CancellationToken cancellationToken)
    {
        var ledger = await LedgerAsync(userId, cancellationToken).ConfigureAwait(false);
        ledger.YtdYear = year;
        ledger.TeleworkDaysYtd = teleworkDays;
        ledger.TotalWorkingDaysYtd = workingDays;
        ledger.TeleworkPercentageYtd = workingDays == 0 ? 0m : Math.Round(teleworkDays * Percent / workingDays, Decimals, MidpointRounding.AwayFromZero);
        Persist(ledger);
    }

    private async Task PostDifferenceAsync(AttTimeBankLedger ledger, AttTimesheet sheet, string bucket, int target, CancellationToken cancellationToken)
    {
        var key = (sheet.Id, bucket);
        if (!_posted.TryGetValue(key, out var posted))
        {
            var rows = await postings.ListAsync(
                t => t.TimesheetId == sheet.Id && t.Bucket == bucket && (t.Type == AttTransactionTypes.DailyDelta || t.Type == AttTransactionTypes.Adjustment),
                cancellationToken).ConfigureAwait(false);
            posted = new Posted(rows.Sum(t => t.Minutes), rows.Count > 0);
        }

        var difference = target - posted.Minutes;
        if (difference != 0)
        {
            var type = posted.Any ? AttTransactionTypes.Adjustment : AttTransactionTypes.DailyDelta;
            _ = await AppendAsync(ledger, new Posting(sheet.Id, Closure: null, bucket, type, difference, sheet.WorkDate, Reason: null, ReferenceType: null, ReferenceId: null, Notes: null), cancellationToken).ConfigureAwait(false);
            posted = new Posted(target, Any: true);
        }

        _posted[key] = posted;
    }

    private async Task<AttTimeBankTransaction> AppendAsync(AttTimeBankLedger ledger, Posting posting, CancellationToken cancellationToken)
    {
        var gleitzeit = string.Equals(posting.Bucket, AttBuckets.Gleitzeit, StringComparison.Ordinal);
        var balance = (gleitzeit ? ledger.GleitzeitBalanceMinutes : ledger.UeberzeitArgBalanceMinutes) + posting.Minutes;
        var transaction = new AttTimeBankTransaction
        {
            LedgerId = ledger.Id,
            UserId = ledger.UserId,
            TimesheetId = posting.Timesheet,
            MonthlyClosureId = posting.Closure,
            Bucket = posting.Bucket,
            Type = posting.Type,
            Minutes = posting.Minutes,
            BalanceAfterMinutes = balance,
            EffectiveDate = posting.EffectiveDate,
            ReasonCode = posting.Reason,
            ReferenceType = posting.ReferenceType,
            ReferenceId = posting.ReferenceId,
            Notes = posting.Notes,
            CreatedByUserId = actors.RequireUserId(),
        };
        await postings.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        if (gleitzeit)
        {
            ledger.GleitzeitBalanceMinutes = balance;
        }
        else
        {
            ledger.UeberzeitArgBalanceMinutes = balance;
        }

        Persist(ledger);
        return transaction;
    }

    private void Persist(AttTimeBankLedger ledger)
    {
        if (!_added.Contains(ledger.Id))
        {
            ledgers.Update(ledger);
        }
    }

    private sealed record Posted(int Minutes, bool Any);

    private sealed record Posting(Guid? Timesheet, Guid? Closure, string Bucket, string Type, int Minutes, DateOnly EffectiveDate, string? Reason, string? ReferenceType, Guid? ReferenceId, string? Notes);
}
