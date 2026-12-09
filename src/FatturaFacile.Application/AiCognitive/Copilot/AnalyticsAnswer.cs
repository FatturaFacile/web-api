// <copyright file="AnalyticsAnswer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The answer to an analytics question: the structured query that was run and what it returned.
/// </summary>
/// <param name="Query">The structured query, cleaned to the keys of the query language.</param>
/// <param name="Explanation">What the model says the query does.</param>
/// <param name="Result">The data of the governed executor.</param>
public sealed record AnalyticsAnswer(JsonObject Query, string? Explanation, GovernedQueryResult Result);
