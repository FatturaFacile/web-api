// <copyright file="HumanResourcesTimeBankMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.HumanResources.TimeBank;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Mapping;

/// <summary>The mappings of the time bank ledger and of the onboarding checklists.</summary>
public sealed class HumanResourcesTimeBankMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HumanResourcesTimeBankMappingProfile"/> class.</summary>
    public HumanResourcesTimeBankMappingProfile()
    {
        _ = CreateMap<TimeBankEntry, TimeBankEntryDto>()
            .ForMember(d => d.EmployeeId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.Hours, o => o.MapFrom(s => decimal.Round(s.Minutes / 60m, 2, MidpointRounding.AwayFromZero)));
        _ = CreateMap<OnboardingTask, OnboardingTaskDto>();
        _ = CreateMap<OnboardingChecklist, OnboardingChecklistDto>()
            .ForMember(d => d.Tasks, o => o.Ignore());
    }
}
