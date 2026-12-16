// <copyright file="DebtCollectionMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Batches;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.InterestRates;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.Offices;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.DebtCollection.Policies;
using FatturaFacile.Application.DebtCollection.Templates;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the dunning module.</summary>
public sealed class DebtCollectionMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DebtCollectionMappingProfile"/> class.</summary>
    public DebtCollectionMappingProfile()
    {
        _ = CreateMap<DunningPolicy, PolicyDto>()
            .ForMember(d => d.Levels, o => o.Ignore());
        _ = CreateMap<DunningPolicyLevel, PolicyLevelDto>()
            .ForMember(d => d.Channels, o => o.MapFrom(s => DunningChannels.Split(s.Channels)));
        _ = CreateMap<DunningInterestRate, InterestRateDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<EnforcementOffice, EnforcementOfficeDto>();
        _ = CreateMap<DunningTemplate, TemplateDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<DunningNotice, NoticeDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.Receipts, o => o.Ignore());
        _ = CreateMap<DunningNoticeLine, NoticeLineDto>();
        _ = CreateMap<DunningPecReceipt, PecReceiptDto>();
        _ = CreateMap<DunningBatch, BatchDto>()
            .ForMember(d => d.Notices, o => o.Ignore());
        _ = CreateMap<DunningExclusion, ExclusionDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore());
        _ = CreateMap<DunningPaymentPlan, PaymentPlanDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.ReceivableItemIds, o => o.MapFrom(s => DunningJson.Ids(s.ReceivableItemIds)))
            .ForMember(d => d.Installments, o => o.MapFrom(s => DunningJson.Read<List<PlanInstallmentDto>>(s.Installments) ?? new List<PlanInstallmentDto>()));
        _ = CreateMap<DunningDossier, DossierDto>()
            .ForMember(d => d.CustomerName, o => o.Ignore())
            .ForMember(d => d.Office, o => o.MapFrom(s => DunningJson.Read<DossierOfficeSnapshot>(s.OfficeSnapshot)))
            .ForMember(d => d.ReceivableItemIds, o => o.MapFrom(s => DunningJson.Ids(s.ReceivableItemIds)));
    }
}
