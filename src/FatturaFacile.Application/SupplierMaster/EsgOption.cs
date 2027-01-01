// <copyright file="EsgOption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A choice of a questionnaire question with its score.</summary>
/// <param name="Value">The option value.</param>
/// <param name="Score">The score from 0 to 100.</param>
public sealed record EsgOption(string Value, decimal Score);
