// <copyright file="AccountMappingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Builds the mapping overview of the posting roles (Laravel "AccountMappingService::overview").</summary>
/// <param name="templates">The account templates.</param>
/// <param name="mappings">The account mappings.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="profile">The tenant profile.</param>
public sealed class AccountMappingReader(
    IRepository<FxAccountTemplate> templates,
    IRepository<FxAccountMapping> mappings,
    IRepository<LedgerAccount> accounts,
    FxTenantProfile profile)
{
    /// <summary>Lists every role with its template and its mapping.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per role.</returns>
    public async Task<IReadOnlyList<AccountMappingDto>> OverviewAsync(CancellationToken cancellationToken)
    {
        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        var jurisdiction = facts.Jurisdiction;
        var suggested = await templates.ListAsync(t => t.Jurisdiction == jurisdiction, cancellationToken).ConfigureAwait(false);
        var mapped = await mappings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ids = mapped.Select(m => m.AccountId).Distinct().ToList();
        var ledger = ids.Count == 0 ? [] : await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var rows = new List<AccountMappingDto>();
        foreach (var role in FxAccountRoles.All)
        {
            var template = suggested.FirstOrDefault(t => string.Equals(t.Role, role, StringComparison.Ordinal));
            var mapping = mapped.FirstOrDefault(m => string.Equals(m.Role, role, StringComparison.Ordinal));
            var account = mapping is null ? null : ledger.FirstOrDefault(a => a.Id == mapping.AccountId);
            rows.Add(new AccountMappingDto
            {
                Role = role,
                StatementReference = template?.StatementReference,
                SuggestedCode = template?.SuggestedCode,
                LabelKey = template?.LabelKey,
                AccountId = mapping?.AccountId,
                AccountCode = account?.AccountCode,
                AccountName = account?.Name,
            });
        }

        return rows;
    }
}
