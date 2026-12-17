// <copyright file="QualityEightDFiveWhy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>One step of a five whys chain.</summary>
/// <param name="Why">The question.</param>
/// <param name="Answer">The answer.</param>
public sealed record QualityEightDFiveWhy(string Why, string Answer);
