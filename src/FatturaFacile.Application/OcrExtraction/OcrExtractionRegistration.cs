// <copyright file="OcrExtractionRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Registers the services of the document extraction.</summary>
public static class OcrExtractionRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddOcrExtraction(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<OcrExtractionOptions>();
        _ = services.AddScoped<OcrJobFinder>();
        _ = services.AddScoped<OcrAudit>();
        _ = services.AddScoped<OcrVendorMatcher>();
        _ = services.AddScoped<OcrConfigurationStore>();
        _ = services.AddScoped<OcrConfigurationPresenter>();
        _ = services.AddScoped<OcrJobPresenter>();
        _ = services.AddScoped<OcrPipeline>();
        _ = services.AddScoped<OcrJobStarter>();
        _ = services.AddScoped<OcrInboundDocumentWriter>();
        _ = services.AddScoped<OcrInboundSignatureVerifier>();
        _ = services.AddScoped<IOcrProvider, NativeOcrProvider>();
        return services;
    }
}
