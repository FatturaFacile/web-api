// <copyright file="QualityMaintenanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.QualityMaintenance.Conditions;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Application.QualityMaintenance.Ncrs;
using FatturaFacile.Application.QualityMaintenance.Plans;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FatturaFacile.Domain.Quality;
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
        _ = CreateMap<QualityNonconformity, QmcNcrDto>()
            .ForMember(d => d.EffectiveStatus, o => o.Ignore())
            .ForMember(d => d.ExtendedStatus, o => o.Ignore())
            .ForMember(d => d.QuantityAffected, o => o.Ignore())
            .ForMember(d => d.QuantityDefective, o => o.Ignore())
            .ForMember(d => d.DefectCode, o => o.Ignore())
            .ForMember(d => d.ContainmentDisposition, o => o.Ignore())
            .ForMember(d => d.ContainmentAppliedAt, o => o.Ignore())
            .ForMember(d => d.EstimatedCost, o => o.Ignore())
            .ForMember(d => d.ActualCost, o => o.Ignore())
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.InspectionId, o => o.Ignore())
            .ForMember(d => d.InspectionNumber, o => o.Ignore())
            .ForMember(d => d.CapaActions, o => o.Ignore())
            .ForMember(d => d.EightDReports, o => o.Ignore());
        _ = CreateMap<QmcWorkOrderTask, QmcWorkOrderTaskDto>();
        _ = CreateMap<QmcConditionRule, ConditionRuleDto>()
            .ForMember(d => d.WarningThreshold, o => o.MapFrom(s => AssetFormat.Rate(s.WarningThreshold, 6)))
            .ForMember(d => d.CriticalThreshold, o => o.MapFrom(s => AssetFormat.Rate(s.CriticalThreshold, 6)))
            .ForMember(d => d.AssetCode, o => o.Ignore())
            .ForMember(d => d.AssetName, o => o.Ignore());
        _ = CreateMap<QmcConditionReading, ConditionReadingDto>()
            .ForMember(d => d.Value, o => o.MapFrom(s => AssetFormat.Rate(s.Value, 6)))
            .ForMember(d => d.RuleName, o => o.Ignore())
            .ForMember(d => d.ParameterCode, o => o.Ignore())
            .ForMember(d => d.Unit, o => o.Ignore());
        _ = CreateMap<QmcEightDReport, QmcEightDRefDto>();
        _ = CreateMap<QmcEightDReport, EightDDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.D1Team, o => o.Ignore())
            .ForMember(d => d.D2Problem, o => o.Ignore())
            .ForMember(d => d.D3Containment, o => o.Ignore())
            .ForMember(d => d.D4RootCause, o => o.Ignore())
            .ForMember(d => d.D5Notes, o => o.Ignore())
            .ForMember(d => d.D6Notes, o => o.Ignore())
            .ForMember(d => d.D7Prevention, o => o.Ignore())
            .ForMember(d => d.D8Closure, o => o.Ignore())
            .ForMember(d => d.ActionsCount, o => o.Ignore())
            .ForMember(d => d.Actions, o => o.Ignore())
            .ForMember(d => d.Ncrs, o => o.Ignore());
        _ = CreateMap<QmcEightDAction, EightDActionDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore());
        _ = CreateMap<QualityNonconformity, EightDNcrDto>();
    }
}
