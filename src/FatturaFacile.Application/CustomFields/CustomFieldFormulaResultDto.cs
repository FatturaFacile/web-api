// <copyright file="CustomFieldFormulaResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The outcome of a formula preview.</summary>
/// <param name="Result">The value.</param>
/// <param name="Variables">The variables the formula reads.</param>
public sealed record CustomFieldFormulaResultDto(object? Result, IReadOnlyList<string> Variables);
