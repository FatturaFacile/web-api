// <copyright file="AiInvocationTelemetry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// One AI invocation, written once and never changed: tokens, cost, latency, cache hit, redaction count and outcome (table
/// "ai_invocation_telemetries"). It carries no prompt and no answer.
/// </summary>
public sealed class AiInvocationTelemetry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest model name.</summary>
    public const int ModelMaxLength = 160;

    /// <summary>
    /// Initializes a new instance of the <see cref="AiInvocationTelemetry"/> class.
    /// </summary>
    /// <param name="taskCapability">The capability.</param>
    /// <param name="providerUsed">The provider that answered.</param>
    /// <param name="modelUsed">The model that answered.</param>
    /// <param name="status">The outcome.</param>
    public AiInvocationTelemetry(string taskCapability, string providerUsed, string modelUsed, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskCapability);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerUsed);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelUsed);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        TaskCapability = taskCapability;
        ProviderUsed = providerUsed;
        ModelUsed = modelUsed;
        Status = status;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who made the call.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets the capability.</summary>
    public string TaskCapability { get; }

    /// <summary>Gets the provider that answered.</summary>
    public string ProviderUsed { get; }

    /// <summary>Gets the model that answered.</summary>
    public string ModelUsed { get; }

    /// <summary>Gets or sets a value indicating whether the fallback answered.</summary>
    public bool IsFallback { get; set; }

    /// <summary>Gets or sets a value indicating whether the answer came from the cache.</summary>
    public bool IsCacheHit { get; set; }

    /// <summary>Gets or sets the tokens sent.</summary>
    public int InputTokens { get; set; }

    /// <summary>Gets or sets the tokens received.</summary>
    public int OutputTokens { get; set; }

    /// <summary>Gets or sets the estimated cost.</summary>
    public decimal EstimatedCost { get; set; }

    /// <summary>Gets or sets the currency of the cost.</summary>
    public string Currency { get; set; } = BudgetCurrencies.Chf;

    /// <summary>Gets or sets the latency in milliseconds.</summary>
    public int LatencyMs { get; set; }

    /// <summary>Gets or sets how many personal data items were redacted.</summary>
    public int PiiRedactedCount { get; set; }

    /// <summary>Gets the outcome.</summary>
    public string Status { get; }

    /// <summary>Gets or sets the error code of a failed call.</summary>
    public string? ErrorCode { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
