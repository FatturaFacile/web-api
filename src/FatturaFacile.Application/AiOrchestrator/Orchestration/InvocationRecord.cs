// <copyright file="InvocationRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// The values of one telemetry row.
/// </summary>
/// <param name="Capability">The capability.</param>
/// <param name="Provider">The provider that answered or was stopped.</param>
/// <param name="Model">The model.</param>
/// <param name="Status">The outcome, one of <see cref="FatturaFacile.Domain.AiOrchestrator.InvocationStatuses"/>.</param>
/// <param name="Currency">The currency of the cost.</param>
public sealed record InvocationRecord(string Capability, string Provider, string Model, string Status, string Currency)
{
    /// <summary>Gets the tokens sent.</summary>
    public int InputTokens { get; init; }

    /// <summary>Gets the tokens received.</summary>
    public int OutputTokens { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the duration in milliseconds.</summary>
    public int LatencyMs { get; init; }

    /// <summary>Gets how many personal data items were hidden.</summary>
    public int PiiRedacted { get; init; }

    /// <summary>Gets a value indicating whether the fallback answered.</summary>
    public bool Fallback { get; init; }

    /// <summary>Gets the error code of a stopped call.</summary>
    public string? ErrorCode { get; init; }
}
