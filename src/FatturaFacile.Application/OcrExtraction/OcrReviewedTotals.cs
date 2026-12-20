// <copyright file="OcrReviewedTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The totals of a reviewed document.</summary>
/// <param name="Net">The net amount.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">The gross amount.</param>
public sealed record OcrReviewedTotals(decimal? Net, decimal? Vat, decimal? Gross);
