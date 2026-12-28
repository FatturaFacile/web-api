// <copyright file="OverrideItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A company text to save.</summary>
/// <param name="ResourceKey">The key.</param>
/// <param name="LocaleCode">The locale.</param>
/// <param name="Value">The text.</param>
public sealed record OverrideItem(string? ResourceKey, string? LocaleCode, string? Value);
