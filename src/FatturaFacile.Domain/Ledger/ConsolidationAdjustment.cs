// <copyright file="ConsolidationAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An adjustment of a consolidation run (Laravel "ConsolidationAdjustment", table "gl_consolidation_adjustments"): an elimination or
/// another entry of the consolidation, made of lines in the group chart.
/// </summary>
/// <param name="runId">The run.</param>
/// <param name="adjustmentType">The type, see <see cref="ConsolidationVocabulary.AdjustmentTypes"/>.</param>
/// <param name="relationId">The intercompany relation the adjustment comes from, if any.</param>
/// <param name="memberTenantId">The member the adjustment is about, if any.</param>
/// <param name="description">The description, cut at 255 characters.</param>
/// <param name="amount">The amount of the adjustment.</param>
public sealed class ConsolidationAdjustment(Guid runId, string adjustmentType, Guid? relationId, Guid? memberTenantId, string description, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// Gets the tenant that owns the group.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the run.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the type of the adjustment.
    /// </summary>
    public string AdjustmentType { get; } = ConsolidationVocabulary.Require(ConsolidationVocabulary.AdjustmentTypes, adjustmentType, nameof(adjustmentType));

    /// <summary>
    /// Gets the intercompany relation, if any.
    /// </summary>
    public Guid? RelationId { get; } = relationId;

    /// <summary>
    /// Gets the member, if any.
    /// </summary>
    public Guid? MemberTenantId { get; } = memberTenantId;

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = Truncate(CatalogText.Required(description, int.MaxValue, nameof(description)));

    /// <summary>
    /// Gets the amount of the adjustment.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    private static string Truncate(string value) => value.Length <= DescriptionMaxLength ? value : value[..DescriptionMaxLength];
}
