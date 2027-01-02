// <copyright file="CrmRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Accounts;
using FatturaFacile.Application.Crm.Activities;
using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Cpq;
using FatturaFacile.Application.Crm.Fiscal;
using FatturaFacile.Application.Crm.Forecasting;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Crm.Intake;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Crm.Opportunities;
using FatturaFacile.Application.Crm.Partners;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Application.Crm.Segments;
using FatturaFacile.Application.Workflows.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Crm;

/// <summary>
/// Registration of the CRM services (the MediatR handlers and the validators are discovered by assembly scanning).
/// </summary>
public static class CrmRegistration
{
    /// <summary>
    /// Registers the hierarchy services and the default fiscal registry lookup (which a host can replace by registering
    /// its own <see cref="IFiscalRegistryLookup"/> first).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddCrm(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CrmReferences>();
        _ = services.AddScoped<CrmQuotePricing>();
        services.TryAddScoped<ICrmProductConfigurationLookup, NoCrmProductConfigurations>();
        _ = services.AddScoped<CrmAutomationSubjects>();
        _ = services.AddScoped<CrmAutomationEnroller>();
        _ = services.AddScoped<CrmAutomationRunner>();
        _ = services.AddScoped<CrmCampaignAudience>();
        _ = services.AddScoped<CrmSegmentEvaluator>();
        _ = services.AddScoped<CrmConsentService>();
        _ = services.AddScoped<CrmPartnerProgram>();
        _ = services.AddScoped<CrmPipelineSetup>();
        _ = services.AddScoped<CrmAccountPresenter>();
        _ = services.AddScoped<CrmPartyResolver>();
        _ = services.AddScoped<CrmActivityTouch>();
        _ = services.AddScoped<CrmLeadPresenter>();
        _ = services.AddScoped<CrmDuplicatePresenter>();
        _ = services.AddScoped<CrmLeadSettingsStore>();
        _ = services.AddScoped<CrmLeadScorer>();
        _ = services.AddScoped<CrmLeadDeduplicator>();
        _ = services.AddScoped<CrmLeadRouter>();
        _ = services.AddScoped<CrmLeadMerger>();
        _ = services.AddScoped<CrmLeadEventRecorder>();
        _ = services.AddScoped<CrmLeadAudit>();
        _ = services.AddScoped<CrmLeadNotifier>();
        _ = services.AddScoped<CrmIntakeAuthenticator>();
        _ = services.AddScoped<CrmLeadCapture>();
        _ = services.AddScoped<CrmQuotaPresenter>();
        _ = services.AddScoped<CrmOpportunityPresenter>();
        _ = services.AddScoped<CrmBoardPlacement>();
        _ = services.AddScoped<CrmApprovalTrigger>();
        _ = services.AddScoped<CrmStageMover>();
        _ = services.AddScoped<CrmOpportunityFactory>();
        _ = services.AddScoped<IWorkflowOutcomeHandler, CrmOpportunityWorkflowOutcome>();
        _ = services.AddScoped<ContactLoopGuard>();
        _ = services.AddScoped<ContactHierarchyWalker>();
        _ = services.AddScoped<ContactStatementBuilder>();
        services.TryAddScoped<IFiscalRegistryLookup, FormatFiscalRegistryLookup>();
        return services;
    }
}
