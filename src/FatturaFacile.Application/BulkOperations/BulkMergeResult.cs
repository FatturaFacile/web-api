// <copyright file="BulkMergeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The outcome of a merge request: the operation, or the preview of a dry run.</summary>
/// <param name="Operation">The operation.</param>
/// <param name="Preview">The preview.</param>
public sealed record BulkMergeResult(BulkOperationDto? Operation, BulkMergePreviewDto? Preview);
