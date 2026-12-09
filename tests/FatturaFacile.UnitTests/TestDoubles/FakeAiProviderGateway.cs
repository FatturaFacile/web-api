// <copyright file="FakeAiProviderGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A model gateway that records the calls and answers with a canned text, or fails.
/// </summary>
public sealed class FakeAiProviderGateway : IAiProviderGateway
{
    public IList<AiCompletionRequest> Requests { get; } = [];

    public string Answer { get; set; } = "{}";

    public Exception? Failure { get; set; }

    public Task<AiCompletionResult> CompleteAsync(AiCompletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        Requests.Add(request);
        return Failure is null
            ? Task.FromResult(new AiCompletionResult(Answer, "ollama", "llama3.3", PromptTokens: 10, CompletionTokens: 5))
            : Task.FromException<AiCompletionResult>(Failure);
    }
}
