// <copyright file="LegacyLedgerMigrator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// Moves the legacy desktop general ledger rows (the chart of accounts, the entries and their lines of the old prima nota) of the
/// active tenant into the module chart and the module journal. The run is idempotent: an entry that is already in the module
/// journal (its source is <see cref="JournalTypes.LegacyGeneralLedgerSource"/> with the identifier of the legacy entry) is not
/// booked again, and an account is matched by its code before one is created. The legacy rows are left untouched as the archive.
/// </summary>
/// <param name="legacy">The legacy desktop unit of work.</param>
/// <param name="accounts">The ledger account repository.</param>
/// <param name="entries">The journal entry repository.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="calendar">The desktop fiscal calendar.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="unitOfWork">The unit of work of the module journal.</param>
/// <param name="actor">The actor of the postings.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one migration.")]
public sealed class LegacyLedgerMigrator(
    FatturaFacile.Application.Common.Interfaces.IUnitOfWork legacy,
    IRepository<LedgerAccount> accounts,
    IRepository<JournalEntry> entries,
    JournalPostingService posting,
    DesktopFiscalCalendar calendar,
    FiscalPeriodResolver periods,
    IUnitOfWork unitOfWork,
    ClosingActor actor)
{
    private const string EntryNumberPrefix = "LG";

    /// <summary>
    /// Returns the account type of the module for a legacy account type, deriving it from the normal balance when the legacy value
    /// is not one of the module types.
    /// </summary>
    /// <param name="legacyType">The legacy account type.</param>
    /// <param name="normalBalance">The legacy normal balance.</param>
    /// <returns>A valid module account type.</returns>
    public static string MapAccountType(string? legacyType, string? normalBalance)
    {
        var type = legacyType?.Trim().ToLowerInvariant();
        return type switch
        {
            _ when LedgerAccountTypes.IsValid(type) => type!,
            "cost" or "costs" => LedgerAccountTypes.Expense,
            "income" or "revenues" => LedgerAccountTypes.Revenue,
            "payable" or "payables" => LedgerAccountTypes.Liability,
            "receivable" or "receivables" => LedgerAccountTypes.Asset,
            _ => string.Equals(MapNormalBalance(normalBalance), NormalBalances.Credit, StringComparison.Ordinal) ? LedgerAccountTypes.Liability : LedgerAccountTypes.Asset,
        };
    }

    /// <summary>
    /// Returns the account type of a legacy account. The legacy row carries two type columns (the older "type" and the "account_type"
    /// that defaults to asset): the first one that names something other than the default wins.
    /// </summary>
    /// <param name="account">The legacy account.</param>
    /// <returns>A valid module account type.</returns>
    public static string ResolveAccountType(ChartOfAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);

        var specific = new[] { account.AccountType, account.Type }
            .FirstOrDefault(static t => LedgerAccountTypes.IsValid(t?.Trim().ToLowerInvariant()) && !string.Equals(t!.Trim(), LedgerAccountTypes.Asset, StringComparison.OrdinalIgnoreCase));
        return MapAccountType(specific ?? account.AccountType, account.NormalBalance);
    }

    /// <summary>
    /// Returns the normal balance of the module for a legacy normal balance (debit unless the legacy value is credit).
    /// </summary>
    /// <param name="normalBalance">The legacy normal balance.</param>
    /// <returns>A valid module normal balance.</returns>
    public static string MapNormalBalance(string? normalBalance) =>
        string.Equals(normalBalance?.Trim(), NormalBalances.Credit, StringComparison.OrdinalIgnoreCase) ? NormalBalances.Credit : NormalBalances.Debit;

    /// <summary>
    /// Moves the legacy rows of the active tenant that are not in the module journal yet.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was moved and what could not be.</returns>
    public Task<LegacyLedgerMigrationResult> MigrateAsync(CancellationToken cancellationToken = default) => MigrateCoreAsync(cancellationToken);

    private static string LegacyCode(ChartOfAccount account) =>
        string.IsNullOrWhiteSpace(account.AccountCode) ? account.Code?.Trim() ?? string.Empty : account.AccountCode.Trim();

    private async Task<LegacyLedgerMigrationResult> MigrateCoreAsync(CancellationToken cancellationToken)
    {
        var (accountMap, accountsCreated) = await MapAccountsAsync(cancellationToken).ConfigureAwait(false);
        var legacyEntries = await legacy.Repository<GeneralLedgerEntry>().FindAsync(e => e.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        if (legacyEntries.Count == 0)
        {
            if (accountsCreated == 0)
            {
                return LegacyLedgerMigrationResult.Empty;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return LegacyLedgerMigrationResult.Empty with { AccountsCreated = accountsCreated };
        }

        var migrated = (await entries.ListAsync(e => e.SourceDocumentType == JournalTypes.LegacyGeneralLedgerSource, cancellationToken).ConfigureAwait(false))
            .Where(static e => e.SourceDocumentId is not null)
            .ToDictionary(static e => e.SourceDocumentId!.Value);
        var pending = legacyEntries
            .Where(e => !migrated.ContainsKey(e.Id))
            .OrderBy(static e => e.PostingDate)
            .ThenBy(static e => e.EntryNumber, StringComparer.Ordinal)
            .ToList();
        var alreadyMigrated = legacyEntries.Count - pending.Count;

        var legacyLines = (await legacy.Repository<GeneralLedgerLine>().FindAsync(static _ => true, cancellationToken).ConfigureAwait(false)).ToLookup(static l => l.GeneralLedgerEntryId);
        var usedNumbers = (await entries.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(static e => e.EntryNumber).ToHashSet(StringComparer.Ordinal);

        List<string> problems = [];
        var booked = 0;
        foreach (var entry in pending)
        {
            var problem = await TryMigrateAsync(entry, [.. legacyLines[entry.Id].OrderBy(static l => l.LineNumber)], accountMap, usedNumbers, migrated, cancellationToken).ConfigureAwait(false);
            if (problem is null)
            {
                booked++;
            }
            else
            {
                problems.Add(problem);
            }
        }

        var linked = await LinkReversalsAsync(legacyEntries, migrated, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new LegacyLedgerMigrationResult(accountsCreated, booked, alreadyMigrated, linked, problems);
    }

    private async Task<(Dictionary<Guid, Guid> Map, int Created)> MapAccountsAsync(CancellationToken cancellationToken)
    {
        var legacyAccounts = await legacy.Repository<ChartOfAccount>().FindAsync(a => a.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var existing = (await accounts.ListAsync(a => a.DeletedAt == null, cancellationToken).ConfigureAwait(false))
            .GroupBy(static a => a.AccountCode, StringComparer.Ordinal)
            .ToDictionary(static g => g.Key, static g => g.First().Id, StringComparer.Ordinal);

        Dictionary<Guid, Guid> map = [];
        var created = 0;
        foreach (var legacyAccount in legacyAccounts.OrderBy(static a => LegacyCode(a), StringComparer.Ordinal))
        {
            var code = LegacyCode(legacyAccount);
            if (code.Length == 0)
            {
                continue;
            }

            if (!existing.TryGetValue(code, out var moduleId))
            {
                var type = ResolveAccountType(legacyAccount);
                LedgerAccount account = new(code, string.IsNullOrWhiteSpace(legacyAccount.Name) ? code : legacyAccount.Name, type, MapNormalBalance(legacyAccount.NormalBalance));
                account.SetStandard(legacyAccount.Standard);
                account.SetCurrency(legacyAccount.Currency);
                account.SetAccountClass(legacyAccount.AccountClass);
                account.SetAllowsManualPosting(legacyAccount.AllowsManualPosting);
                account.SetActive(legacyAccount.IsActive);
                await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
                moduleId = account.Id;
                existing[code] = moduleId;
                created++;
            }

            map[legacyAccount.Id] = moduleId;
        }

        return (map, created);
    }

    private async Task<string?> TryMigrateAsync(
        GeneralLedgerEntry entry,
        List<GeneralLedgerLine> lines,
        Dictionary<Guid, Guid> accountMap,
        HashSet<string> usedNumbers,
        Dictionary<Guid, JournalEntry> migrated,
        CancellationToken cancellationToken)
    {
        var label = entry.EntryNumber + " (" + entry.Id.ToString("D", CultureInfo.InvariantCulture) + ")";
        var posted = lines.Where(static l => l.Debit != 0m || l.Credit != 0m).ToList();
        if (posted.Count == 0)
        {
            return label + ": the entry has no line with an amount.";
        }

        if (posted.Exists(l => !accountMap.ContainsKey(l.AccountId)))
        {
            return label + ": a line points to an account that is not in the chart.";
        }

        if (!JournalPostingService.ValidateBalance([.. posted.Select(static l => new BalanceLine(l.Debit, l.Credit, ExchangeRate: null, Currency: null))]))
        {
            return label + ": the entry is not balanced.";
        }

        var day = DateOnly.FromDateTime(entry.PostingDate);
        try
        {
            await calendar.EnsureOpenAsync(day, cancellationToken).ConfigureAwait(false);
            var period = await periods.ForDateAsync(day, cancellationToken).ConfigureAwait(false);
            var number = string.IsNullOrWhiteSpace(entry.EntryNumber) || entry.EntryNumber.Length > JournalTypes.EntryNumberMaxLength || usedNumbers.Contains(entry.EntryNumber)
                ? SourcePosting.NewEntryNumber(EntryNumberPrefix)
                : entry.EntryNumber;
            var result = await posting.CreateAndPostAsync(
                new JournalPostingRequest
                {
                    FiscalPeriodId = period.Id,
                    PostingDate = day,
                    DocumentDate = DateOnly.FromDateTime(entry.DocumentDate),
                    Description = string.IsNullOrWhiteSpace(entry.Description) ? entry.EntryNumber : entry.Description,
                    SourceDocumentType = JournalTypes.LegacyGeneralLedgerSource,
                    SourceDocumentId = entry.Id,
                    EntryNumber = number,
                    LedgerType = DesktopLedgerBooks.ToLedgerType(entry.LedgerType),
                    JournalType = entry.ReversalOfEntryId is null ? JournalTypes.Standard : JournalTypes.Reversing,
                    Status = entry.IsLocked ? JournalStatuses.Posted : JournalStatuses.Draft,
                    Lines =
                    [
                        .. posted.Select(l => new JournalPostingLine
                        {
                            AccountId = accountMap[l.AccountId],
                            DebitAmount = l.Debit,
                            CreditAmount = l.Credit,
                            Description = string.IsNullOrWhiteSpace(l.Description) ? entry.Description : l.Description,
                            CostCenterId = l.CostCenterId,
                        }),
                    ],
                },
                actor.Id,
                cancellationToken).ConfigureAwait(false);

            _ = usedNumbers.Add(result.Entry.EntryNumber);
            migrated[entry.Id] = result.Entry;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return null;
        }
        catch (DomainException exception)
        {
            return label + ": " + exception.Message;
        }
    }

    private async Task<int> LinkReversalsAsync(IReadOnlyList<GeneralLedgerEntry> legacyEntries, Dictionary<Guid, JournalEntry> migrated, CancellationToken cancellationToken)
    {
        var linked = 0;
        foreach (var legacyReversal in legacyEntries.Where(static e => e.ReversalOfEntryId is not null))
        {
            if (!migrated.TryGetValue(legacyReversal.Id, out var reversalSeen)
                || !migrated.TryGetValue(legacyReversal.ReversalOfEntryId!.Value, out var originalSeen))
            {
                continue;
            }

            var reversal = await entries.GetByIdAsync(reversalSeen.Id, cancellationToken).ConfigureAwait(false);
            var original = await entries.GetByIdAsync(originalSeen.Id, cancellationToken).ConfigureAwait(false);
            if (reversal is null || original is null || original.ReversalJournalEntryId is not null || !original.IsPosted)
            {
                continue;
            }

            reversal.ReverseOf(original.Id);
            original.MarkReversed(reversal.PostingDate, reversal.Id, actor.UtcNow, actor.Id);
            entries.Update(original);
            entries.Update(reversal);
            linked++;
        }

        return linked;
    }
}
