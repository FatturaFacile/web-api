// <copyright file="UnitOfMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A unit of measure (table "units_of_measure"): shared rows have no tenant and are read-only for tenant users.
/// </summary>
/// <param name="code">The code (trimmed, at most <see cref="UnitOfMeasure.CodeMaxLength"/> characters).</param>
/// <param name="name">The name (trimmed, at most <see cref="UnitOfMeasure.NameMaxLength"/> characters).</param>
public sealed class UnitOfMeasure(string code, string name) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 10;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 50;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code, unique per tenant.
    /// </summary>
    public string Code { get; private set; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the code.
    /// </summary>
    /// <param name="code">The new code.</param>
    public void Recode(string code) => Code = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Renames the unit.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));
}
