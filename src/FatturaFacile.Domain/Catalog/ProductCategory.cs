// <copyright file="ProductCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A product category of a tenant, optionally nested under a parent category (table "product_categories").
/// </summary>
/// <param name="name">The name (trimmed, at most <see cref="ProductCategory.NameMaxLength"/> characters).</param>
public sealed class ProductCategory(string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The code of a category made its own parent.
    /// </summary>
    public const string SelfParentCode = "category_self_parent";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the parent category, or <see langword="null"/> for a root category.
    /// </summary>
    public Guid? ParentId { get; private set; }

    /// <summary>
    /// Gets the name, unique per tenant.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Renames the category.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Moves the category under a parent, or to the root.
    /// </summary>
    /// <param name="parentId">The parent category, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The category would become its own parent.</exception>
    public void MoveUnder(Guid? parentId)
    {
        if (parentId == Id)
        {
            throw new BusinessRuleViolationException(SelfParentCode, "A category cannot be its own parent.");
        }

        ParentId = parentId;
    }
}
