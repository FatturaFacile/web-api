// <copyright file="PresetPreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The effect of a preset on one text.</summary>
/// <param name="ResourceKey">The key.</param>
/// <param name="LocaleCode">The locale.</param>
/// <param name="ModuleScope">The module.</param>
/// <param name="CurrentValue">The current text.</param>
/// <param name="PresetValue">The preset text.</param>
/// <param name="ManualValue">The manual company text.</param>
/// <param name="Status">"will_apply", "manual_override", "unchanged" or a rejection reason.</param>
public sealed record PresetPreviewRowDto(string ResourceKey, string LocaleCode, string ModuleScope, string? CurrentValue, string PresetValue, string? ManualValue, string Status);
