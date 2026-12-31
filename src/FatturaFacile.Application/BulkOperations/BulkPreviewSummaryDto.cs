// <copyright file="BulkPreviewSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The counters of a preview.</summary>
/// <param name="Checked">The checked rows.</param>
/// <param name="Valid">The valid rows.</param>
/// <param name="Warnings">The rows with warnings.</param>
/// <param name="Errors">The rejected rows.</param>
/// <param name="Duplicates">The duplicates.</param>
public sealed record BulkPreviewSummaryDto(int Checked, int Valid, int Warnings, int Errors, int Duplicates);
