// <copyright file="SupplierCategory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A category of suppliers (table "supplier_categories").
/// </summary>
/// <param name="code">The code of the category.</param>
/// <param name="name">The name of the category.</param>
public sealed class SupplierCategory(string code, string name) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the code and of the name.
    /// </summary>
    public const int TextMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the code of the category.
    /// </summary>
    public string Code { get; private set; } = CatalogText.Required(code, TextMaxLength, nameof(code));

    /// <summary>
    /// Gets the name of the category.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, TextMaxLength, nameof(name));

    /// <summary>
    /// Gets the description of the category.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the category can still be assigned.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Describes the category.
    /// </summary>
    /// <param name="code">The code of the category.</param>
    /// <param name="name">The name of the category.</param>
    /// <param name="description">The description, or <see langword="null"/>.</param>
    /// <param name="isActive">Whether the category can still be assigned.</param>
    public void Describe(string code, string name, string? description, bool isActive)
    {
        Code = CatalogText.Required(code, TextMaxLength, nameof(code));
        Name = CatalogText.Required(name, TextMaxLength, nameof(name));
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        IsActive = isActive;
    }
}
