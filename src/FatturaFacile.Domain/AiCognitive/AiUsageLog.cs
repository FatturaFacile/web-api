// <copyright file="AiUsageLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// One model call (table "ai_usage_logs"): tokens, cost, latency and outcome. It never holds the prompt.
/// </summary>
public sealed class AiUsageLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a call that succeeded.</summary>
    public const string StatusOk = "ok";

    /// <summary>The status of a call that failed.</summary>
    public const string StatusError = "error";

    /// <summary>
    /// Initializes a new instance of the <see cref="AiUsageLog"/> class.
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="taskType">What the call was for.</param>
    /// <param name="dataClassification">The classification of the data.</param>
    /// <param name="status">The outcome.</param>
    public AiUsageLog(string provider, string taskType, string dataClassification, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(taskType);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataClassification);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Provider = provider;
        TaskType = taskType;
        DataClassification = dataClassification;
        Status = status;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who triggered the call.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets the provider.</summary>
    public string Provider { get; }

    /// <summary>Gets or sets the model.</summary>
    public string? Model { get; set; }

    /// <summary>Gets what the call was for.</summary>
    public string TaskType { get; }

    /// <summary>Gets the classification of the data.</summary>
    public string DataClassification { get; }

    /// <summary>Gets or sets the tokens of the prompt.</summary>
    public int PromptTokens { get; set; }

    /// <summary>Gets or sets the tokens of the answer.</summary>
    public int CompletionTokens { get; set; }

    /// <summary>Gets or sets all the tokens.</summary>
    public int TotalTokens { get; set; }

    /// <summary>Gets or sets the cost in US dollars.</summary>
    public decimal CostUsd { get; set; }

    /// <summary>Gets or sets the duration of the call in milliseconds.</summary>
    public int LatencyMs { get; set; }

    /// <summary>Gets or sets a value indicating whether the answer came from the cache.</summary>
    public bool CacheHit { get; set; }

    /// <summary>Gets or sets a value indicating whether personal data was masked.</summary>
    public bool PiiMasked { get; set; }

    /// <summary>Gets the outcome: "ok" or the kind of failure.</summary>
    public string Status { get; }

    /// <summary>Gets or sets the error of a failed call.</summary>
    public string? Error { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
