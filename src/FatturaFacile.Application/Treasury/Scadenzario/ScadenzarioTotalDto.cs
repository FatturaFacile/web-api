// <copyright file="ScadenzarioTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>The totals of a currency.</summary>
/// <param name="In">The money coming in.</param>
/// <param name="Out">The money going out.</param>
/// <param name="Net">The difference.</param>
public sealed record ScadenzarioTotalDto(decimal In, decimal Out, decimal Net);
