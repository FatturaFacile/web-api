// <copyright file="AiCognitiveErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The problems of the AI cognitive layer. The Laravel exceptions map to: not found (404), policy violation (409), rule
/// violation (422) and provider unavailable (503). The codes are translated under "problems.{code}".
/// </summary>
public static class AiCognitiveErrors
{
    /// <summary>The suggestion does not exist.</summary>
    public const string SuggestionNotFound = "ai_suggestion_not_found";

    /// <summary>The workflow of an automation rule does not exist.</summary>
    public const string WorkflowNotFound = "ai_workflow_not_found";

    /// <summary>The suggestion was already decided.</summary>
    public const string SuggestionClosed = "ai_suggestion_closed";

    /// <summary>No provider of the tenant may process the data.</summary>
    public const string NoProvider = "ai_no_provider";

    /// <summary>The model gateway is not available.</summary>
    public const string GatewayUnavailable = "ai_gateway_unavailable";

    /// <summary>The workflow is switched off for the company.</summary>
    public const string WorkflowDisabled = "ai_workflow_disabled";

    /// <summary>The source has no text.</summary>
    public const string NoText = "ai_no_text";

    /// <summary>The model did not return a readable proposal.</summary>
    public const string UnreadableProposal = "ai_unreadable_proposal";

    /// <summary>The kind of suggestion is not a draft entity.</summary>
    public const string NotDraftKind = "ai_not_draft_kind";

    /// <summary>The proposal lacks what the record needs.</summary>
    public const string ProposalIncomplete = "ai_proposal_incomplete";

    /// <summary>Support tickets cannot be created by this API.</summary>
    public const string TicketsUnavailable = "ai_support_tickets_unavailable";

    /// <summary>No executor handles the kind of suggestion.</summary>
    public const string NoExecutor = "ai_no_executor";

    /// <summary>The bank transaction or the invoice of a match no longer exists.</summary>
    public const string MatchGone = "ai_match_gone";

    /// <summary>The bank transaction was already matched.</summary>
    public const string MatchAlreadyDone = "ai_match_already_matched";

    /// <summary>The chart of accounts or the VAT codes of the company are empty.</summary>
    public const string CodingListsEmpty = "ai_coding_lists_empty";

    /// <summary>The model did not return a readable coding.</summary>
    public const string UnreadableCoding = "ai_unreadable_coding";

    /// <summary>The model did not return a usable draft.</summary>
    public const string UnreadableDraft = "ai_unreadable_draft";

    /// <summary>The purpose or the language of a draft is unknown.</summary>
    public const string DraftChoiceUnknown = "ai_unknown_draft";

    /// <summary>The question could not be turned into a permitted query.</summary>
    public const string QueryRefused = "ai_query_refused";

    /// <summary>Gets the problem of an unknown suggestion.</summary>
    /// <param name="id">The suggestion.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Suggestion(Guid id) =>
        new(SuggestionNotFound, $"AI suggestion [{id}] was not found.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = id });

    /// <summary>Gets the problem of an unknown workflow.</summary>
    /// <param name="name">The workflow.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Workflow(string name) =>
        new(WorkflowNotFound, $"Unknown workflow [{name}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["workflow"] = name });

    /// <summary>Gets the problem of a suggestion that was already decided.</summary>
    /// <param name="status">The status of the suggestion.</param>
    /// <returns>The exception.</returns>
    public static ConflictException Closed(string status) =>
        new(SuggestionClosed, $"The suggestion is already {status}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Gets the problem of a tenant without a provider.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException NoProviderEnabled() =>
        new(NoProvider, "No AI provider of the tenant may process this data. Enable a provider in the AI settings.");

    /// <summary>Gets the problem of a missing model gateway.</summary>
    /// <returns>The exception.</returns>
    public static ServiceUnavailableException Unavailable() =>
        new(GatewayUnavailable, "No AI model client is installed in this API: the model cannot be called.");

    /// <summary>Gets the refusal of a workflow that is switched off.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Disabled() =>
        new(WorkflowDisabled, "This automation workflow is switched off for the company.");

    /// <summary>Gets the refusal of an empty source.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EmptySource() => new(NoText, "There is no text to read.");

    /// <summary>Gets the refusal of an unreadable answer of the model.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Unreadable() =>
        new(UnreadableProposal, "The model did not return a readable proposal.");

    /// <summary>Gets the refusal of a kind that is not a draft entity.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NotDraft() =>
        new(NotDraftKind, "The extraction pipeline only drafts quotes, purchase orders, tickets and contacts.");

    /// <summary>Gets the refusal of an incomplete proposal.</summary>
    /// <param name="reasons">What is wrong.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Incomplete(string reasons) =>
        new(ProposalIncomplete, "The proposal is incomplete: " + reasons, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reasons"] = reasons });

    /// <summary>Gets the refusal to create a support ticket.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException TicketsNotSupported() =>
        new(TicketsUnavailable, "Support tickets cannot be created from a suggestion by this API yet.");

    /// <summary>Gets the problem of a kind that no executor handles.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException MissingExecutor(string kind) =>
        new(NoExecutor, $"No executor handles [{kind}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = kind });

    /// <summary>Gets the refusal of a match whose records no longer exist.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException GoneMatch() =>
        new(MatchGone, "The bank transaction or the invoice of the match no longer exists.");

    /// <summary>Gets the refusal of a bank transaction that was already matched.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException AlreadyMatched() =>
        new(MatchAlreadyDone, "The bank transaction was already matched.");

    /// <summary>Gets the refusal to propose a coding without accounts or VAT codes to choose from.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EmptyCodingLists() =>
        new(CodingListsEmpty, "The chart of accounts or the VAT codes of the company are empty, so there is nothing to choose from.");

    /// <summary>Gets the refusal of an unreadable coding.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException UnreadableCodingAnswer() =>
        new(UnreadableCoding, "The model did not return a readable coding.");

    /// <summary>Gets the refusal of an unusable draft.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException UnusableDraft() =>
        new(UnreadableDraft, "The model did not return a usable draft.");

    /// <summary>Gets the refusal of a draft with an unknown purpose or language.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException UnknownDraft() =>
        new(DraftChoiceUnknown, "Unknown draft purpose or language.");

    /// <summary>Gets the refusal of a question that is no permitted query.</summary>
    /// <param name="reason">Why the question was refused.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RefusedQuery(string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return new(QueryRefused, reason, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason });
    }
}
