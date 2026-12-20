// <copyright file="UpdateOcrConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Saves the extraction settings of the company.</summary>
/// <param name="PrimaryProvider">The engine that reads first.</param>
/// <param name="FallbackProvider">The engine that reads when the first one fails.</param>
/// <param name="ProviderSettings">The settings of the engines, which replace the stored ones; absent keeps them.</param>
/// <param name="AutoConfirmConfidenceThreshold">The confidence from 50 to 100; empty keeps the stored one.</param>
/// <param name="AutoConfirmEnabled">The auto-confirmation switch; empty keeps the stored one.</param>
public sealed record UpdateOcrConfigurationCommand(
    string? PrimaryProvider,
    string? FallbackProvider,
    IReadOnlyDictionary<string, OcrProviderSettingsInput>? ProviderSettings,
    decimal? AutoConfirmConfidenceThreshold,
    bool? AutoConfirmEnabled)
    : ICommand<OcrConfigurationDto>, ITransactionalRequest;
