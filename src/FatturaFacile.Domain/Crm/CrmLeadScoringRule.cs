// <copyright file="CrmLeadScoringRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// A scoring rule. A rule with a <see cref="Category"/> is a demographic or behavioral rule; a rule with a
/// <see cref="RuleType"/> scores a lead field or the CRM activities logged on the lead.
/// </summary>
public sealed class CrmLeadScoringRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category: "demographic" or "behavioral".</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the rule type: "field" or "activity".</summary>
    public string? RuleType { get; set; }

    /// <summary>Gets or sets the lead field (or the metadata path of a behavioral rule).</summary>
    public string? Field { get; set; }

    /// <summary>Gets or sets the behaviour a behavioral rule counts.</summary>
    public string? EventType { get; set; }

    /// <summary>Gets or sets the comparison.</summary>
    public string? Operator { get; set; }

    /// <summary>Gets or sets the expected value as JSON.</summary>
    public string? Value { get; set; }

    /// <summary>Gets or sets the activity type an activity rule counts.</summary>
    public string? ActivityType { get; set; }

    /// <summary>Gets or sets the activity status an activity rule counts.</summary>
    public string? ActivityStatus { get; set; }

    /// <summary>Gets or sets the points, negative to lower the score.</summary>
    public int Points { get; set; }

    /// <summary>Gets or sets the most points an activity rule may give.</summary>
    public int? MaxPoints { get; set; }

    /// <summary>Gets or sets the most times a behavioral rule applies.</summary>
    public int? MaxApplications { get; set; }

    /// <summary>Gets or sets the days after which a behaviour no longer counts.</summary>
    public int? DecayDays { get; set; }

    /// <summary>Gets or sets the order of evaluation.</summary>
    public int Sequence { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether the rule is applied.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
