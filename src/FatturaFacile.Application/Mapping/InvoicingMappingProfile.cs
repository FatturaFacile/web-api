// <copyright file="InvoicingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Application.Sales.NumberingSeries;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the invoicing settings and lifecycle features that sit beside the sales documents.
/// </summary>
public sealed class InvoicingMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvoicingMappingProfile"/> class.
    /// </summary>
    public InvoicingMappingProfile()
    {
        _ = CreateMap<DocumentSequence, NumberingSeriesDto>();
        _ = CreateMap<DeclarationOfIntent, DeclarationOfIntentDto>();
        _ = CreateMap<SalesCommissionSetting, CommissionSettingsDto>();
        _ = CreateMap<SalesTeam, SalesTeamDto>();
        _ = CreateMap<SalesTarget, SalesTargetDto>();
        _ = CreateMap<SalesCommission, SalesCommissionDto>();
        _ = CreateMap<SalesCommissionStatement, CommissionStatementDto>()
            .ForMember(d => d.Commissions, options => options.Ignore());
        _ = CreateMap<BlanketAgreement, BlanketAgreementDto>()
            .ForMember(d => d.CustomerName, options => options.Ignore())
            .ForMember(d => d.DaysToExpiry, options => options.Ignore())
            .ForMember(d => d.Lines, options => options.Ignore());
        _ = CreateMap<BlanketAgreementLine, BlanketAgreementLineDto>()
            .ForCtorParam(nameof(BlanketAgreementLineDto.DeliverySchedule), options => options.MapFrom(line => BlanketAgreementSchedule.Parse(line.DeliverySchedule)));
        _ = CreateMap<BillingSchedule, BillingPlanDto>().ForMember(d => d.Items, options => options.Ignore());
        _ = CreateMap<BillingScheduleItem, BillingPlanItemDto>()
            .ForCtorParam(nameof(BillingPlanItemDto.Name), options => options.MapFrom(item => item.MilestoneName));
    }
}
