// <copyright file="InvocationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// The outcomes of an AI invocation, as written to the telemetry (Laravel "InvocationStatus").
/// </summary>
public static class InvocationStatuses
{
    /// <summary>The longest status name.</summary>
    public const int MaxLength = 40;

    /// <summary>The primary provider answered.</summary>
    public const string Success = "Success";

    /// <summary>The spent budget degraded the call to a local model.</summary>
    public const string DegradedLocal = "DegradedLocal";

    /// <summary>The fallback provider answered after the primary failed.</summary>
    public const string FallbackSuccess = "FallbackSuccess";

    /// <summary>The call was stopped because the monthly budget is spent.</summary>
    public const string BlockedBudget = "BlockedBudget";

    /// <summary>The call was stopped by the data residency mode.</summary>
    public const string BlockedResidency = "BlockedResidency";

    /// <summary>Every candidate provider failed.</summary>
    public const string Failed = "Failed";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Success, DegradedLocal, FallbackSuccess, BlockedBudget, BlockedResidency, Failed];
}
