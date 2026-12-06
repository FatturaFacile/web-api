// <copyright file="StatementScheme.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A financial statement scheme of the tenant (table "gl_statement_schemes", Laravel "Modules\GeneralLedger\Models\StatementScheme"):
/// the layout of an income statement or of a balance sheet, whose rows are <see cref="StatementSchemeRow"/>.
/// </summary>
/// <param name="name">The name.</param>
/// <param name="statementType">The statement type (see <see cref="StatementSchemeRules"/>).</param>
/// <param name="description">The description, if any.</param>
public sealed class StatementScheme(string name, string statementType, string? description) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = CatalogText.Required(name, StatementSchemeRules.NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the statement type: "income_statement" or "balance_sheet".
    /// </summary>
    public string StatementType { get; } = StatementSchemeRules.StatementTypes.Contains(statementType, StringComparer.Ordinal)
        ? statementType
        : throw new ArgumentException("The statement type does not exist.", nameof(statementType));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; } = CatalogText.Optional(description, StatementSchemeRules.DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets a value indicating whether the scheme can be used to build a statement.
    /// </summary>
    public bool IsActive { get; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
