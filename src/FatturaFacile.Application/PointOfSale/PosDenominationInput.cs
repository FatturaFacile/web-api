// <copyright file="PosDenominationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A counted note or coin.</summary>
/// <param name="Value">Its value.</param>
/// <param name="Count">How many.</param>
public sealed record PosDenominationInput(decimal Value, int Count);
