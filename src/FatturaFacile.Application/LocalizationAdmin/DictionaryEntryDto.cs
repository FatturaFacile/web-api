// <copyright file="DictionaryEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A key of the dictionary explorer.</summary>
/// <param name="ResourceKey">The key.</param>
/// <param name="ModuleScope">The module.</param>
/// <param name="IsFiscalProtected">Whether the text is protected.</param>
/// <param name="ProtectionMode">"BLOCK", "WARN" or <see langword="null"/>.</param>
/// <param name="ProtectionReasonKey">The reason.</param>
/// <param name="Placeholders">The placeholders of the English text.</param>
/// <param name="IsOverridden">Whether the company changed any locale.</param>
/// <param name="Locales">The texts by locale.</param>
public sealed record DictionaryEntryDto(
    string ResourceKey,
    string ModuleScope,
    bool IsFiscalProtected,
    string? ProtectionMode,
    string? ProtectionReasonKey,
    IReadOnlyList<string> Placeholders,
    bool IsOverridden,
    IReadOnlyDictionary<string, DictionaryEntryLocaleDto> Locales);
