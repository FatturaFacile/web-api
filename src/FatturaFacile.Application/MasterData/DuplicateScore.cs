// <copyright file="DuplicateScore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>How alike two partners are.</summary>
/// <param name="Percentage">The similarity, 0 to 100.</param>
/// <param name="Reasons">Why.</param>
/// <param name="NameSimilarity">The name similarity, 0 to 1.</param>
public sealed record DuplicateScore(int Percentage, IReadOnlyList<string> Reasons, double NameSimilarity);
