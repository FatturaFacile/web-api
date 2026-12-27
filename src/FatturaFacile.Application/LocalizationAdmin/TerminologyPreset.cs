// <copyright file="TerminologyPreset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A vertical terminology preset.</summary>
/// <param name="VerticalCode">The code.</param>
/// <param name="AutoApplyOnModuleActivation">Whether activating the module applies it.</param>
/// <param name="Dictionaries">The texts by locale and key.</param>
/// <param name="VersionHash">The content hash.</param>
public sealed record TerminologyPreset(
    string VerticalCode,
    bool AutoApplyOnModuleActivation,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Dictionaries,
    string VersionHash)
{
    /// <summary>Gets the translation key of the name.</summary>
    public string NameKey => $"I18N_CUSTOMIZER.PRESETS.{VerticalCode}.NAME";

    /// <summary>Gets the translation key of the description.</summary>
    public string DescriptionKey => $"I18N_CUSTOMIZER.PRESETS.{VerticalCode}.DESCRIPTION";
}
