// <copyright file="SuggestionProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// What a pipeline hands to the review queue: the proposed action with its scores and the evidence behind it.
/// </summary>
/// <param name="Kind">The kind of the suggestion.</param>
/// <param name="SourceType">The type of the source.</param>
/// <param name="Payload">The proposed record.</param>
/// <param name="Confidence">The confidence from 0 to 1.</param>
/// <param name="SourceReference">The reference of the source.</param>
/// <param name="SourceText">The text the proposal was read from.</param>
/// <param name="FieldConfidences">The confidence of every field.</param>
/// <param name="Amount">The amount the proposal is about.</param>
/// <param name="Reasoning">The reasoning of the model.</param>
/// <param name="Citations">The evidence of the proposal.</param>
/// <param name="Priority">The priority in the queue.</param>
/// <param name="Provider">The provider that produced the proposal.</param>
/// <param name="Model">The model that produced the proposal.</param>
/// <param name="UserId">The user who asked for the proposal.</param>
public sealed record SuggestionProposal(
    string Kind,
    string SourceType,
    JsonObject Payload,
    decimal Confidence,
    string? SourceReference = null,
    string? SourceText = null,
    JsonObject? FieldConfidences = null,
    decimal? Amount = null,
    string? Reasoning = null,
    JsonArray? Citations = null,
    string Priority = "normal",
    string? Provider = null,
    string? Model = null,
    Guid? UserId = null);
