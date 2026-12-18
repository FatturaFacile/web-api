// <copyright file="HumanResourcesTimeRulesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Mapping;

/// <summary>The mappings of the overtime rules, monthly closings, night work balances, badges and schedule groups.</summary>
public sealed class HumanResourcesTimeRulesMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HumanResourcesTimeRulesMappingProfile"/> class.</summary>
    public HumanResourcesTimeRulesMappingProfile()
    {
        _ = CreateMap<OvertimeRule, OvertimeRuleDto>();
        _ = CreateMap<NightCompensationBalance, NightWorkBalanceDto>();
        _ = CreateMap<TimeBadge, TimeBadgeDto>();
        _ = CreateMap<ScheduleGroup, ScheduleGroupDto>()
            .ForMember(d => d.Rules, o => o.Ignore());
        _ = CreateMap<ScheduleGroupRule, ScheduleGroupRuleDto>()
            .ForMember(d => d.CreatedBy, o => o.MapFrom(s => s.CreatedByUserId));
        _ = CreateMap<ScheduleGroupMember, ScheduleGroupMemberDto>();
        _ = CreateMap<TimePeriodClosing, TimeClosingDto>()
            .ForMember(d => d.ClosedBy, o => o.MapFrom(s => s.ClosedByUserId))
            .ForMember(d => d.ReopenedBy, o => o.MapFrom(s => s.ReopenedByUserId))
            .ForMember(d => d.Summary, o => o.MapFrom(s => TimeReportJson.Parse(s.Summary)));
    }
}
