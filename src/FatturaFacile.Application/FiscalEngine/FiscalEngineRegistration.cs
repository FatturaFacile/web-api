// <copyright file="FiscalEngineRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine.Engines;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Application.FiscalEngine.Xml;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.FiscalEngine;

/// <summary>
/// Registers the services of the fiscal engine.
/// </summary>
public static class FiscalEngineRegistration
{
    /// <summary>Registers the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddFiscalEngine(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<FiscalEngineOptions>();
        _ = services.AddScoped<FiscalRuleLookup>();
        _ = services.AddScoped<FiscalRuleWriter>();
        _ = services.AddScoped<IFiscalEngine, SwissFiscalEngine>();
        _ = services.AddScoped<IFiscalEngine, ItalianFiscalEngine>();
        _ = services.AddScoped<FiscalEngineRegistry>();
        _ = services.AddSingleton<IXmlSchemaCheck, FatturaPaSchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, LipeSchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, SuisseTaxSchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, EbillSchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, Pain001SchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, Pain008SchemaCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, PagoPaReceiptCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, PagoPaReportingFlowCheck>();
        _ = services.AddSingleton<IXmlSchemaCheck, XbrlInstanceCheck>();
        _ = services.AddScoped<XmlPreflightPipeline>();
        return services;
    }
}
