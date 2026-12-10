// <copyright file="QuoteDiffTotal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A total in the two revisions and the difference between them.
/// </summary>
/// <param name="From">The figure in the first revision.</param>
/// <param name="To">The figure in the second revision.</param>
/// <param name="Delta">The difference, null when one of the figures is undefined.</param>
public sealed record QuoteDiffTotal(decimal? From, decimal? To, decimal? Delta);
