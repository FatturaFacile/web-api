// <copyright file="ExpensePerDiemWarning.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A warning about a per-diem allowance.</summary>
/// <param name="Code">The code.</param>
/// <param name="Params">The values the message needs.</param>
public sealed record ExpensePerDiemWarning(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("params")] IReadOnlyDictionary<string, string> Params);
