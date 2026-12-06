// <copyright file="SalesBoundedContextMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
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
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the sales bounded context records.
/// </summary>
public sealed class SalesBoundedContextMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SalesBoundedContextMappingProfile"/> class.
    /// </summary>
    public SalesBoundedContextMappingProfile()
    {
        _ = CreateMap<SbcCustomerDossier, SbcCustomerDossierDto>()
            .ForMember(d => d.Subsidiaries, options => options.Ignore());
        _ = CreateMap<SbcOmnichannelLead, SbcOmnichannelLeadDto>();
        _ = CreateMap<SbcOpportunityForecast, SbcOpportunityForecastDto>();
        _ = CreateMap<SbcCpqConfiguration, SbcCpqConfigurationDto>();
        _ = CreateMap<SbcCpqQuote, SbcCpqQuoteDto>();
        _ = CreateMap<SbcFrameworkOrder, SbcFrameworkOrderDto>();
        _ = CreateMap<SbcPricingGuardrail, SbcPricingGuardrailDto>();
        _ = CreateMap<SbcRecurringSubscription, SbcRecurringSubscriptionDto>();
        _ = CreateMap<SbcDdtInvoice, SbcDdtInvoiceDto>();
        _ = CreateMap<SbcCommissionStatement, SbcCommissionStatementDto>();
        _ = CreateMap<SbcPortalTransaction, SbcPortalTransactionDto>();
        _ = CreateMap<SbcMarketingCampaign, SbcMarketingCampaignDto>();
        _ = CreateMap<SbcPublicPrivateTender, SbcPublicPrivateTenderDto>();
        _ = CreateMap<SbcGdoRebateAgreement, SbcGdoRebateAgreementDto>();
        _ = CreateMap<SbcReverseLogisticsReturn, SbcReverseLogisticsReturnDto>();
        _ = CreateMap<SbcVanSellingRoute, SbcVanSellingRouteDto>();
        _ = CreateMap<SbcFranchisingAffiliate, SbcFranchisingAffiliateDto>();
        _ = CreateMap<SbcPostDeliverySurvey, SbcPostDeliverySurveyDto>();
        _ = CreateMap<SbcCorporateWelfareConvention, SbcCorporateWelfareConventionDto>();
    }
}
