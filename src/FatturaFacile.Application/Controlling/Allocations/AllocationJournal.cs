// <copyright file="AllocationJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Builds the analytical postings of a run: a pair per transfer, so that the run balances to zero, and the mirror lines of a reversal.</summary>
public static class AllocationJournal
{
    /// <summary>Builds the postings of a run, dated the last day of its month.</summary>
    /// <param name="run">The run.</param>
    /// <param name="transfers">The transfers.</param>
    /// <returns>A credit on the source and a debit on the recipient for every transfer.</returns>
    public static IEnumerable<ControllingLedgerEntry> Post(CostAllocationRun run, IReadOnlyList<AllocationTransferDto> transfers)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(transfers);
        var date = new DateOnly(run.FiscalYear, run.FiscalMonth, DateTime.DaysInMonth(run.FiscalYear, run.FiscalMonth));
        return transfers.SelectMany(transfer =>
        {
            var toJob = string.Equals(transfer.RecipientType, AllocationContract.JobRecipient, StringComparison.Ordinal);
            var debited = transfer.RecipientId;
            return new[]
            {
                Line(run, date, transfer.RuleId, transfer.SourceCostCenterId, job: null, -transfer.Amount, $"Overhead allocation out ({transfer.DriverType})"),
                Line(run, date, transfer.RuleId, toJob ? null : debited, toJob ? debited : null, transfer.Amount, $"Overhead allocation in ({transfer.DriverType})"),
            };
        });
    }

    /// <summary>Builds the mirror of a posting, so that the audit trail keeps both movements.</summary>
    /// <param name="entry">The posting of the run.</param>
    /// <returns>The posting with the opposite amount.</returns>
    public static ControllingLedgerEntry Mirror(ControllingLedgerEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new ControllingLedgerEntry
        {
            PostingDate = entry.PostingDate,
            FiscalYear = entry.FiscalYear,
            FiscalMonth = entry.FiscalMonth,
            SourceType = ControllingContract.AllocationSource,
            SourceId = entry.SourceId,
            NatureType = entry.NatureType,
            CostCenterId = entry.CostCenterId,
            JobId = entry.JobId,
            IsAllocated = true,
            AllocationRunId = entry.AllocationRunId,
            Amount = -entry.Amount,
            Description = Truncate($"Reversal of {entry.Description}"),
        };
    }

    private static ControllingLedgerEntry Line(CostAllocationRun run, DateOnly date, Guid ruleId, Guid? center, Guid? job, decimal amount, string description) => new()
    {
        PostingDate = date,
        FiscalYear = run.FiscalYear,
        FiscalMonth = run.FiscalMonth,
        SourceType = ControllingContract.AllocationSource,
        SourceId = ruleId,
        NatureType = AllocationContract.PostingNature,
        CostCenterId = center,
        JobId = job,
        IsAllocated = true,
        AllocationRunId = run.Id,
        Amount = amount,
        Description = description,
    };

    private static string Truncate(string text) => text.Length <= 255 ? text : text[..255];
}
