// <copyright file="MarginSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The outcome of a margin recalculation.</summary>
/// <param name="Recalculated">The recalculated.</param>
/// <param name="Skipped">The skipped.</param>
/// <param name="QuotesUpdated">The quotes updated.</param>
/// <param name="Products">The products.</param>
public sealed record MarginSummaryDto(int Recalculated, IReadOnlyList<SkippedMarginDto> Skipped, int QuotesUpdated, IReadOnlyList<RecalculatedProductDto> Products);
