// <copyright file="CrmOpportunityStageHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A stage change of an opportunity (table "crm_opportunity_stage_history").</summary>
public sealed class CrmOpportunityStageHistory : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the opportunity id.</summary>
    public Guid OpportunityId { get; set; }

    /// <summary>Gets or sets the from stage id.</summary>
    public Guid? FromStageId { get; set; }

    /// <summary>Gets or sets the to stage id.</summary>
    public Guid ToStageId { get; set; }

    /// <summary>Gets or sets the changed by user id.</summary>
    public Guid? ChangedByUserId { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the probability.</summary>
    public decimal Probability { get; set; }

    /// <summary>Gets or sets the weighted amount.</summary>
    public decimal WeightedAmount { get; set; }

    /// <summary>Gets or sets the loss reason code.</summary>
    public string? LossReasonCode { get; set; }

    /// <summary>Gets or sets the winning competitor.</summary>
    public string? WinningCompetitor { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
