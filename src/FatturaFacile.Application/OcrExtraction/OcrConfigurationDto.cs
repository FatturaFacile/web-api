// <copyright file="OcrConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The extraction settings of a company.</summary>
/// <param name="PrimaryProvider">The engine that reads first.</param>
/// <param name="FallbackProvider">The engine that reads when the first one fails.</param>
/// <param name="ProviderSettings">The settings of the engines, by engine.</param>
/// <param name="AutoConfirmConfidenceThreshold">The confidence from which a reading could be confirmed without a review.</param>
/// <param name="AutoConfirmEnabled">True when confident readings are confirmed without a review.</param>
/// <param name="InboundEmailAddress">The address that turns the attachments of an e-mail into jobs.</param>
/// <param name="Providers">The engines that can be chosen.</param>
public sealed record OcrConfigurationDto(
    string PrimaryProvider,
    string? FallbackProvider,
    IReadOnlyDictionary<string, OcrProviderSettingsDto> ProviderSettings,
    decimal AutoConfirmConfidenceThreshold,
    bool AutoConfirmEnabled,
    string InboundEmailAddress,
    IReadOnlyList<OcrProviderInfoDto> Providers);
