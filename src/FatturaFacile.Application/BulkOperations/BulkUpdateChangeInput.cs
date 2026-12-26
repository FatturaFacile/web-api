// <copyright file="BulkUpdateChangeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>One requested change of a bulk update.</summary>
/// <param name="Field">The field.</param>
/// <param name="Mode">The change mode.</param>
/// <param name="Value">The value or amount.</param>
public sealed record BulkUpdateChangeInput(string? Field, string? Mode, JsonElement? Value);
