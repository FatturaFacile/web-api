// <copyright file="WorkforceFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The average workforce of a period.</summary>
/// <param name="Rows">The rows by employment type.</param>
/// <param name="Headcount">The average headcount.</param>
/// <param name="Fte">The average full time equivalents.</param>
public sealed record WorkforceFigures(JsonArray Rows, decimal Headcount, decimal Fte);
