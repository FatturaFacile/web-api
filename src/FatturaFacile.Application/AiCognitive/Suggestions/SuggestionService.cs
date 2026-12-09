// <copyright file="SuggestionService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Life cycle of the review queue (Laravel "SuggestionService"). A proposal is stored with its confidence and evidence; when the
/// tenant policy allows it (confidence and amount) it is executed at once (zero-click), otherwise it waits in the Cognitive Review
/// Workbench. Every step is written to the audit trail, including the fields a reviewer changed.
/// </summary>
/// <param name="suggestions">The suggestions.</param>
/// <param name="executors">The executors of the approved suggestions.</param>
/// <param name="policy">The automation policy.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SuggestionService(
    IRepository<CognitiveSuggestion> suggestions,
    IEnumerable<ISuggestionExecutor> executors,
    AutomationPolicy policy,
    AiAuditor auditor,
    IQueryExecutor queryExecutor,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>The days an undecided suggestion stays valid.</summary>
    public const int TimeToLiveDays = 30;

    private const string SubjectType = "ai_suggestion";

    /// <summary>Stores a proposal and, when the tenant policy allows it, executes it at once.</summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestion; the open one when the same source was already analysed.</returns>
    public Task<CognitiveSuggestion> ProposeAsync(SuggestionProposal proposal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        return ProposeCoreAsync(proposal, cancellationToken);
    }

    /// <summary>Approves an open suggestion as proposed or with the payload a reviewer corrected, and executes it.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="userId">The reviewer.</param>
    /// <param name="editedPayload">The payload as the reviewer corrected it; <see langword="null"/> approves as proposed.</param>
    /// <param name="feedback">The comment of the reviewer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved suggestion.</returns>
    /// <exception cref="EntityNotFoundException">The suggestion does not exist.</exception>
    /// <exception cref="ConflictException">The suggestion was already decided.</exception>
    public async Task<CognitiveSuggestion> ApproveAsync(Guid id, Guid? userId, JsonObject? editedPayload, string? feedback, CancellationToken cancellationToken)
    {
        var suggestion = await RequireOpenAsync(id, cancellationToken).ConfigureAwait(false);
        var proposed = AiJson.ToObject(suggestion.ProposedPayloadJson);
        var final = editedPayload ?? proposed;
        var edited = editedPayload is not null && !JsonNode.DeepEquals(editedPayload, proposed);
        return await DecideAsync(suggestion, userId, edited ? SuggestionStatuses.EditedApproved : SuggestionStatuses.Approved, final, feedback, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects an open suggestion; the reason is kept for the feedback loop.</summary>
    /// <param name="id">The suggestion.</param>
    /// <param name="userId">The reviewer.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected suggestion.</returns>
    /// <exception cref="EntityNotFoundException">The suggestion does not exist.</exception>
    /// <exception cref="ConflictException">The suggestion was already decided.</exception>
    public async Task<CognitiveSuggestion> RejectAsync(Guid id, Guid? userId, string reason, CancellationToken cancellationToken)
    {
        var suggestion = await RequireOpenAsync(id, cancellationToken).ConfigureAwait(false);
        suggestion.Reject(userId, clock.UtcNow, reason);
        suggestions.Update(suggestion);
        var payload = new JsonObject
        {
            ["kind"] = suggestion.Kind,
            ["reason_length"] = new StringInfo(reason).LengthInTextElements,
        };
        _ = await auditor.RecordAsync(
            AiAuditEvents.SuggestionRejected,
            Details(userId, suggestion, suggestion.ProviderUsed, suggestion.ModelUsed, suggestion.Confidence, payload),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return suggestion;
    }

    private static AiAuditDetails Details(Guid? userId, CognitiveSuggestion suggestion, string? provider, string? model, decimal confidence, JsonObject payload) =>
        new(userId, SubjectType, suggestion.Id.ToString("D"), provider, model, confidence, AiJson.Write(payload));

    private static string Fingerprint(string kind, string? sourceReference, string? sourceText, string payloadJson) =>
        Sha256(kind + "|" + (sourceReference ?? Sha256((sourceText ?? string.Empty) + payloadJson)));

    private static string Sha256(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    /// <summary>
    /// The top level keys whose value differs: enough for the audit trail to show what a person corrected without copying values.
    /// </summary>
    /// <param name="proposed">What the model proposed.</param>
    /// <param name="final">What the person approved.</param>
    /// <returns>The names of the changed keys.</returns>
    private static JsonArray ChangedFields(JsonObject proposed, JsonObject final)
    {
        var keys = proposed.Select(p => p.Key).Union(final.Select(p => p.Key), StringComparer.Ordinal);
        return AiJson.Strings(keys.Where(key => !JsonNode.DeepEquals(proposed[key], final[key])));
    }

    private async Task<CognitiveSuggestion> ProposeCoreAsync(SuggestionProposal proposal, CancellationToken cancellationToken)
    {
        var payloadJson = AiJson.Write(proposal.Payload);
        var fingerprint = Fingerprint(proposal.Kind, proposal.SourceReference, proposal.SourceText, payloadJson);
        string[] open = [.. SuggestionStatuses.Open];

        // The same source (e-mail, bank transaction, subject of an alert) yields one open suggestion, however often it is analysed.
        var existing = await queryExecutor
            .ToListAsync(suggestions.Query().Where(s => s.Fingerprint == fingerprint && open.Contains(s.Status)).Take(1), cancellationToken)
            .ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return existing[0];
        }

        var confidence = Math.Round(proposal.Confidence, 2, MidpointRounding.AwayFromZero);
#pragma warning disable IDE0028 // JsonObject and JsonArray are not collection expression targets.
        var fieldConfidences = proposal.FieldConfidences ?? new JsonObject();
        var citations = proposal.Citations ?? new JsonArray();
#pragma warning restore IDE0028
        var suggestion = new CognitiveSuggestion(proposal.Kind, proposal.SourceType, payloadJson, confidence)
        {
            SourceReference = proposal.SourceReference,
            SourceText = proposal.SourceText,
            FieldConfidencesJson = AiJson.Write(fieldConfidences),
            Amount = proposal.Amount,
            Reasoning = proposal.Reasoning,
            CitationsJson = AiJson.Write(citations),
            Priority = proposal.Priority,
            Fingerprint = fingerprint,
            ProviderUsed = proposal.Provider,
            ModelUsed = proposal.Model,
            ExpiresAt = clock.UtcNow.AddDays(TimeToLiveDays),
        };
        await suggestions.AddAsync(suggestion, cancellationToken).ConfigureAwait(false);
        var created = new JsonObject
        {
            ["kind"] = proposal.Kind,
            ["field_confidences"] = fieldConfidences.DeepClone(),
            ["citations"] = citations.DeepClone(),
            ["amount"] = proposal.Amount,
        };
        _ = await auditor.RecordAsync(
            AiAuditEvents.SuggestionCreated,
            Details(proposal.UserId, suggestion, proposal.Provider, proposal.Model, proposal.Confidence, created),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        if (!await policy.AllowsAutoApprovalAsync(proposal.Kind, proposal.Confidence, proposal.Amount, cancellationToken).ConfigureAwait(false))
        {
            return suggestion;
        }

        try
        {
            return await DecideAsync(suggestion, decidedBy: null, SuggestionStatuses.AutoApproved, proposal.Payload, feedback: null, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            // An incomplete proposal is not an error of the pipeline: a person completes it in the workbench.
            suggestion.AppendReasoning("Auto approval not possible: " + exception.Message);
            suggestions.Update(suggestion);
            _ = await auditor.RecordAsync(
                AiAuditEvents.AutoApprovalFailed,
                Details(userId: null, suggestion, proposal.Provider, proposal.Model, proposal.Confidence, new JsonObject { ["reason"] = exception.Message }),
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return suggestion;
        }
    }

    private async Task<CognitiveSuggestion> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var suggestion = await suggestions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AiCognitiveErrors.Suggestion(id);
        return suggestion.IsOpen ? suggestion : throw AiCognitiveErrors.Closed(suggestion.Status);
    }

    private async Task<CognitiveSuggestion> DecideAsync(
        CognitiveSuggestion suggestion,
        Guid? decidedBy,
        string status,
        JsonObject final,
        string? feedback,
        CancellationToken cancellationToken)
    {
        var outcome = unitOfWork.HasActiveTransaction
            ? await ExecuteAsync(suggestion, decidedBy, status, final, feedback, cancellationToken).ConfigureAwait(false)
            : await ExecuteInTransactionAsync(suggestion, decidedBy, status, final, feedback, cancellationToken).ConfigureAwait(false);
        var proposed = AiJson.ToObject(suggestion.ProposedPayloadJson);
        var payload = new JsonObject
        {
            ["kind"] = suggestion.Kind,
            ["edited_fields"] = ChangedFields(proposed, final),
            ["resulting_entity_type"] = outcome.EntityType,
            ["resulting_entity_id"] = outcome.EntityId?.ToString("D"),
        };
        _ = await auditor.RecordAsync(
            AiAuditEvents.SuggestionDecided(status),
            Details(decidedBy, suggestion, suggestion.ProviderUsed, suggestion.ModelUsed, suggestion.Confidence, payload),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return suggestion;
    }

    private async Task<SuggestionOutcome> ExecuteInTransactionAsync(
        CognitiveSuggestion suggestion,
        Guid? decidedBy,
        string status,
        JsonObject final,
        string? feedback,
        CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var outcome = await ExecuteAsync(suggestion, decidedBy, status, final, feedback, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return outcome;
        }
    }

    private async Task<SuggestionOutcome> ExecuteAsync(
        CognitiveSuggestion suggestion,
        Guid? decidedBy,
        string status,
        JsonObject final,
        string? feedback,
        CancellationToken cancellationToken)
    {
        var executor = executors.FirstOrDefault(e => e.Supports(suggestion.Kind)) ?? throw AiCognitiveErrors.MissingExecutor(suggestion.Kind);
        var outcome = await executor.ExecuteAsync(suggestion.Kind, final, cancellationToken).ConfigureAwait(false);
        suggestion.Approve(status, decidedBy, clock.UtcNow, feedback, AiJson.Write(final), outcome.EntityType, outcome.EntityId);
        suggestions.Update(suggestion);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return outcome;
    }
}
