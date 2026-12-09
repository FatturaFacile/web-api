// <copyright file="CognitiveSuggestion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// An item of the human-in-the-loop queue (table "ai_suggestions"): a proposed ERP action with field level confidences, the
/// reasoning and the source it came from. It is called "cognitive" because the legacy desktop cache has its own AI suggestion.
/// </summary>
public sealed class CognitiveSuggestion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest source type.</summary>
    public const int SourceTypeMaxLength = 24;

    /// <summary>Longest source reference.</summary>
    public const int SourceReferenceMaxLength = 120;

    /// <summary>Length of the fingerprint (a SHA-256 in hexadecimal).</summary>
    public const int FingerprintLength = 64;

    /// <summary>Longest resulting entity type.</summary>
    public const int EntityTypeMaxLength = 64;

    /// <summary>
    /// Initializes a new instance of the <see cref="CognitiveSuggestion"/> class.
    /// </summary>
    /// <param name="kind">The kind, one of <see cref="SuggestionKinds"/>.</param>
    /// <param name="sourceType">The type of the source.</param>
    /// <param name="proposedPayloadJson">The proposal, a JSON object.</param>
    /// <param name="confidence">The confidence from 0 to 1.</param>
    public CognitiveSuggestion(string kind, string sourceType, string proposedPayloadJson, decimal confidence)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceType);
        ArgumentException.ThrowIfNullOrWhiteSpace(proposedPayloadJson);
        Kind = kind;
        Workflow = SuggestionKinds.WorkflowOf(kind);
        SourceType = sourceType;
        ProposedPayloadJson = proposedPayloadJson;
        Confidence = confidence;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; }

    /// <summary>Gets the workflow that governs the suggestion.</summary>
    public string Workflow { get; }

    /// <summary>Gets the type of the source (an e-mail, a document, a bank transaction).</summary>
    public string SourceType { get; }

    /// <summary>Gets or sets the reference of the source.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets the text the proposal was read from.</summary>
    public string? SourceText { get; set; }

    /// <summary>Gets the proposal, a JSON object.</summary>
    public string ProposedPayloadJson { get; }

    /// <summary>Gets or sets the confidence of every field, a JSON object.</summary>
    public string? FieldConfidencesJson { get; set; }

    /// <summary>Gets the confidence from 0 to 1.</summary>
    public decimal Confidence { get; }

    /// <summary>Gets or sets the amount the proposal is about.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets the reasoning of the model.</summary>
    public string? Reasoning { get; set; }

    /// <summary>Gets or sets the evidence of the proposal, a JSON array.</summary>
    public string? CitationsJson { get; set; }

    /// <summary>Gets the status, one of <see cref="SuggestionStatuses"/>.</summary>
    public string Status { get; private set; } = SuggestionStatuses.Pending;

    /// <summary>Gets or sets the priority, one of <see cref="SuggestionPriorities"/>.</summary>
    public string Priority { get; set; } = SuggestionPriorities.Normal;

    /// <summary>Gets or sets the fingerprint of the source, so one source yields one open suggestion.</summary>
    public string? Fingerprint { get; set; }

    /// <summary>Gets or sets the provider that produced the proposal.</summary>
    public string? ProviderUsed { get; set; }

    /// <summary>Gets or sets the model that produced the proposal.</summary>
    public string? ModelUsed { get; set; }

    /// <summary>Gets the person who decided, or <see langword="null"/> for an automatic approval.</summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>Gets when the decision was taken.</summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>Gets the reason or the comment of the decision.</summary>
    public string? DecisionFeedback { get; private set; }

    /// <summary>Gets the payload that was executed, a JSON object.</summary>
    public string? FinalPayloadJson { get; private set; }

    /// <summary>Gets the type of the record the approval created.</summary>
    public string? ResultingEntityType { get; private set; }

    /// <summary>Gets the record the approval created.</summary>
    public Guid? ResultingEntityId { get; private set; }

    /// <summary>Gets or sets when an undecided suggestion expires.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets a value indicating whether the suggestion still needs a decision.</summary>
    public bool IsOpen => SuggestionStatuses.IsOpen(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the approval of the suggestion with the payload that was executed.</summary>
    /// <param name="status">The new status: auto approved, approved or edited approved.</param>
    /// <param name="decidedBy">The person, or <see langword="null"/> for an automatic approval.</param>
    /// <param name="decidedAt">When.</param>
    /// <param name="feedback">The comment of the reviewer.</param>
    /// <param name="finalPayloadJson">The payload that was executed, a JSON object.</param>
    /// <param name="entityType">The type of the record that was created, if any.</param>
    /// <param name="entityId">The record that was created, if any.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is not an approval.</exception>
    public void Approve(string status, Guid? decidedBy, DateTime decidedAt, string? feedback, string finalPayloadJson, string? entityType, Guid? entityId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(finalPayloadJson);
        if (!string.Equals(status, SuggestionStatuses.AutoApproved, StringComparison.Ordinal)
            && !string.Equals(status, SuggestionStatuses.Approved, StringComparison.Ordinal)
            && !string.Equals(status, SuggestionStatuses.EditedApproved, StringComparison.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "An approval is auto approved, approved or edited approved.");
        }

        Status = status;
        DecidedBy = decidedBy;
        DecidedAt = decidedAt;
        DecisionFeedback = feedback;
        FinalPayloadJson = finalPayloadJson;
        ResultingEntityType = entityType;
        ResultingEntityId = entityId;
    }

    /// <summary>Records the rejection of the suggestion.</summary>
    /// <param name="decidedBy">The person.</param>
    /// <param name="decidedAt">When.</param>
    /// <param name="reason">The reason, kept for the feedback loop.</param>
    public void Reject(Guid? decidedBy, DateTime decidedAt, string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        Status = SuggestionStatuses.Rejected;
        DecidedBy = decidedBy;
        DecidedAt = decidedAt;
        DecisionFeedback = reason;
    }

    /// <summary>Adds a note to the reasoning.</summary>
    /// <param name="note">The note.</param>
    public void AppendReasoning(string note)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(note);
        Reasoning = string.IsNullOrWhiteSpace(Reasoning) ? note : Reasoning.Trim() + " " + note;
    }
}
