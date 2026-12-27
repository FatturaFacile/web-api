// <copyright file="PresetApplyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome of applying a preset.</summary>
/// <param name="Preset">The preset.</param>
/// <param name="Applied">The number of texts applied by locale.</param>
/// <param name="Skipped">The skipped keys and reasons by locale.</param>
/// <param name="Overwritten">The number of manual texts replaced by locale.</param>
/// <param name="Bundles">The new bundle versions.</param>
public sealed record PresetApplyDto(
    string Preset,
    IReadOnlyDictionary<string, int> Applied,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Skipped,
    IReadOnlyDictionary<string, int> Overwritten,
    IReadOnlyDictionary<string, OverrideBundleDto> Bundles);
