// <copyright file="CustomFieldsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields.Printing;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Registers the custom fields services.</summary>
public static class CustomFieldsRegistration
{
    /// <summary>Adds the custom fields services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddCustomFields(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services
            .AddScoped<CustomFieldTexts>()
            .AddScoped<CustomFieldLayouts>()
            .AddScoped<CustomFieldReferences>()
            .AddScoped<CustomFieldValueStore>()
            .AddScoped<CustomFieldListSearch>()
            .AddScoped<CustomFieldRecords>()
            .AddScoped<CustomFieldPresenter>()
            .AddScoped<CustomPrintTemplates>()
            .AddScoped<PrintDocumentReader>()
            .AddScoped<PrintDocumentDataBuilder>()
            .AddScoped<CustomPrintRenderer>();
        return services;
    }
}
