// <copyright file="BulkAppliedChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A change a bulk update applied.</summary>
/// <param name="Field">The field.</param>
/// <param name="Mode">The change mode.</param>
/// <param name="Value">The requested value.</param>
public sealed record BulkAppliedChange(string Field, string Mode, string? Value);
