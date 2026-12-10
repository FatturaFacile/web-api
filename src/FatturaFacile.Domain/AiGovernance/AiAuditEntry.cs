// <copyright file="AiAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// What the AI gateway reports about one execution, to be written to the transparency register. It carries counts per kind of
/// personal data and redacted previews, never the personal data themselves.
/// </summary>
public sealed record AiAuditEntry
{
    /// <summary>Gets the user who triggered the execution.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the correlation identifier of the execution.</summary>
    public string CorrelationId { get; init; } = string.Empty;

    /// <summary>Gets the feature, see <see cref="FeatureCodes"/>.</summary>
    public string FeatureCode { get; init; } = FeatureCodes.Copilot;

    /// <summary>Gets the sensitivity class, see <see cref="DataSensitivityClasses"/>.</summary>
    public string DataSensitivityClass { get; init; } = DataSensitivityClasses.Internal;

    /// <summary>Gets what the result would change, see <see cref="ActionCategories"/>.</summary>
    public string ActionCategory { get; init; } = ActionCategories.None;

    /// <summary>Gets the provider that served the call.</summary>
    public string? ProviderUsed { get; init; }

    /// <summary>Gets the model that served the call.</summary>
    public string? ModelUsed { get; init; }

    /// <summary>Gets the region of the call.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets a value indicating whether the call stayed on a sovereign route.</summary>
    public bool IsSovereignRoute { get; init; }

    /// <summary>Gets the number of personal data found per kind.</summary>
    public IReadOnlyDictionary<string, int> PiiCounts { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the redacted prompt.</summary>
    public string? PromptPreview { get; init; }

    /// <summary>Gets the redacted response.</summary>
    public string? ResponsePreview { get; init; }

    /// <summary>Gets the outcome, see <see cref="AuditStatuses"/>.</summary>
    public string Status { get; init; } = AuditStatuses.Completed;

    /// <summary>Gets a value indicating whether a human has to review the result.</summary>
    public bool RequiresHitl { get; init; }

    /// <summary>Gets the review state, see <see cref="HitlStatuses"/>.</summary>
    public string HitlStatus { get; init; } = HitlStatuses.NotRequired;

    /// <summary>Gets the duration of the call in milliseconds.</summary>
    public int LatencyMs { get; init; }
}
