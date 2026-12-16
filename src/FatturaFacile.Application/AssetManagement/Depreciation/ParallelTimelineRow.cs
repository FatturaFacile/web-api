// <copyright file="ParallelTimelineRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The depreciation of one book in one period of the parallel comparison.</summary>
/// <param name="Opening">The book value at the start of the period.</param>
/// <param name="Depreciation">The charge.</param>
/// <param name="Closing">The book value at the end of the period.</param>
/// <param name="Accumulated">The accumulated depreciation at the end of the period.</param>
/// <param name="IsPosted">Whether the charge is already calculated.</param>
internal sealed record ParallelTimelineRow(decimal Opening, decimal Depreciation, decimal Closing, decimal Accumulated, bool IsPosted);
