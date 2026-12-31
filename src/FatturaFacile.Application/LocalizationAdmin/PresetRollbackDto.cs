// <copyright file="PresetRollbackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome of rolling a preset back.</summary>
/// <param name="Preset">The preset.</param>
/// <param name="Reverted">The number of texts removed by locale.</param>
/// <param name="Restored">The number of manual texts restored by locale.</param>
/// <param name="Bundles">The new bundle versions.</param>
public sealed record PresetRollbackDto(string Preset, IReadOnlyDictionary<string, int> Reverted, IReadOnlyDictionary<string, int> Restored, IReadOnlyDictionary<string, OverrideBundleDto> Bundles);
