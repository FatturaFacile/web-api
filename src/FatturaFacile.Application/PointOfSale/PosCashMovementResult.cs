// <copyright file="PosCashMovementResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of recording a movement.</summary>
/// <param name="Movement">The stored movement.</param>
/// <param name="Created">False when the same client key had already been recorded.</param>
public sealed record PosCashMovementResult(PosCashMovementDto Movement, bool Created);
