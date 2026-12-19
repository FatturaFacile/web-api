// <copyright file="ExpenseViolation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A policy or fiscal violation found on an expense line.</summary>
/// <param name="Code">The code of the violation.</param>
/// <param name="Severity">The severity (warning or blocking).</param>
/// <param name="Params">The values the message of the violation needs.</param>
public sealed record ExpenseViolation(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("severity")] string Severity,
    [property: JsonPropertyName("params")] IReadOnlyDictionary<string, string> Params);
