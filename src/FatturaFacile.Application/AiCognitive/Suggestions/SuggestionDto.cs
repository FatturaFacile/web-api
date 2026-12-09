// <copyright file="SuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// A suggestion of the review queue (Laravel "AiSuggestionResource").
/// </summary>
/// <param name="Id">The suggestion.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Workflow">The workflow that governs it.</param>
/// <param name="SourceType">The type of the source.</param>
/// <param name="SourceReference">The reference of the source.</param>
/// <param name="SourceText">The text the proposal was read from.</param>
/// <param name="ProposedPayload">The proposed record.</param>
/// <param name="FieldConfidences">The confidence of every field.</param>
/// <param name="Confidence">The confidence from 0 to 1.</param>
/// <param name="Amount">The amount the proposal is about.</param>
/// <param name="Reasoning">The reasoning of the model.</param>
/// <param name="Citations">The evidence of the proposal.</param>
/// <param name="Status">The status.</param>
/// <param name="Priority">The priority in the queue.</param>
/// <param name="ProviderUsed">The provider that produced the proposal.</param>
/// <param name="ModelUsed">The model that produced the proposal.</param>
/// <param name="DecidedBy">The person who decided.</param>
/// <param name="DecidedAt">When the decision was taken.</param>
/// <param name="DecisionFeedback">The reason or the comment of the decision.</param>
/// <param name="FinalPayload">The payload that was executed.</param>
/// <param name="ResultingEntityType">The type of the record the approval created.</param>
/// <param name="ResultingEntityId">The record the approval created.</param>
/// <param name="ExpiresAt">When an undecided suggestion expires.</param>
/// <param name="CreatedAt">When the suggestion was created.</param>
public sealed record SuggestionDto(
    Guid Id,
    string Kind,
    string Workflow,
    string SourceType,
    string? SourceReference,
    string? SourceText,
    JsonElement ProposedPayload,
    JsonElement FieldConfidences,
    decimal Confidence,
    decimal? Amount,
    string? Reasoning,
    JsonElement Citations,
    string Status,
    string Priority,
    string? ProviderUsed,
    string? ModelUsed,
    Guid? DecidedBy,
    DateTime? DecidedAt,
    string? DecisionFeedback,
    JsonElement? FinalPayload,
    string? ResultingEntityType,
    Guid? ResultingEntityId,
    DateTime? ExpiresAt,
    DateTime? CreatedAt);
