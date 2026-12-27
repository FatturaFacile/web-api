// <copyright file="LocalizationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Registers the services of localization management.</summary>
public static class LocalizationRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddLocalizationAdministration(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<LocalizationAccess>()
            .AddScoped<TranslationOverrides>()
            .AddScoped<TranslationDictionaries>()
            .AddScoped<OverrideEngine>()
            .AddScoped<TerminologyPresetStore>()
            .AddScoped<PresetPlanner>()
            .AddScoped<RecordTranslationStore>()
            .AddScoped<DocumentLocaleStore>();
    }
}
