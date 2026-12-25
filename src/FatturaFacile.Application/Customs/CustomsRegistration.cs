// <copyright file="CustomsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Assessments;
using FatturaFacile.Application.Customs.Consolidations;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Customs.ImportBills;
using FatturaFacile.Application.Customs.OriginCertificates;
using FatturaFacile.Application.Customs.Portal;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Customs.Tariffs;
using FatturaFacile.Application.Customs.TradeCompliance;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Customs;

/// <summary>Registers the services of customs.</summary>
public static class CustomsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddCustoms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CustomsDeclarationStore>();
        _ = services.AddScoped<CustomsDossierStore>();
        _ = services.AddScoped<CustomsDossierOpener>();
        _ = services.AddScoped<CustomsProfitabilityGate>();
        _ = services.AddScoped<CustomsDeclarationNumbering>();
        _ = services.AddScoped<CustomsDeclarationChecker>();
        _ = services.AddScoped<CustomsPartyReader>();
        _ = services.AddScoped<CustomsMessageComposer>();
        _ = services.AddScoped<CustomsInvoiceLinks>();
        _ = services.AddScoped<CustomsDocumentRenderer>();
        _ = services.AddScoped<CustomsOriginTextReader>();
        _ = services.AddScoped<ICustomsAssessmentReader, CustomsAssessmentReader>();
        _ = services.AddScoped<CustomsAssessmentArchive>();
        _ = services.AddScoped<CustomsAssessmentPresenter>();
        _ = services.AddScoped<CustomsAssessmentRenderer>();
        _ = services.AddScoped<CustomsLedgerPoster>();
        _ = services.AddScoped<CustomsFinanceGate>();
        _ = services.AddScoped<CustomsPortalAccess>();
        _ = services.AddScoped<CustomsTariffStore>();
        _ = services.AddScoped<CustomsImportBillStore>();
        _ = services.AddScoped<CustomsImportBillPoster>();
        _ = services.AddScoped<CustomsQuoteStore>();
        _ = services.AddScoped<CustomsQuoteWriter>();
        _ = services.AddScoped<CustomsConsolidationStore>();
        _ = services.AddScoped<CustomsCertificateStore>();
        _ = services.AddScoped<CustomsCertificateEvaluator>();
        services.TryAddScoped<ICustomsAssessmentSource, SandboxCustomsAssessmentSource>();
        services.TryAddScoped<ICustomsSignatureVerifier, UnverifiedCustomsSignatureVerifier>();
        return services;
    }
}
