// <copyright file="BulkPreviewIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A translated issue.</summary>
/// <param name="Column">The file column.</param>
/// <param name="Field">The field.</param>
/// <param name="Code">The code.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Message">The text.</param>
public sealed record BulkPreviewIssueDto(string? Column, string? Field, string Code, string Severity, string Message);
