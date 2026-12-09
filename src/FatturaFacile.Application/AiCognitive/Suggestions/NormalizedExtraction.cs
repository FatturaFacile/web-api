// <copyright file="NormalizedExtraction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// The answer of the model turned into the payload of a draft.
/// </summary>
/// <param name="Payload">The draft: only the fields of the kind.</param>
/// <param name="FieldConfidences">The confidence of every field, from 0 to 1.</param>
/// <param name="Confidence">The overall confidence, capped by the weakest critical field.</param>
/// <param name="Amount">The total of the lines, when the model stated prices.</param>
/// <param name="Reasoning">The reasoning of the model, bounded.</param>
public sealed record NormalizedExtraction(JsonObject Payload, JsonObject FieldConfidences, decimal Confidence, decimal? Amount, string? Reasoning);
