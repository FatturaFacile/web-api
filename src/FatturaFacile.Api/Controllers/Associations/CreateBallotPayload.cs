// <copyright file="CreateBallotPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a ballot.</summary>
/// <param name="Question">The question.</param>
/// <param name="Options">The options.</param>
/// <param name="IsSecret">Secret ballot.</param>
/// <param name="MajorityRule">simple, absolute or qualified.</param>
/// <param name="QualifiedPercent">The qualified share.</param>
/// <param name="AgendaItemId">The point of the agenda.</param>
public sealed record CreateBallotPayload(
    [property: JsonPropertyName("question")] string? Question,
    [property: JsonPropertyName("options")] IReadOnlyList<string>? Options,
    [property: JsonPropertyName("is_secret")] bool? IsSecret,
    [property: JsonPropertyName("majority_rule")] string? MajorityRule,
    [property: JsonPropertyName("qualified_percent"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? QualifiedPercent,
    [property: JsonPropertyName("agenda_item_id")] Guid? AgendaItemId);
