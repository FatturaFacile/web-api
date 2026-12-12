// <copyright file="AccountDefaultReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The account of every posting role: the company row, else the global row, else the built-in account (Laravel "AccountDefaultService").
/// </summary>
/// <param name="defaults">The stored rows.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class AccountDefaultReader(IRepository<PortfolioAccountDefault> defaults, ITenantProvider tenantProvider)
{
    /// <summary>Reads every role.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts, in the order of the roles.</returns>
    public async Task<IReadOnlyList<AccountDefaultDto>> AllAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId;
        var rows = await defaults.ListAsync(d => d.TenantId == null || d.TenantId == tenant, cancellationToken).ConfigureAwait(false);
        return [.. PortfolioAccountRoles.All.Select(role => Effective(role, rows))];
    }

    /// <summary>Gets the account a posting uses for a role; a switched-off row is skipped.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The role does not exist.</exception>
    public async Task<PortfolioAccountRole> PostingAccountAsync(string role, CancellationToken cancellationToken)
    {
        var builtIn = PortfolioAccountRoles.Find(role) ?? throw BillsPortfolioErrors.UnknownRole();
        var tenant = tenantProvider.TenantId;
        var rows = await defaults.ListAsync(d => d.Role == role && d.IsActive && (d.TenantId == null || d.TenantId == tenant), cancellationToken).ConfigureAwait(false);
        var row = rows.OrderBy(d => d.TenantId is null).FirstOrDefault();
        return row is null ? builtIn : new PortfolioAccountRole(role, row.AccountCode, row.AccountName, row.AccountType, row.NormalBalance);
    }

    private static AccountDefaultDto Effective(PortfolioAccountRole role, IReadOnlyList<PortfolioAccountDefault> rows)
    {
        var candidates = rows.Where(r => string.Equals(r.Role, role.Role, StringComparison.Ordinal)).OrderBy(r => r.TenantId is null).ToList();
        return candidates.Count == 0
            ? new AccountDefaultDto(role.Role, role.Code, role.Name, role.AccountType, role.NormalBalance, IsActive: true, IsCustom: false)
            : new AccountDefaultDto(role.Role, candidates[0].AccountCode, candidates[0].AccountName, candidates[0].AccountType, candidates[0].NormalBalance, candidates[0].IsActive, candidates[0].TenantId is not null);
    }
}
