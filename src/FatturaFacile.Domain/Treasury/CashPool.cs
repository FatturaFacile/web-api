// <copyright file="CashPool.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A cash pool: the other bank accounts of the same currency sweep what exceeds the target balance floor to its header account, table
/// "cash_pools" (Laravel "CashPool").
/// </summary>
public sealed class CashPool : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The structure that sweeps the accounts to zero.</summary>
    public const string ZeroBalanceAccount = "zero_balance_account";

    /// <summary>The longest pool name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashPool"/> class, active.
    /// </summary>
    /// <param name="poolName">The name of the pool.</param>
    /// <param name="headerBankAccountId">The bank account that collects the sweeps.</param>
    /// <param name="currency">The ISO 4217 currency of the pool.</param>
    /// <param name="targetBalanceFloor">The balance an account keeps after a sweep.</param>
    public CashPool(string poolName, Guid headerBankAccountId, string currency, decimal targetBalanceFloor)
    {
        PoolName = CatalogText.Required(poolName, NameMaxLength, nameof(poolName));
        PoolStructure = ZeroBalanceAccount;
        HeaderBankAccountId = headerBankAccountId;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        SweepingFrequency = "daily";
        TargetBalanceFloor = targetBalanceFloor;
        IsActive = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashPool"/> class for the persistence layer.
    /// </summary>
    private CashPool()
    {
        PoolName = string.Empty;
        PoolStructure = string.Empty;
        Currency = string.Empty;
        SweepingFrequency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the name of the pool.</summary>
    public string PoolName { get; }

    /// <summary>Gets the structure of the pool (zero balance, target balance or notional pooling).</summary>
    public string PoolStructure { get; }

    /// <summary>Gets the bank account that collects the sweeps.</summary>
    public Guid HeaderBankAccountId { get; }

    /// <summary>Gets the currency of the pool.</summary>
    public string Currency { get; }

    /// <summary>Gets how often the pool is swept (daily, weekly or biweekly).</summary>
    public string SweepingFrequency { get; }

    /// <summary>Gets the balance an account keeps after a sweep.</summary>
    public decimal TargetBalanceFloor { get; }

    /// <summary>Gets the balance above which an account is swept (informative).</summary>
    public decimal TargetBalanceCeiling { get; private set; }

    /// <summary>Gets a value indicating whether the pool is active.</summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the balance above which an account is swept.
    /// </summary>
    /// <param name="ceiling">The ceiling.</param>
    public void SetCeiling(decimal ceiling) => TargetBalanceCeiling = ceiling;

    /// <summary>
    /// Deactivates the pool.
    /// </summary>
    public void Deactivate() => IsActive = false;
}
