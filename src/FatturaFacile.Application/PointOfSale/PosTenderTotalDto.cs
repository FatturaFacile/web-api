// <copyright file="PosTenderTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The takings of one tender.</summary>
/// <param name="TenderType">The tender.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Count">The payments.</param>
public sealed record PosTenderTotalDto(string TenderType, decimal Amount, int Count);
