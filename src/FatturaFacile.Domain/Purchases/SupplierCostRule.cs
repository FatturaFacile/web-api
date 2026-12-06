// <copyright file="SupplierCostRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A rule that sends the supplies of a supplier, optionally only the lines with a keyword, to a cost account (table
/// "supplier_cost_rules").
/// </summary>
/// <param name="supplierId">The supplier contact.</param>
/// <param name="keyword">The keyword a line description has to contain, or <see langword="null"/> for every line.</param>
/// <param name="costAccountId">The cost account of the chart of accounts.</param>
public sealed class SupplierCostRule(Guid supplierId, string? keyword, Guid costAccountId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The minimum length of a keyword.
    /// </summary>
    public const int KeywordMinLength = 2;

    /// <summary>
    /// The maximum length of a keyword.
    /// </summary>
    public const int KeywordMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the keyword a line description has to contain, or <see langword="null"/> for every line of the supplier.
    /// </summary>
    public string? Keyword { get; } = CatalogText.Optional(keyword, KeywordMaxLength, nameof(keyword));

    /// <summary>
    /// Gets the cost account of the chart of accounts.
    /// </summary>
    public Guid CostAccountId { get; } = costAccountId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
