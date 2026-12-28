// <copyright file="PresetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>A preset and its state for the company.</summary>
/// <param name="VerticalCode">The code.</param>
/// <param name="NameKey">The name key.</param>
/// <param name="DescriptionKey">The description key.</param>
/// <param name="AutoApplyOnModuleActivation">Whether activating the module applies it.</param>
/// <param name="VersionHash">The content hash.</param>
/// <param name="KeyCounts">The number of texts by locale.</param>
/// <param name="TotalKeys">The number of keys.</param>
/// <param name="Applied">Whether it is applied.</param>
/// <param name="Application">The application.</param>
public sealed record PresetDto(
    string VerticalCode,
    string NameKey,
    string DescriptionKey,
    bool AutoApplyOnModuleActivation,
    string VersionHash,
    IReadOnlyDictionary<string, int> KeyCounts,
    int TotalKeys,
    bool Applied,
    PresetApplicationDto? Application);
