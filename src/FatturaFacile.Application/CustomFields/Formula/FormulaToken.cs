// <copyright file="FormulaToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>One token of a formula.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Value">The text.</param>
public sealed record FormulaToken(FormulaTokenKind Kind, string Value);
