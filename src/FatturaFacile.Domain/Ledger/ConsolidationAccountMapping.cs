// <copyright file="ConsolidationAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The mapping of an account of a member to an account of the group chart (Laravel "ConsolidationAccountMapping", table
/// "gl_consolidation_account_mappings").
/// </summary>
/// <param name="groupId">The group.</param>
/// <param name="memberTenantId">The tenant of the member.</param>
/// <param name="accountId">The account of the member.</param>
/// <param name="groupAccountCode">The code of the account of the group chart.</param>
/// <param name="groupAccountName">The name of the account of the group chart, if any.</param>
public sealed class ConsolidationAccountMapping(Guid groupId, Guid memberTenantId, Guid accountId, string groupAccountCode, string? groupAccountName) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the group account name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group.
    /// </summary>
    public Guid GroupId { get; } = groupId;

    /// <summary>
    /// Gets the tenant of the member.
    /// </summary>
    public Guid MemberTenantId { get; } = memberTenantId;

    /// <summary>
    /// Gets the account of the member.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the code of the account of the group chart.
    /// </summary>
    public string GroupAccountCode { get; } = CatalogText.Required(groupAccountCode, ConsolidationGroup.CodeMaxLength, nameof(groupAccountCode));

    /// <summary>
    /// Gets the name of the account of the group chart.
    /// </summary>
    public string? GroupAccountName { get; } = CatalogText.Optional(groupAccountName, NameMaxLength, nameof(groupAccountName));

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
