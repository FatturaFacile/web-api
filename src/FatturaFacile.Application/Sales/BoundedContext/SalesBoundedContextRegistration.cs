// <copyright file="SalesBoundedContextRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.BoundedContext.Commissions;
using FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;
using FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;
using FatturaFacile.Application.Sales.BoundedContext.Dossiers;
using FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;
using FatturaFacile.Application.Sales.BoundedContext.GdoRebates;
using FatturaFacile.Application.Sales.BoundedContext.Leads;
using FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;
using FatturaFacile.Application.Sales.BoundedContext.Opportunities;
using FatturaFacile.Application.Sales.BoundedContext.Orders;
using FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;
using FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;
using FatturaFacile.Application.Sales.BoundedContext.Quotes;
using FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;
using FatturaFacile.Application.Sales.BoundedContext.Subscriptions;
using FatturaFacile.Application.Sales.BoundedContext.Surveys;
using FatturaFacile.Application.Sales.BoundedContext.Tenders;
using FatturaFacile.Application.Sales.BoundedContext.VanRoutes;
using FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Registers the sales bounded context: for every resource the record builder, the creation handler and the listing handler.
/// The handlers with their own logic and the validators are discovered by the scan of the application layer registration; the
/// generic handlers are closed here because the scan does not close open generic handlers. The host registers
/// <see cref="ISbcFigures"/>.
/// </summary>
public static class SalesBoundedContextRegistration
{
    /// <summary>
    /// Adds the services of the sales bounded context.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddSalesBoundedContext(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddSbcResource<UpsertCustomerDossierCommand, SbcCustomerDossier, SbcCustomerDossierDto, CustomerDossierBuilder, SbcCustomerDossierListing>();
        _ = services.AddSbcResource<CaptureLeadCommand, SbcOmnichannelLead, SbcOmnichannelLeadDto, CaptureLeadBuilder, SbcOmnichannelLeadListing>();
        _ = services.AddSbcResource<StoreOpportunityForecastCommand, SbcOpportunityForecast, SbcOpportunityForecastDto, StoreOpportunityForecastBuilder, SbcOpportunityForecastListing>();
        _ = services.AddSbcResource<ConfigureTechnicalCpqBomCommand, SbcCpqConfiguration, SbcCpqConfigurationDto, ConfigureTechnicalCpqBomBuilder, SbcCpqConfigurationListing>();
        _ = services.AddSbcResource<StoreCpqQuoteCommand, SbcCpqQuote, SbcCpqQuoteDto, StoreCpqQuoteBuilder, SbcCpqQuoteListing>();
        _ = services.AddSbcResource<StoreFrameworkOrderCommand, SbcFrameworkOrder, SbcFrameworkOrderDto, StoreFrameworkOrderBuilder, SbcFrameworkOrderListing>();
        _ = services.AddSbcResource<EvaluatePricingGuardrailCommand, SbcPricingGuardrail, SbcPricingGuardrailDto, EvaluatePricingGuardrailBuilder, SbcPricingGuardrailListing>();
        _ = services.AddSbcResource<CreateSubscriptionCommand, SbcRecurringSubscription, SbcRecurringSubscriptionDto, CreateSubscriptionBuilder, SbcRecurringSubscriptionListing>();
        _ = services.AddSbcResource<IssueDdtInvoiceCommand, SbcDdtInvoice, SbcDdtInvoiceDto, IssueDdtInvoiceBuilder, SbcDdtInvoiceListing>();
        _ = services.AddSbcResource<CalculateCommissionCommand, SbcCommissionStatement, SbcCommissionStatementDto, CalculateCommissionBuilder, SbcCommissionStatementListing>();
        _ = services.AddSbcResource<ExecutePortalActionCommand, SbcPortalTransaction, SbcPortalTransactionDto, ExecutePortalActionBuilder, SbcPortalTransactionListing>();
        _ = services.AddSbcResource<ExecuteMarketingCampaignCommand, SbcMarketingCampaign, SbcMarketingCampaignDto, ExecuteMarketingCampaignBuilder, SbcMarketingCampaignListing>();
        _ = services.AddSbcResource<StorePublicPrivateTenderCommand, SbcPublicPrivateTender, SbcPublicPrivateTenderDto, StorePublicPrivateTenderBuilder, SbcPublicPrivateTenderListing>();
        _ = services.AddSbcResource<StoreGdoRebateAgreementCommand, SbcGdoRebateAgreement, SbcGdoRebateAgreementDto, StoreGdoRebateAgreementBuilder, SbcGdoRebateAgreementListing>();
        _ = services.AddSbcResource<ProcessReverseReturnCommand, SbcReverseLogisticsReturn, SbcReverseLogisticsReturnDto, ProcessReverseReturnBuilder, SbcReverseLogisticsReturnListing>();
        _ = services.AddSbcResource<ReconcileVanRouteCommand, SbcVanSellingRoute, SbcVanSellingRouteDto, ReconcileVanRouteBuilder, SbcVanSellingRouteListing>();
        _ = services.AddSbcResource<CalculateFranchisingRoyaltyCommand, SbcFranchisingAffiliate, SbcFranchisingAffiliateDto, CalculateFranchisingRoyaltyBuilder, SbcFranchisingAffiliateListing>();
        _ = services.AddSbcResource<RecordPostDeliverySurveyCommand, SbcPostDeliverySurvey, SbcPostDeliverySurveyDto, RecordPostDeliverySurveyBuilder, SbcPostDeliverySurveyListing>();
        _ = services.AddSbcResource<ProcessWelfareSplitBillingCommand, SbcCorporateWelfareConvention, SbcCorporateWelfareConventionDto, ProcessWelfareSplitBillingBuilder, SbcCorporateWelfareConventionListing>();
        return services;
    }

    private static IServiceCollection AddSbcResource<TCommand, TEntity, TDto, TBuilder, TListing>(this IServiceCollection services)
        where TCommand : IRequest<TDto>
        where TEntity : class, IEntity, ITenantEntity
        where TBuilder : class, ISbcRecordBuilder<TCommand, TEntity>
        where TListing : ISbcListing<TEntity> =>
        services
            .AddScoped<ISbcRecordBuilder<TCommand, TEntity>, TBuilder>()
            .AddTransient<IRequestHandler<TCommand, TDto>, CreateSbcRecordCommandHandler<TCommand, TEntity, TDto>>()
            .AddTransient<IRequestHandler<ListSbcRecordsQuery<TDto>, GridResult<TDto>>, ListSbcRecordsQueryHandler<TEntity, TDto, TListing>>();
}
