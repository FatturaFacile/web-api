// <copyright file="IntercompanyAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The pair of accounts of an intercompany relation that eliminate each other (Laravel "IntercompanyAccountMapping", table
/// "gl_intercompany_account_mappings"): an account of the first company and, if any, its counterpart of the second.
/// </summary>
/// <param name="relationId">The relation.</param>
/// <param name="mappingType">The type, see <see cref="ConsolidationVocabulary.MappingTypes"/>.</param>
/// <param name="accountAId">The account of the first company.</param>
/// <param name="accountBId">The account of the second company, if any.</param>
public sealed class IntercompanyAccountMapping(Guid relationId, string mappingType, Guid accountAId, Guid? accountBId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the relation.
    /// </summary>
    public Guid RelationId { get; } = relationId;

    /// <summary>
    /// Gets the mapping type.
    /// </summary>
    public string MappingType { get; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.MappingTypes, mappingType, nameof(mappingType));

    /// <summary>
    /// Gets the account of the first company.
    /// </summary>
    public Guid AccountAId { get; } = accountAId;

    /// <summary>
    /// Gets the account of the second company, if any.
    /// </summary>
    public Guid? AccountBId { get; } = accountBId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
