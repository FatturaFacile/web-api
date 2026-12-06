// <copyright file="SeededInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The receipt that a test seeded for the inspection endpoint: the receipt and its lines in the order they were added.
/// </summary>
/// <param name="Receipt">The receipt.</param>
/// <param name="Lines">The receipt lines.</param>
public sealed record SeededInspection(Guid Receipt, IReadOnlyList<Guid> Lines);
