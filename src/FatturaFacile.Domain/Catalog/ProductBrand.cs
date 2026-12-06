// <copyright file="ProductBrand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A product brand of a tenant (table "product_brands").
/// </summary>
/// <param name="name">The name (trimmed, at most <see cref="ProductBrand.NameMaxLength"/> characters).</param>
public sealed class ProductBrand(string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name, unique per tenant.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Renames the brand.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));
}
