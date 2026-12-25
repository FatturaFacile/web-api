// <copyright file="RecipientRegimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A tax regime of the lookups.</summary>
/// <param name="Value">The code.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CuCausal">The default CU causal.</param>
public sealed record RecipientRegimeDto(string Value, string Jurisdiction, string Currency, string? CuCausal);
