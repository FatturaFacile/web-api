// <copyright file="SalesCommissionSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The accounts the commission accrual posts to (table "sales_commission_settings", one row per tenant). There are no
/// defaults: without the accounts a statement waits for the ledger.
/// </summary>
public sealed class SalesCommissionSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the expense account the commissions are charged to.
    /// </summary>
    public Guid? ExpenseAccountId { get; private set; }

    /// <summary>
    /// Gets the liability account the commissions to pay are credited to.
    /// </summary>
    public Guid? PayableAccountId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the accounts of the accrual.
    /// </summary>
    /// <param name="expenseAccountId">The expense account.</param>
    /// <param name="payableAccountId">The payable account.</param>
    public void SetAccounts(Guid expenseAccountId, Guid payableAccountId)
    {
        ExpenseAccountId = expenseAccountId;
        PayableAccountId = payableAccountId;
    }
}
