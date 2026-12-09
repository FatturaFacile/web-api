// <copyright file="GovernedQueryResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The outcome of a governed structured query.
/// </summary>
/// <param name="Data">The rows or figures.</param>
/// <param name="Visualization">The suggested chart, when there is one.</param>
/// <param name="Citations">The records the figures come from.</param>
public sealed record GovernedQueryResult(JsonElement Data, JsonElement? Visualization, IReadOnlyList<JsonElement> Citations);
