// <copyright file="CognitivePipelineService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Unstructured text to a draft ERP entity (Laravel "CognitivePipelineService"): a free-text e-mail, an RFQ, a supplier delivery
/// note or a support message goes to the model, comes back as JSON with field level confidences and enters the review queue (or is
/// executed at once when the tenant policy allows it). The source text is wrapped in data delimiters and defused before it reaches
/// the model.
/// </summary>
/// <param name="gateway">The model gateway.</param>
/// <param name="policy">The automation policy.</param>
/// <param name="normalizer">The normalizer of the answers.</param>
/// <param name="suggestions">The review queue.</param>
public sealed class CognitivePipelineService(
    IAiProviderGateway gateway,
    AutomationPolicy policy,
    ExtractionNormalizer normalizer,
    SuggestionService suggestions)
{
    /// <summary>The most characters of the source that reach the model.</summary>
    public const int MaxSourceChars = 12000;

    /// <summary>The confidence at or below which a proposal is of low priority.</summary>
    public const decimal LowConfidence = 0.5m;

    private const int MaxAnswerTokens = 1500;

    /// <summary>Reads a text into a draft.</summary>
    /// <param name="userId">The user who asked.</param>
    /// <param name="kind">The kind of draft, one of <see cref="SuggestionKinds.DraftEntities"/>.</param>
    /// <param name="sourceType">The type of the source.</param>
    /// <param name="text">The text.</param>
    /// <param name="sourceReference">The reference of the source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion; the open one when the same source was already analysed.</returns>
    /// <exception cref="BusinessRuleViolationException">The kind is not a draft, the workflow is off, the text is empty or the answer is unreadable.</exception>
    public async Task<CognitiveSuggestion> RunAsync(Guid? userId, string kind, string sourceType, string text, string? sourceReference, CancellationToken cancellationToken)
    {
        if (!SuggestionKinds.IsDraftEntity(kind))
        {
            throw AiCognitiveErrors.NotDraft();
        }

        var rule = await policy.RuleAsync(SuggestionKinds.WorkflowOf(kind), cancellationToken).ConfigureAwait(false);
        if (!rule.Enabled)
        {
            throw AiCognitiveErrors.Disabled();
        }

        var source = PromptLibrary.Defuse(AiText.Truncate(PromptSanitizer.Prompt(text), MaxSourceChars));
        if (source.Length == 0)
        {
            throw AiCognitiveErrors.EmptySource();
        }

        var request = new AiCompletionRequest(
            AiTaskTypes.Extraction,
            PromptLibrary.SystemPrompt("extraction." + kind),
            $"<source_text>\n{source}\n</source_text>",
            rule.Classification,
            userId,
            MaxTokens: MaxAnswerTokens,
            ExpectJson: true,
            PreferredProvider: rule.PreferredProvider);
        var result = await gateway.CompleteAsync(request, cancellationToken).ConfigureAwait(false);
        var raw = result.Json() ?? throw AiCognitiveErrors.Unreadable();
        var normalized = await normalizer.NormalizeAsync(kind, raw, cancellationToken).ConfigureAwait(false);
        var citation = new JsonObject { ["type"] = sourceType, ["reference"] = sourceReference };
        var proposal = new SuggestionProposal(
            kind,
            sourceType,
            normalized.Payload,
            normalized.Confidence,
            sourceReference,
            source,
            normalized.FieldConfidences,
            normalized.Amount,
            normalized.Reasoning,
#pragma warning disable IDE0028 // JsonArray is not a collection expression target.
            new JsonArray(citation),
#pragma warning restore IDE0028
            normalized.Confidence <= LowConfidence ? SuggestionPriorities.Low : SuggestionPriorities.Normal,
            result.Provider,
            result.Model,
            userId);
        return await suggestions.ProposeAsync(proposal, cancellationToken).ConfigureAwait(false);
    }
}
