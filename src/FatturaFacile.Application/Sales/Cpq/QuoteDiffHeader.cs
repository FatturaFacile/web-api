// <copyright file="QuoteDiffHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// One side of the comparison of two quote revisions.
/// </summary>
/// <param name="Id">The identifier of the revision.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="RevisionNumber">The revision number.</param>
/// <param name="Status">The status.</param>
/// <param name="RevisionNotes">What changed in the revision.</param>
public sealed record QuoteDiffHeader(Guid Id, string QuoteNumber, int RevisionNumber, string Status, string? RevisionNotes);
