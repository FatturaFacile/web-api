// <copyright file="StockItemCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A category of stock items (table "stock_item_categories"); it carries the default valuation method of its items.
/// </summary>
/// <param name="code">The code (at most 50 characters, unique per tenant).</param>
/// <param name="name">The name (at most 150 characters).</param>
public sealed class StockItemCategory(string code, string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// The default valuation method.
    /// </summary>
    public const string DefaultValuationMethod = "fifo";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the category belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the parent category, if any.
    /// </summary>
    public Guid? ParentCategoryId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets the valuation method: "fifo", "moving_average" or "standard_cost".
    /// </summary>
    public string ValuationMethod { get; private set; } = DefaultValuationMethod;

    /// <summary>
    /// Gets the inventory ledger account of the category.
    /// </summary>
    public Guid? InventoryAccountId { get; private set; }

    /// <summary>
    /// Gets the cost of goods sold ledger account of the category.
    /// </summary>
    public Guid? CogsAccountId { get; private set; }

    /// <summary>
    /// Gets the purchase price variance ledger account of the category.
    /// </summary>
    public Guid? PpvAccountId { get; private set; }

    /// <summary>
    /// Gets the landed cost clearing ledger account of the category.
    /// </summary>
    public Guid? LandedCostClearingAccountId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Places the category under a parent and a company.
    /// </summary>
    /// <param name="parentCategoryId">The parent category.</param>
    /// <param name="companyId">The company.</param>
    public void Place(Guid? parentCategoryId, Guid? companyId)
    {
        ParentCategoryId = parentCategoryId;
        CompanyId = companyId;
    }

    /// <summary>
    /// Sets the ledger accounts of the category.
    /// </summary>
    /// <param name="inventoryAccountId">The inventory account.</param>
    /// <param name="cogsAccountId">The cost of goods sold account.</param>
    /// <param name="ppvAccountId">The purchase price variance account.</param>
    /// <param name="landedCostClearingAccountId">The landed cost clearing account.</param>
    public void SetAccounts(Guid? inventoryAccountId, Guid? cogsAccountId, Guid? ppvAccountId, Guid? landedCostClearingAccountId)
    {
        InventoryAccountId = inventoryAccountId;
        CogsAccountId = cogsAccountId;
        PpvAccountId = ppvAccountId;
        LandedCostClearingAccountId = landedCostClearingAccountId;
    }

    /// <summary>
    /// Sets the valuation method.
    /// </summary>
    /// <param name="valuationMethod">The valuation method.</param>
    public void SetValuationMethod(string valuationMethod)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valuationMethod);
        ValuationMethod = valuationMethod;
    }
}
