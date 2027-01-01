// <copyright file="CrmMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Accounts;
using FatturaFacile.Application.Crm.Activities;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Crm.Opportunities;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper maps of the CRM entities to their API representations.
/// </summary>
public sealed class CrmMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CrmMappingProfile"/> class.
    /// </summary>
    public CrmMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<ContactAddress, ContactAddressDto>();
        _ = CreateMap<ContactPerson, ContactPersonDto>();
        _ = CreateMap<Contact, ContactDto>()
            .ForCtorParam(nameof(ContactDto.Addresses), options => options.MapFrom(_ => (IReadOnlyList<ContactAddressDto>?)null))
            .ForCtorParam(nameof(ContactDto.Persons), options => options.MapFrom(_ => (IReadOnlyList<ContactPersonDto>?)null));
        _ = CreateMap<PortalSetting, PortalSettingDto>();
        _ = CreateMap<CrmAccount, CrmAccountDto>()
            .ForMember(d => d.Contact, o => o.Ignore())
            .ForMember(d => d.Tags, o => o.Ignore());
        _ = CreateMap<Contact, CrmAccountContactDto>();
        _ = CreateMap<CrmActivity, CrmActivityDto>();
        _ = CreateMap<CrmLead, CrmLeadDto>()
            .ForMember(d => d.FullName, o => o.Ignore())
            .ForMember(d => d.RatingLabel, o => o.Ignore())
            .ForMember(d => d.ScoreBreakdown, o => o.Ignore())
            .ForMember(d => d.ScoreModel, o => o.Ignore())
            .ForMember(d => d.ScoredAt, o => o.Ignore())
            .ForMember(d => d.StateRegion, o => o.Ignore())
            .ForMember(d => d.EmployeeCount, o => o.Ignore())
            .ForMember(d => d.AnnualRevenueEstimate, o => o.Ignore())
            .ForMember(d => d.LeadSource, o => o.Ignore())
            .ForMember(d => d.Tags, o => o.Ignore());
        _ = CreateMap<CrmOpportunity, CrmOpportunityDto>()
            .ForMember(d => d.WeightedAmount, o => o.Ignore())
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.Account, o => o.Ignore())
            .ForMember(d => d.Stage, o => o.Ignore())
            .ForMember(d => d.Tags, o => o.Ignore())
            .ForMember(d => d.LineItems, o => o.Ignore());
        _ = CreateMap<CrmOpportunityLineItem, CrmOpportunityLineDto>();
        _ = CreateMap<CrmOpportunityStageHistory, CrmStageHistoryDto>()
            .ForMember(d => d.FromStage, o => o.Ignore())
            .ForMember(d => d.ToStage, o => o.Ignore());
        _ = CreateMap<CrmPipeline, CrmPipelineDto>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.OpportunitiesCount, o => o.Ignore())
            .ForMember(d => d.Stages, o => o.Ignore());
        _ = CreateMap<CrmLossReason, CrmLossReasonDto>()
            .ForMember(d => d.Translations, o => o.Ignore());
        _ = CreateMap<CrmPipelineStage, CrmStageDto>()
            .ForMember(d => d.Translations, o => o.Ignore())
            .ForMember(d => d.RepricedOpportunities, o => o.Ignore())
            .ForMember(d => d.Position, o => o.MapFrom(s => s.Sequence))
            .ForMember(d => d.Probability, o => o.MapFrom(s => s.DefaultProbability))
            .ForMember(d => d.SlaDays, o => o.MapFrom(s => s.StaleDays));
    }
}
