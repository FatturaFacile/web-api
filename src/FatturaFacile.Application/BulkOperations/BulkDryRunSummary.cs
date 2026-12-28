// <copyright file="BulkDryRunSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The result of a full dry-run.</summary>
/// <param name="TotalRows">The number of rows.</param>
/// <param name="Valid">The rows without issues.</param>
/// <param name="Warnings">The rows with warnings only.</param>
/// <param name="Errors">The rejected rows.</param>
/// <param name="Duplicates">The duplicates.</param>
public sealed record BulkDryRunSummary(int TotalRows, int Valid, int Warnings, int Errors, int Duplicates);
