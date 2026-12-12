// <copyright file="ListTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>A kind of bank list.</summary>
/// <param name="Value">The code.</param>
/// <param name="EffectStatus">The status of the effects presented.</param>
/// <param name="UsesCastelletto">Whether it uses the bank ceiling.</param>
/// <param name="Accepts">The instruments it takes.</param>
public sealed record ListTypeDto(string Value, string EffectStatus, bool UsesCastelletto, IReadOnlyList<string> Accepts);
