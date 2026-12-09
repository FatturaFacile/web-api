// <copyright file="AiAutomationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The policy of a tenant for one workflow (table "ai_automation_rules"): when the layer may act without a person and when the
/// item goes to the review workbench.
/// </summary>
public sealed class AiAutomationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The confidence at or above which a proposal is approved automatically when the tenant set no rule.</summary>
    public const decimal DefaultMinConfidence = 0.95m;

    /// <summary>The largest amount approved automatically when the tenant set no rule.</summary>
    public const decimal DefaultMaxAutoAmount = 1000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="AiAutomationRule"/> class.
    /// </summary>
    /// <param name="workflow">The workflow, one of <see cref="SuggestionKinds.Workflows"/>.</param>
    public AiAutomationRule(string workflow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflow);
        Workflow = workflow;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the workflow.</summary>
    public string Workflow { get; }

    /// <summary>Gets or sets a value indicating whether the workflow is switched on.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a confident proposal is executed without a person.</summary>
    public bool AutoApproveEnabled { get; set; }

    /// <summary>Gets or sets the confidence from which a proposal is executed without a person.</summary>
    public decimal AutoApproveMinConfidence { get; set; } = DefaultMinConfidence;

    /// <summary>Gets or sets the amount below which a proposal is executed without a person; without one the amount is not checked.</summary>
    public decimal? MaxAutoAmount { get; set; }

    /// <summary>Gets or sets the classification of the data of the workflow, one of <see cref="DataClassifications"/>.</summary>
    public string DataClassification { get; set; } = DataClassifications.Internal;

    /// <summary>Gets or sets the provider the workflow prefers.</summary>
    public string? PreferredProvider { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
