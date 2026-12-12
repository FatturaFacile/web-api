// <copyright file="PortfolioAccountDefault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The ledger account a posting role of the portfolio uses, table "portfolio_account_defaults" (Laravel "AccountDefault").
/// </summary>
/// <param name="role">The posting role.</param>
public sealed class PortfolioAccountDefault(string role) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the posting role.</summary>
    public string Role { get; } = role;

    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; private set; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; private set; } = string.Empty;

    /// <summary>Gets the account type.</summary>
    public string AccountType { get; private set; } = string.Empty;

    /// <summary>Gets the normal balance.</summary>
    public string NormalBalance { get; private set; } = string.Empty;

    /// <summary>Gets a value indicating whether the account is used.</summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Points the role at an account.</summary>
    /// <param name="code">The account code.</param>
    /// <param name="name">The account name.</param>
    /// <param name="accountType">The account type.</param>
    /// <param name="normalBalance">The normal balance.</param>
    /// <param name="isActive">Whether the account is used.</param>
    public void Point(string code, string name, string accountType, string normalBalance, bool isActive)
    {
        AccountCode = code;
        AccountName = name;
        AccountType = accountType;
        NormalBalance = normalBalance;
        IsActive = isActive;
    }
}
