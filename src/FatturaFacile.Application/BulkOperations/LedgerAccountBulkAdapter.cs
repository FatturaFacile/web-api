// <copyright file="LedgerAccountBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The chart of accounts.</summary>
/// <param name="repository">The accounts.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class LedgerAccountBulkAdapter(IRepository<LedgerAccount> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<LedgerAccount>(repository, executor, tenant)
{
    private static readonly string[] DebitTypes = [LedgerAccountTypes.Asset, LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs, LedgerAccountTypes.Wip];

    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["chart_of_accounts"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["AccountId"];

    /// <inheritdoc/>
    protected override string? Label(LedgerAccount record) => record?.AccountCode;

    /// <inheritdoc/>
    protected override void EnsureRemovable(LedgerAccount record)
    {
        if (record?.IsSystem == true)
        {
            throw new BusinessRuleViolationException("bulk_system_account", "A system account cannot be modified.");
        }
    }

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(LedgerAccount record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["code"] = record.AccountCode,
            ["name"] = record.Name,
            ["type"] = record.AccountType,
            ["standard"] = record.Standard,
            ["description"] = record.Description,
            ["currency"] = record.Currency,
            ["is_active"] = Format(record.IsActive),
            ["is_postable"] = Format(record.IsPostable),
            ["parent_account_id"] = record.ParentAccountId?.ToString("D"),
        };
    }

    /// <inheritdoc/>
    protected override async Task<LedgerAccount> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        var code = Text(values, "code")!.Trim();
        var taken = await Executor.CountAsync(Repository.Query().Where(a => a.AccountCode == code), cancellationToken).ConfigureAwait(false);
        return taken > 0
            ? throw new BusinessRuleViolationException("bulk_code_taken", "The code is already used.")
            : new LedgerAccount(code, Text(values, "name")!, Text(values, "type")!, NormalBalance(Text(values, "type")!));
    }

    /// <inheritdoc/>
    protected override Task ApplyAsync(LedgerAccount record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ApplyCoreAsync(record, values, changed, cancellationToken);
    }

    private static string NormalBalance(string type) =>
        DebitTypes.Contains(type, StringComparer.Ordinal)
            ? NormalBalances.Debit
            : NormalBalances.Credit;

    private async Task ApplyCoreAsync(LedgerAccount record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        if (record.IsSystem)
        {
            throw new BusinessRuleViolationException("bulk_system_account", "A system account cannot be modified.");
        }

        var moved = Touches(changed, "code", "parent_account_id");
        if (Touches(changed, "code"))
        {
            record.Recode(Text(values, "code")!);
        }

        if (Touches(changed, "name"))
        {
            record.Rename(Text(values, "name")!);
        }

        if (Touches(changed, "type") && Text(values, "type") is { } type)
        {
            record.SetAccountType(type);
            record.SetNormalBalance(NormalBalance(type));
        }

        if (Touches(changed, "standard"))
        {
            record.SetStandard(Text(values, "standard"));
        }

        if (Touches(changed, "description"))
        {
            record.Describe(Text(values, "description"));
        }

        if (Touches(changed, "currency"))
        {
            record.SetCurrency(Text(values, "currency"));
        }

        if (Touches(changed, "is_active"))
        {
            record.SetActive(Flag(values, "is_active", record.IsActive));
        }

        if (Touches(changed, "is_postable"))
        {
            record.SetPostable(Flag(values, "is_postable", record.IsPostable));
        }

        if (moved)
        {
            var parentId = Id(values, "parent_account_id");
            var all = await Executor.ToListAsync(Repository.Query().OrderBy(a => a.Id), cancellationToken).ConfigureAwait(false);
            BulkHierarchy.Ensure(record.Id, parentId, all.ToDictionary(a => a.Id, a => a.ParentAccountId));
            record.PlaceUnder(parentId is { } id ? all.FirstOrDefault(a => a.Id == id) : null);
        }
    }
}
