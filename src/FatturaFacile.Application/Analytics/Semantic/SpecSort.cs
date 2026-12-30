// <copyright file="SpecSort.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>One ordering of a report.</summary>
/// <param name="Field">A chosen dimension or measure.</param>
/// <param name="Descending">Whether it is descending.</param>
public sealed record SpecSort(string Field, bool Descending);
