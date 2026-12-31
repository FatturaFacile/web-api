// <copyright file="OverrideSaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome of saving company texts.</summary>
/// <param name="Saved">The number of texts written.</param>
/// <param name="Reset">The number of texts that went back to the system text.</param>
/// <param name="Locales">The changed locales.</param>
/// <param name="Keys">The changed keys.</param>
/// <param name="Bundles">The new bundle versions.</param>
public sealed record OverrideSaveDto(int Saved, int Reset, IReadOnlyList<string> Locales, IReadOnlyList<string> Keys, IReadOnlyDictionary<string, OverrideBundleDto> Bundles);
