// <copyright file="WorkflowApprovalMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>A tiered approval matrix: conditions that must all hold and cumulative tiers by amount.</summary>
public sealed class WorkflowApprovalMatrix : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The priority used when none is given; the lowest number is evaluated first.</summary>
    public const int DefaultPriority = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject type of the documents.</summary>
    public string SubjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency of the matrix.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the evaluation priority.</summary>
    public int Priority { get; set; } = DefaultPriority;

    /// <summary>Gets or sets a value indicating whether the matrix is evaluated.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether this is the default matrix of its subject type.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets the functional amount below which a document is approved without anybody.</summary>
    public decimal? AutoApproveBelow { get; set; }

    /// <summary>Gets or sets the kind of the fallback approver.</summary>
    public string? FallbackApproverType { get; set; }

    /// <summary>Gets or sets the fallback approver: a user id or a role.</summary>
    public string? FallbackApproverValue { get; set; }

    /// <summary>Gets or sets the conditions, as a JSON list.</summary>
    public string ConditionsJson { get; set; } = "[]";

    /// <summary>Gets or sets the tiers, as a JSON list.</summary>
    public string TiersJson { get; set; } = "[]";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
