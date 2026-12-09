// <copyright file="AutomationPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Zero-click approval versus the human review queue (Laravel "AutomationPolicy"). A workflow without a rule of the tenant is safe by
/// default: nothing is approved without a person. Only suggestions that create or link an ERP record may be approved automatically;
/// alerts and recommendations (anomalies, insights) always wait for a person.
/// </summary>
/// <param name="rules">The automation rules of the tenant.</param>
public sealed class AutomationPolicy(IRepository<AiAutomationRule> rules)
{
    /// <summary>Determines whether a kind of suggestion may ever be approved automatically.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>True for the draft entities, the accounting codings and the reconciliation matches.</returns>
    public static bool IsAutomatable(string kind) =>
        SuggestionKinds.IsDraftEntity(kind)
        || string.Equals(kind, SuggestionKinds.AccountingCoding, StringComparison.Ordinal)
        || string.Equals(kind, SuggestionKinds.ReconciliationMatch, StringComparison.Ordinal);

    /// <summary>Gets the effective policy of a workflow.</summary>
    /// <param name="workflow">The workflow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public async Task<AutomationSettings> RuleAsync(string workflow, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflow);
        var stored = (await rules.ListAsync(r => r.Workflow == workflow, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (stored is null)
        {
            var piiHeavy = workflow.StartsWith("extraction_", StringComparison.Ordinal) || string.Equals(workflow, "accounting_coding", StringComparison.Ordinal);
            return new AutomationSettings(
                workflow,
                Enabled: true,
                AutoApprove: false,
                AiAutomationRule.DefaultMinConfidence,
                AiAutomationRule.DefaultMaxAutoAmount,
                piiHeavy ? DataClassifications.ConfidentialPii : DataClassifications.Internal,
                PreferredProvider: null,
                Configured: false);
        }

        return new AutomationSettings(
            workflow,
            stored.IsEnabled,
            stored.AutoApproveEnabled,
            stored.AutoApproveMinConfidence,
            stored.MaxAutoAmount,
            stored.DataClassification,
            stored.PreferredProvider,
            Configured: true);
    }

    /// <summary>Determines whether a proposal may be executed without a person.</summary>
    /// <param name="kind">The kind of the suggestion.</param>
    /// <param name="confidence">The confidence of the proposal.</param>
    /// <param name="amount">The amount of the proposal, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the tenant policy allows the automatic approval.</returns>
    public async Task<bool> AllowsAutoApprovalAsync(string kind, decimal confidence, decimal? amount, CancellationToken cancellationToken)
    {
        if (!IsAutomatable(kind))
        {
            return false;
        }

        var rule = await RuleAsync(SuggestionKinds.WorkflowOf(kind), cancellationToken).ConfigureAwait(false);
        return rule.Enabled && rule.AutoApprove && confidence >= rule.MinConfidence && UnderCeiling(rule.MaxAmount, amount);
    }

    private static bool UnderCeiling(decimal? ceiling, decimal? amount) => ceiling is null || amount is null || amount < ceiling;
}
