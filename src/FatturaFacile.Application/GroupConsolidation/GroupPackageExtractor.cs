// <copyright file="GroupPackageExtractor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the trial balance of a company of the platform as a reporting package.</summary>
/// <param name="ledger">The reader of the books of another company.</param>
/// <param name="directory">The companies the user can reach.</param>
/// <param name="gate">The module permissions.</param>
/// <param name="currentUser">The signed in user.</param>
public sealed class GroupPackageExtractor(IMemberLedgerReader ledger, ConsolidationTenantDirectory directory, IModuleAccessGate gate, ICurrentUserService currentUser)
{
    private const string LedgerModule = "ledger";

    /// <summary>Reads the rows, only if the user may read the books of the company of the entity.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="node">The entity.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<GroupPackageRow>> ExtractAsync(GroupPerimeter perimeter, OwnershipNode node, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        ArgumentNullException.ThrowIfNull(node);
        return ExtractCoreAsync(perimeter, node, cancellationToken);
    }

    private static string NatureOf(string accountType) => accountType switch
    {
        "asset" or "wip" => "asset",
        "liability" => "liability",
        "equity" => "equity",
        "revenue" => "revenue",
        _ => "expense",
    };

    private static void EnsureSize(int accounts)
    {
        if (accounts == 0)
        {
            throw GroupConsolidationErrors.LedgerEmpty();
        }

        if (accounts > GroupPackageParser.MaxRows)
        {
            throw GroupConsolidationErrors.PackageTooLarge(GroupPackageParser.MaxRows);
        }
    }

    private async Task<IReadOnlyList<GroupPackageRow>> ExtractCoreAsync(GroupPerimeter perimeter, OwnershipNode node, CancellationToken cancellationToken)
    {
        var company = node.CompanyTenantId ?? throw GroupConsolidationErrors.NodeIsExternal();
        if (!await directory.IsAccessibleAsync(company, cancellationToken).ConfigureAwait(false)
            || !await gate.AllowsAsync(currentUser.UserId, company, LedgerModule, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }

        var closing = await ledger.ReadAsync(company, perimeter.PeriodStart, perimeter.PeriodEnd, cancellationToken).ConfigureAwait(false);
        var previous = await ledger.ReadAsync(company, perimeter.PeriodStart.AddYears(-1), perimeter.PeriodStart.AddDays(-1), cancellationToken).ConfigureAwait(false);
        var opening = previous.Accounts.GroupBy(a => a.AccountCode, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Sum(a => a.Net), StringComparer.Ordinal);
        EnsureSize(closing.Accounts.Count);

        return
        [
            .. closing.Accounts.Select((account, index) =>
            {
                var nature = NatureOf(account.AccountType);
                var balanceSheet = !string.Equals(nature, "revenue", StringComparison.Ordinal) && !string.Equals(nature, "expense", StringComparison.Ordinal);
                return new GroupPackageRow
                {
                    Row = index + 1,
                    AccountCode = account.AccountCode,
                    AccountName = account.AccountName,
                    Nature = nature,
                    Debit = GroupMath.Round(Math.Max(0m, account.Net)),
                    Credit = GroupMath.Round(Math.Max(0m, -account.Net)),
                    OpeningBalance = balanceSheet && opening.TryGetValue(account.AccountCode, out var balance) ? GroupMath.Round(balance) : null,
                };
            }),
        ];
    }
}
