// <copyright file="SeededReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A goods receipt with one line, seeded for the landed cost tests.
/// </summary>
/// <param name="Receipt">The receipt.</param>
/// <param name="Line">The line of the receipt.</param>
public sealed record SeededReceipt(Guid Receipt, Guid Line);
