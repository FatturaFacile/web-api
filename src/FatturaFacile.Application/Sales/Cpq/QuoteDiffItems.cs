// <copyright file="QuoteDiffItems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The lines that differ between two quote revisions.
/// </summary>
/// <param name="Added">The lines only in the second revision.</param>
/// <param name="Removed">The lines only in the first revision.</param>
/// <param name="Modified">The lines in both revisions that changed.</param>
public sealed record QuoteDiffItems(IReadOnlyList<QuoteDiffLine> Added, IReadOnlyList<QuoteDiffLine> Removed, IReadOnlyList<QuoteDiffModifiedLine> Modified);
