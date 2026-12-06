// <copyright file="GrIrAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The accounts of the GR/IR closing for an accounting standard (table "grir_account_mappings"): a row of a tenant wins over
/// the default row without tenant. The mapping is read-only in this API (no endpoint writes it).
/// </summary>
/// <param name="accountingStandard">The accounting standard.</param>
/// <param name="clearingAccountCode">The GR/IR clearing account code.</param>
/// <param name="clearingAccountName">The clearing account name.</param>
/// <param name="accruedAccountCode">The accrued liability account code.</param>
/// <param name="accruedAccountName">The accrued liability account name.</param>
public sealed class GrIrAccountMapping(string accountingStandard, string clearingAccountCode, string clearingAccountName, string accruedAccountCode, string accruedAccountName)
    : BaseEnterpriseEntity
{
    /// <summary>
    /// Gets the tenant of the mapping, or <see langword="null"/> for a default row.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the accounting standard.
    /// </summary>
    public string AccountingStandard { get; } = CatalogText.Required(accountingStandard, 255, nameof(accountingStandard));

    /// <summary>
    /// Gets the GR/IR clearing account code.
    /// </summary>
    public string ClearingAccountCode { get; } = CatalogText.Required(clearingAccountCode, 255, nameof(clearingAccountCode));

    /// <summary>
    /// Gets the clearing account name.
    /// </summary>
    public string ClearingAccountName { get; } = CatalogText.Required(clearingAccountName, 255, nameof(clearingAccountName));

    /// <summary>
    /// Gets the accrued liability account code.
    /// </summary>
    public string AccruedAccountCode { get; } = CatalogText.Required(accruedAccountCode, 255, nameof(accruedAccountCode));

    /// <summary>
    /// Gets the accrued liability account name.
    /// </summary>
    public string AccruedAccountName { get; } = CatalogText.Required(accruedAccountName, 255, nameof(accruedAccountName));

    /// <summary>
    /// Gets a value indicating whether the mapping is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Assigns the tenant the mapping belongs to.
    /// </summary>
    /// <param name="tenantId">The tenant, or <see langword="null"/> for a default row.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Switches the mapping on or off.
    /// </summary>
    /// <param name="active">Whether the mapping is in use.</param>
    public void SetActive(bool active) => IsActive = active;
}
