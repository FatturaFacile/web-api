// <copyright file="IUnifiedAiOrchestrator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// The gateway of the ERP modules to the models (Laravel "IUnifiedAiOrchestrator"): it applies the routing policy of the company, the
/// data residency mode, the monthly budget, the privacy guardrail and the failover, and writes the telemetry of every outcome.
/// </summary>
public interface IUnifiedAiOrchestrator
{
    /// <summary>Asks a chat, vision, code or classification model of the company.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="prompt">The prompt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<AiOrchestrationResult> GenerateTextAsync(string capability, AiPrompt prompt, CancellationToken cancellationToken);

    /// <summary>Computes the embeddings of some texts with the embedding model of the company.</summary>
    /// <param name="texts">The texts; blank ones are dropped.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vectors in <see cref="AiOrchestrationResult.Embeddings"/>.</returns>
    public Task<AiOrchestrationResult> GenerateEmbeddingsAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken);
}
