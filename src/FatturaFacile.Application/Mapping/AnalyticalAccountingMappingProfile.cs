// <copyright file="AnalyticalAccountingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Drivers;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the analytical accounting module.</summary>
public sealed class AnalyticalAccountingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AnalyticalAccountingMappingProfile"/> class.</summary>
    public AnalyticalAccountingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<AnalyticalCenter, CenterDto>()
            .ForMember(d => d.NameTranslations, o => o.MapFrom(s => AnalyticalJson.ReadNames(s.NameTranslationsJson)))
            .ForMember(d => d.Metadata, o => o.MapFrom(s => AnalyticalJson.ReadMetadata(s.MetadataJson)));
        _ = CreateMap<AnalyticalCenter, CenterRowDto>();
        _ = CreateMap<AnalyticalCenter, CenterTreeNodeDto>()
            .ForMember(d => d.Children, o => o.Ignore());
        _ = CreateMap<AnalyticalDerivationRule, DerivationRuleDto>();
        _ = CreateMap<AllocationDriver, DriverDto>();
        _ = CreateMap<DriverValue, DriverValueDto>();
        _ = CreateMap<AnalyticalEntry, EntryDto>()
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<AnalyticalEntryLine, EntryLineDto>()
            .ForMember(d => d.DerivationMeta, o => o.MapFrom(s => AnalyticalJson.ReadMetadata(s.DerivationMetaJson)));
        _ = CreateMap<ApportionmentSchedule, ScheduleDto>()
            .ForMember(d => d.Steps, o => o.Ignore());
        _ = CreateMap<ApportionmentScheduleStep, ScheduleStepDto>()
            .ForMember(d => d.FixedWeightsJson, o => o.MapFrom(s => AnalyticalJson.ReadMetadata(s.FixedWeightsJson)))
            .ForMember(d => d.TargetFilterJson, o => o.MapFrom(s => AnalyticalJson.ReadMetadata(s.TargetFilterJson)));
        _ = CreateMap<ApportionmentRun, RunDto>()
            .ForMember(d => d.Warnings, o => o.MapFrom(s => RunJson.ReadWarnings(s.WarningsJson)))
            .ForMember(d => d.Steps, o => o.Ignore())
            .ForMember(d => d.Allocations, o => o.Ignore());
        _ = CreateMap<ApportionmentRunStep, RunStepDto>()
            .ForMember(d => d.Warnings, o => o.MapFrom(s => RunJson.ReadWarnings(s.WarningsJson)));
        _ = CreateMap<ApportionmentRunAllocation, RunAllocationDto>();
    }
}
