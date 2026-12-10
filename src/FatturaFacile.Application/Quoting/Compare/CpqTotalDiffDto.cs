// <copyright file="CpqTotalDiffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// A total of two revisions, with two decimals.
/// </summary>
/// <param name="From">The total of the first revision.</param>
/// <param name="To">The total of the second revision.</param>
/// <param name="Delta">The second minus the first.</param>
public sealed record CpqTotalDiffDto(string From, string To, string Delta);
