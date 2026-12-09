// <copyright file="AiSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// The AI governance settings of a tenant: the provider setup (secrets are never returned), the automation rules of every workflow
/// with their effective policy, the supported providers with their defaults and whether the tenant allowed external AI providers.
/// </summary>
/// <param name="ExternalProvidersAllowed">True when the tenant allows hosted providers.</param>
/// <param name="Providers">The providers the tenant set up, by provider.</param>
/// <param name="Rules">The automation rules of every workflow.</param>
/// <param name="SupportedProviders">The supported providers with their defaults.</param>
/// <param name="DataClassifications">The data classifications, from the least to the most sensitive.</param>
public sealed record AiSettingsDto(
    bool ExternalProvidersAllowed,
    IReadOnlyList<AiProviderDto> Providers,
    IReadOnlyList<AutomationRuleSettingDto> Rules,
    IReadOnlyList<AiProviderDefault> SupportedProviders,
    IReadOnlyList<string> DataClassifications);
