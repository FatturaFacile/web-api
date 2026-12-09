// <copyright file="AiGatewayStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A model gateway that answers with a canned text and counts its calls.
/// </summary>
public sealed class AiGatewayStub : IAiProviderGateway
{
    private int _calls;

    /// <summary>Gets the number of completions requested.</summary>
    public int Calls => _calls;

    /// <summary>Gets or sets the answer of the model.</summary>
    public string Answer { get; set; } = "{}";

    /// <inheritdoc/>
    public Task<AiCompletionResult> CompleteAsync(AiCompletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        _ = Interlocked.Increment(ref _calls);
        return Task.FromResult(new AiCompletionResult(Answer, "ollama", "llama3.3", PromptTokens: 12, CompletionTokens: 6));
    }
}
