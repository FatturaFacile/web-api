// <copyright file="DispatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Domain.AiOrchestrator;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// Handles <see cref="DispatchCommand"/> (Laravel "DispatchUnifiedLlmPromptHandler"): checks that the capability has its input and
/// hands the call to the orchestrator.
/// </summary>
/// <param name="orchestrator">The orchestrator.</param>
public sealed class DispatchCommandHandler(IUnifiedAiOrchestrator orchestrator) : IRequestHandler<DispatchCommand, DispatchResultDto>
{
    /// <inheritdoc/>
    public Task<DispatchResultDto> Handle(DispatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DispatchResultDto Present(AiOrchestrationResult result) => new(
        result.Content,
        result.Provider,
        result.Model,
        result.InputTokens,
        result.OutputTokens,
        result.Cost,
        result.Currency,
        result.LatencyMs,
        result.PiiRedactedCount,
        result.CacheHit,
        result.Status,
        result.FallbackUsed);

    private static AiPrompt PromptOf(DispatchCommand command) => new(
        command.Prompt ?? string.Empty,
        string.IsNullOrWhiteSpace(command.System) ? null : command.System,
        [.. (command.History ?? []).Select(t => new AiTurn(t.Role!, t.Content!))],
        [.. (command.Images ?? []).Select(i => new AiImage(i.MimeType!, i.Base64!))],
        command.Temperature is { } temperature ? (double)temperature : AiPrompt.DefaultTemperature,
        command.MaxOutputTokens,
        [.. (command.Entities ?? []).Select(e => new AiEntity(e.Type!, e.Value!))]);

    private static void EnsureChatInput(DispatchCommand command, string capability)
    {
        if (string.IsNullOrWhiteSpace(command.Prompt))
        {
            throw AiOrchestratorErrors.Prompt();
        }

        if (TaskCapabilities.NeedsVision(capability) && (command.Images?.Count ?? 0) == 0)
        {
            throw AiOrchestratorErrors.VisionInput();
        }
    }

    private async Task<DispatchResultDto> HandleCoreAsync(DispatchCommand command, CancellationToken cancellationToken)
    {
        var capability = command.TaskCapability!;
        if (TaskCapabilities.IsEmbedding(capability))
        {
            var texts = (command.Texts ?? []).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
            return texts.Count == 0
                ? throw AiOrchestratorErrors.EmbeddingInput()
                : Present(await orchestrator.GenerateEmbeddingsAsync(texts, cancellationToken).ConfigureAwait(false));
        }

        EnsureChatInput(command, capability);
        return Present(await orchestrator.GenerateTextAsync(capability, PromptOf(command), cancellationToken).ConfigureAwait(false));
    }
}
