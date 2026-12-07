// <copyright file="IntercompanyRelation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An intercompany relation of a consolidation group (Laravel "IntercompanyRelation", table "gl_intercompany_relations"): a pair of
/// members that trade with each other, with the tolerance of the reconciliation of their balances.
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="entityATenantId">The tenant of the first company.</param>
/// <param name="entityBTenantId">The tenant of the second company.</param>
public sealed class IntercompanyRelation(Guid groupId, Guid entityATenantId, Guid entityBTenantId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The tolerance of a new relation.
    /// </summary>
    public const decimal DefaultTolerance = 0.01m;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>
    /// The number of decimals of the tolerance.
    /// </summary>
    public const int ToleranceDecimals = 4;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the tenant of the first company.
    /// </summary>
    public Guid EntityATenantId { get; } = entityATenantId;

    /// <summary>
    /// Gets the tenant of the second company.
    /// </summary>
    public Guid EntityBTenantId { get; } = entityBTenantId != entityATenantId
        ? entityBTenantId
        : throw new ArgumentException("A relation pairs two different companies.", nameof(entityBTenantId));

    /// <summary>
    /// Gets the difference of the two balances that is still reconciled.
    /// </summary>
    public decimal ToleranceAmount { get; private set; } = DefaultTolerance;

    /// <summary>
    /// Gets the currency the balances are compared in, if fixed.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the terms of the relation.
    /// </summary>
    /// <param name="tolerance">The tolerance, 0 or more.</param>
    /// <param name="currency">The ISO 4217 code, or <see langword="null"/> to compare in the group currency.</param>
    /// <param name="description">The description, or <see langword="null"/> for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">The tolerance is negative.</exception>
    public void Describe(decimal tolerance, string? currency, string? description)
    {
        ToleranceAmount = tolerance >= 0 ? tolerance : throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "The tolerance cannot be negative.");
        Currency = CatalogText.Optional(currency, ConsolidationGroup.CurrencyLength, nameof(currency))?.ToUpperInvariant();
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
    }
}
