// <copyright file="ResourceCapacityMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.Mapping;

/// <summary>The resource planning views.</summary>
public sealed class ResourceCapacityMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ResourceCapacityMappingProfile"/> class.</summary>
    public ResourceCapacityMappingProfile()
    {
        _ = CreateMap<RpSkill, RpSkillDto>();
        _ = CreateMap<RpEmployeeSkillProfile, RpProfileDto>()
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.SkillName, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.IsValid, o => o.Ignore())
            .ForMember(d => d.RequiresCertification, o => o.Ignore())
            .ForMember(d => d.CertificationCode, o => o.Ignore())
            .ForMember(d => d.CertificationStatus, o => o.Ignore())
            .ForMember(d => d.CertificationValidUntil, o => o.Ignore());
        _ = CreateMap<RpResource, RpResourceDto>()
            .ForMember(d => d.WeeklyContractHours, o => o.MapFrom(s => Math.Round(s.WeeklyHours, 2, MidpointRounding.AwayFromZero)))
            .ForMember(d => d.FteRatio, o => o.MapFrom(s => Math.Round(s.FteRatio, 2, MidpointRounding.AwayFromZero)))
            .ForMember(d => d.HourlyCost, o => o.MapFrom(s => Math.Round(s.HourlyCost, 2, MidpointRounding.AwayFromZero)))
            .ForMember(d => d.Country, o => o.MapFrom(s => s.Location.Country))
            .ForMember(d => d.Region, o => o.MapFrom(s => s.Location.Region));
        _ = CreateMap<RpUtilizationTarget, RpTargetDto>();
        _ = CreateMap<RpLocalHoliday, RpLocalHolidayDto>()
            .ForMember(d => d.IsGeneric, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<RpResourceAllocation, RpAllocationDto>()
            .ForMember(d => d.ProjectName, o => o.Ignore())
            .ForMember(d => d.WbsNodeTitle, o => o.Ignore())
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.CrmOpportunityName, o => o.Ignore());
        _ = CreateMap<RpCapacitySnapshot, RpSnapshotDto>();
    }
}
