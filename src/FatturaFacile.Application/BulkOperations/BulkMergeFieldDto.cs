// <copyright file="BulkMergeFieldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A value of the survivor a merge would change.</summary>
/// <param name="Column">The column.</param>
/// <param name="Before">The current value.</param>
/// <param name="After">The new value.</param>
public sealed record BulkMergeFieldDto(string Column, string? Before, string? After);
