// <copyright file="CausalMappingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The code a consultant uses for a causal code.</summary>
/// <param name="CausalCode">The causal code.</param>
/// <param name="ExternalCode">The code of the consultant.</param>
public sealed record CausalMappingInput(string? CausalCode, string? ExternalCode);
