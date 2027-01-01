// <copyright file="QualificationScoresInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Scores to record as sent.</summary>
/// <param name="Notes">The notes.</param>
/// <param name="Scores">The scores.</param>
public sealed record QualificationScoresInput(string? Notes, IReadOnlyList<QualificationScoreInput>? Scores);
