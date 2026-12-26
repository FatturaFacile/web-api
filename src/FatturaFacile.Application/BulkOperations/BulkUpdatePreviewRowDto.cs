// <copyright file="BulkUpdatePreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>One record of a bulk update preview.</summary>
/// <param name="Id">The record.</param>
/// <param name="Label">The name of the record.</param>
/// <param name="Before">The current values by field.</param>
/// <param name="After">The new values by field; null when the change would be rejected.</param>
/// <param name="Errors">Why the record would be rejected.</param>
public sealed record BulkUpdatePreviewRowDto(
    Guid Id,
    string Label,
    IReadOnlyDictionary<string, string?> Before,
    IReadOnlyDictionary<string, string?> After,
    IReadOnlyList<string> Errors);
