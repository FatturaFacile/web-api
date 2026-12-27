// <copyright file="DictionaryEntryLocaleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A key of the explorer in one locale.</summary>
/// <param name="System">The system text.</param>
/// <param name="Custom">The company text, when different.</param>
/// <param name="Effective">The text shown.</param>
/// <param name="IsOverridden">Whether the company changed it.</param>
/// <param name="Origin">"override", "preset" or "system".</param>
public sealed record DictionaryEntryLocaleDto(string? System, string? Custom, string? Effective, bool IsOverridden, string Origin);
