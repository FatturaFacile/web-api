// <copyright file="TaxRefinement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The flags and warnings a national strategy adds.</summary>
/// <param name="Flags">The flags.</param>
/// <param name="Warnings">The warning codes.</param>
public sealed record TaxRefinement(IReadOnlyList<string> Flags, IReadOnlyList<string> Warnings);
