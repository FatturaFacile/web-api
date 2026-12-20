// <copyright file="OcrConfigurationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Builds the configuration a company sees.</summary>
/// <param name="providers">The engines this installation can run.</param>
/// <param name="options">The settings of the extraction.</param>
public sealed class OcrConfigurationPresenter(IEnumerable<IOcrProvider> providers, IOptions<OcrExtractionOptions> options)
{
    /// <summary>Gets the inbound address of a company.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <param name="options">The settings of the extraction.</param>
    /// <returns>The address.</returns>
    public static string AddressOf(OcrConfiguration configuration, OcrExtractionOptions options)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(options);
        return OcrInboundAddress.Build(configuration.InboundEmailToken, options.InboundEmailDomain);
    }

    /// <summary>Presents a configuration.</summary>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The configuration without the API keys.</returns>
    public OcrConfigurationDto Present(OcrConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var available = providers.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        var settings = OcrProviderSettingsStore.Read(configuration.ProviderSettingsJson)
            .ToDictionary(
                pair => pair.Key,
                pair => new OcrProviderSettingsDto(pair.Value.Endpoint, pair.Value.Model, pair.Value.Languages, !string.IsNullOrEmpty(pair.Value.ProtectedApiKey)),
                StringComparer.Ordinal);
        return new OcrConfigurationDto(
            configuration.PrimaryProvider,
            configuration.FallbackProvider,
            settings,
            configuration.AutoConfirmConfidenceThreshold,
            configuration.AutoConfirmEnabled,
            AddressOf(configuration, options.Value),
            [.. OcrProviders.All.Select(name => new OcrProviderInfoDto(name, available.Contains(name)))]);
    }
}
