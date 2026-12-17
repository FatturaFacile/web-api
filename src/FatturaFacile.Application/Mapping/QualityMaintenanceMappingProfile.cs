// <copyright file="QualityMaintenanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Application.QualityMaintenance.Plans;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the quality and maintenance module.</summary>
public sealed class QualityMaintenanceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="QualityMaintenanceMappingProfile"/> class.</summary>
    public QualityMaintenanceMappingProfile()
    {
        _ = CreateMap<QmcInspectionPlanItem, InspectionPlanItemDto>();
        _ = CreateMap<QmcInspectionPlan, InspectionPlanDto>()
            .ForMember(d => d.Standards, o => o.Ignore())
            .ForMember(d => d.ItemsCount, o => o.Ignore())
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<QmcInspectionResult, InspectionResultDto>();
        _ = CreateMap<QmcInspection, InspectionDto>()
            .ForMember(d => d.PlanCode, o => o.Ignore())
            .ForMember(d => d.PlanName, o => o.Ignore())
            .ForMember(d => d.Summary, o => o.Ignore())
            .ForMember(d => d.Results, o => o.Ignore());
    }
}
