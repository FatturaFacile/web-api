// <copyright file="AiAuditEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The kinds of event written to the AI audit trail.
/// </summary>
public static class AiAuditEvents
{
    /// <summary>A provider was configured.</summary>
    public const string ProviderConfigured = "provider_configured";

    /// <summary>An automation rule was configured.</summary>
    public const string AutomationRuleConfigured = "automation_rule_configured";

    /// <summary>A suggestion entered the review queue.</summary>
    public const string SuggestionCreated = "suggestion_created";

    /// <summary>A suggestion was rejected.</summary>
    public const string SuggestionRejected = "suggestion_rejected";

    /// <summary>The automatic approval of a suggestion failed.</summary>
    public const string AutoApprovalFailed = "auto_approval_failed";

    /// <summary>The batch embedding of the knowledge index ran.</summary>
    public const string IndexRebuilt = "index_rebuilt";

    /// <summary>Predictive insights were generated.</summary>
    public const string InsightsGenerated = "insights_generated";

    /// <summary>Gets the event of the approval of a suggestion.</summary>
    /// <param name="status">The new status of the suggestion.</param>
    /// <returns>The event type, "suggestion_" and the status.</returns>
    public static string SuggestionDecided(string status) => "suggestion_" + status;
}
