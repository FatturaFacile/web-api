// <copyright file="DmsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Registers the services of the document manager.</summary>
public static class DmsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddDocumentManagement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DmsAccess>();
        _ = services.AddScoped<DmsApprovalFinder>();
        _ = services.AddScoped<DmsApprovalPresenter>();
        _ = services.AddScoped<DmsTemplateWriter>();
        _ = services.AddScoped<DmsAudit>();
        _ = services.AddScoped<DmsQuota>();
        _ = services.AddScoped<DmsLibrary>();
        _ = services.AddScoped<DmsDocumentFinder>();
        _ = services.AddScoped<DmsDocumentPresenter>();
        _ = services.AddScoped<DmsDocumentWriter>();
        _ = services.AddScoped<DmsAttachmentImporter>();
        _ = services.AddScoped<DmsFileReader>();
        _ = services.AddScoped<DmsVersionFinder>();
        _ = services.AddScoped<DmsOcrRunner>();
        _ = services.AddScoped<DmsFolderRules>();
        _ = services.AddScoped<DmsOcrJobFinder>();
        _ = services.AddScoped<DmsExtractionFinder>();
        _ = services.AddScoped<DmsDossierFinder>();
        _ = services.AddScoped<DmsTagLinker>();
        _ = services.AddScoped<DmsPreservationChain>();
        _ = services.AddScoped<DmsLinkTargets>();
        _ = services.AddScoped<DmsLinkWriter>();
        _ = services.AddScoped<IDmsLinkTarget, DmsDocumentLinkTarget>();
        _ = services.AddScoped<IDmsLinkTarget, DmsContactLinkTarget>();
        _ = services.AddScoped<IDmsLinkTarget, DmsInvoiceLinkTarget>();
        _ = services.AddScoped<IDmsLinkTarget, DmsRfqLinkTarget>();
        _ = services.AddSingleton<IDmsOcrEngine, DmsPlainTextOcrEngine>();
        _ = services.AddSingleton<IDmsExtractionDriver, DmsRuleExtractionDriver>();
        return services;
    }
}
