// <copyright file="OverrideResetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The outcome of resetting company texts.</summary>
/// <param name="Deleted">The number of texts removed.</param>
/// <param name="Locales">The changed locales.</param>
/// <param name="Keys">The changed keys.</param>
/// <param name="Bundles">The new bundle versions.</param>
public sealed record OverrideResetDto(int Deleted, IReadOnlyList<string> Locales, IReadOnlyList<string> Keys, IReadOnlyDictionary<string, OverrideBundleDto> Bundles);
