// <copyright file="DatedLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A seeded lot with its stock record.
/// </summary>
/// <param name="Lot">The lot.</param>
/// <param name="Quant">The stock record.</param>
public sealed record DatedLot(Guid Lot, Guid Quant);
