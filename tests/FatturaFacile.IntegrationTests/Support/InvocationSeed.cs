// <copyright file="InvocationSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The values of one AI invocation a test stores.
/// </summary>
public sealed record InvocationSeed
{
    /// <summary>Gets the provider that answered.</summary>
    public string Provider { get; init; } = OrchestratorProviders.OpenAi;

    /// <summary>Gets the estimated cost.</summary>
    public decimal Cost { get; init; } = 1.5m;

    /// <summary>Gets the currency of the cost.</summary>
    public string Currency { get; init; } = BudgetCurrencies.Chf;

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = "Success";

    /// <summary>Gets the instant of the call; now when <see langword="null"/>.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets a value indicating whether the answer came from the cache.</summary>
    public bool CacheHit { get; init; }
}
