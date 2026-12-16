// <copyright file="LeaseLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>
/// Writes the lease journals in the currency of the lease (the ledger converts to the accounting currency). A contract that names
/// an account uses it; otherwise the default code of the Laravel configuration is used, created on first use. Callers run inside
/// a transaction and save the changes.
/// </summary>
/// <param name="poster">The journal poster.</param>
/// <param name="defaults">The default accounts of the chart.</param>
public sealed class LeaseLedgerPoster(LedgerSourcePoster poster, LedgerDefaultAccounts defaults)
{
    /// <summary>The source type of the initial recognition.</summary>
    public const string RecognitionSource = "lease_recognition";

    /// <summary>The source type of a period.</summary>
    public const string PeriodSource = "lease_period";

    /// <summary>The source type of a remeasurement.</summary>
    public const string RemeasurementSource = "lease_remeasurement";

    private const string EntryPrefix = "LSE";

    private enum Role
    {
        RightOfUse = 0,
        AccumulatedDepreciation = 1,
        Liability = 2,
        Clearing = 3,
        Interest = 4,
        Depreciation = 5,
        Result = 6,
    }

    /// <summary>Initial recognition: the asset against the liability, the costs net of incentives through the clearing account.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="version">The initial version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid> PostRecognitionAsync(LeaseContract contract, LeaseScheduleVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(version);
        var clearing = version.RouAfter - version.LiabilityAfter;
        const string Costs = "Initial direct costs net of incentives";
        List<(Role, decimal, decimal, string)> drafts =
        [
            (Role.RightOfUse, version.RouAfter, 0m, "Right-of-use asset at commencement"),
            (Role.Liability, 0m, version.LiabilityAfter, "Lease liability at commencement"),
            (Role.Clearing, Math.Max(0m, -clearing), Math.Max(0m, clearing), Costs),
        ];
        return PostAsync(contract, (RecognitionSource, contract.Id), (contract.CommencementDate, $"Lease recognition {contract.Number}", $"{contract.Number}/REC"), drafts, cancellationToken);
    }

    /// <summary>A period: interest, depreciation and the payment due against the lessor payable.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="line">The schedule row.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid> PostPeriodAsync(LeaseContract contract, LeaseScheduleLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(line);
        var period = line.PeriodNumber.ToString(CultureInfo.InvariantCulture);
        var interest = "Interest on lease liability, period " + period;
        var depreciation = "Depreciation of right-of-use asset, period " + period;
        var payment = "Lease payment due, period " + period;
        List<(Role, decimal, decimal, string)> drafts =
        [
            (Role.Interest, Math.Max(0m, line.Interest), 0m, interest),
            (Role.Liability, 0m, Math.Max(0m, line.Interest), interest),
            (Role.Depreciation, line.Depreciation, 0m, depreciation),
            (Role.AccumulatedDepreciation, 0m, line.Depreciation, depreciation),
            (Role.Liability, line.Payment, 0m, payment),
            (Role.Clearing, 0m, line.Payment, payment),
        ];
        return PostAsync(contract, (PeriodSource, line.Id), (line.PeriodEnd, $"Lease {contract.Number} period {period}", $"{contract.Number}/{period}"), drafts, cancellationToken);
    }

    /// <summary>A remeasurement: the change of the liability against the asset, the excess of a reduction as a gain.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="version">The new version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when nothing changed.</returns>
    public Task<Guid?> PostRemeasurementAsync(LeaseContract contract, LeaseScheduleVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(version);
        return PostRemeasurementCoreAsync(contract, version, cancellationToken);
    }

    private async Task<Guid?> PostRemeasurementCoreAsync(LeaseContract contract, LeaseScheduleVersion version, CancellationToken cancellationToken)
    {
        if (version.LiabilityAdjustment == 0m)
        {
            return null;
        }

        var liability = version.LiabilityAdjustment;
        var asset = version.RouAdjustment;
        List<(Role, decimal, decimal, string)> drafts =
        [
            (Role.RightOfUse, Math.Max(0m, asset), Math.Max(0m, -asset), "Remeasurement of the right-of-use asset"),
            (Role.Liability, Math.Max(0m, -liability), Math.Max(0m, liability), "Remeasurement of the lease liability"),
            (Role.Result, 0m, version.ResultAmount, "Remeasurement gain beyond the right-of-use asset"),
        ];
        var number = version.VersionNumber.ToString(CultureInfo.InvariantCulture);
        var header = (version.EffectiveDate, $"Lease remeasurement {contract.Number} v{number}", $"{contract.Number}/V{number}");
        return await PostAsync(contract, (RemeasurementSource, version.Id), header, drafts, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> PostAsync(
        LeaseContract contract,
        (string Type, Guid Id) source,
        (DateOnly Date, string Description, string Number) header,
        IReadOnlyList<(Role Role, decimal Debit, decimal Credit, string Description)> drafts,
        CancellationToken cancellationToken)
    {
        var lines = new List<JournalPostingLine>();
        foreach (var draft in drafts.Where(d => d.Debit > 0m || d.Credit > 0m))
        {
            lines.Add(new JournalPostingLine
            {
                AccountId = await AccountAsync(contract, draft.Role, cancellationToken).ConfigureAwait(false),
                DebitAmount = draft.Debit,
                CreditAmount = draft.Credit,
                Description = draft.Description,
                Currency = contract.Currency,
            });
        }

        var posting = new SourcePosting(source.Type, source.Id, header.Date, header.Description, lines, header.Number, SourcePosting.NewEntryNumber(EntryPrefix));
        var posted = await poster.PostAsync(posting, cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> AccountAsync(LeaseContract contract, Role role, CancellationToken cancellationToken)
    {
        var (chosen, code, name, type, balance) = role switch
        {
            Role.RightOfUse => (contract.RouAssetAccountId, "1670", "Right-of-use assets (Diritti d'uso)", LedgerAccountTypes.Asset, NormalBalances.Debit),
            Role.AccumulatedDepreciation => (contract.AccumulatedDepreciationAccountId, "1675", "Accumulated depreciation of right-of-use assets", LedgerAccountTypes.Asset, NormalBalances.Credit),
            Role.Liability => (contract.LeaseLiabilityAccountId, "2450", "Lease liabilities (Debiti per leasing)", LedgerAccountTypes.Liability, NormalBalances.Credit),
            Role.Clearing => (null, "2460", "Lease settlement clearing (Lessor payables)", LedgerAccountTypes.Liability, NormalBalances.Credit),
            Role.Interest => (contract.InterestExpenseAccountId, "6850", "Interest on lease liabilities", LedgerAccountTypes.Expense, NormalBalances.Debit),
            Role.Depreciation => (contract.DepreciationExpenseAccountId, "6410", "Depreciation of right-of-use assets", LedgerAccountTypes.Expense, NormalBalances.Debit),
            Role.Result => (null, "6860", "Lease remeasurement result", LedgerAccountTypes.Expense, NormalBalances.Debit),
            _ => throw new InvalidOperationException("Unknown lease account role."),
        };
        return chosen ?? await defaults.ByCodeAsync(code, name, type, balance, cancellationToken).ConfigureAwait(false);
    }
}
