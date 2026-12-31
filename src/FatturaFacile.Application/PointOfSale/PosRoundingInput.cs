// <copyright file="PosRoundingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The rounding rule sent with the terminal settings.</summary>
/// <param name="Mode">"none" or "chf_005".</param>
public sealed record PosRoundingInput(string? Mode);
