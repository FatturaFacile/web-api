// <copyright file="OptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Options;

/// <summary>
/// The values of the enumerations the AI governance screens use; the labels come from the dictionary (Laravel
/// "PlaygroundController@options").
/// </summary>
/// <param name="SensitivityClasses">The data sensitivity classes.</param>
/// <param name="Features">The features.</param>
/// <param name="BudgetFeatures">The features a budget accepts, with "all".</param>
/// <param name="ActionCategories">The action categories.</param>
/// <param name="RedactionModes">The redaction modes.</param>
/// <param name="Regions">The regions.</param>
/// <param name="PiiEntityTypes">The kinds of personal data.</param>
/// <param name="Providers">The model providers.</param>
public sealed record OptionsDto(
    IReadOnlyList<string> SensitivityClasses,
    IReadOnlyList<string> Features,
    IReadOnlyList<string> BudgetFeatures,
    IReadOnlyList<string> ActionCategories,
    IReadOnlyList<string> RedactionModes,
    IReadOnlyList<string> Regions,
    IReadOnlyList<string> PiiEntityTypes,
    IReadOnlyList<ProviderOptionDto> Providers);
