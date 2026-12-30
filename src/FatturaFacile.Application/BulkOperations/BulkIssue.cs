// <copyright file="BulkIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A problem of one row.</summary>
/// <param name="Column">The file column.</param>
/// <param name="Field">The field.</param>
/// <param name="Code">The issue code.</param>
/// <param name="Severity">"error" or "warning".</param>
/// <param name="Parameters">The parameters of the text.</param>
public sealed record BulkIssue(string? Column, string? Field, string Code, string Severity, IReadOnlyDictionary<string, string>? Parameters = null);
