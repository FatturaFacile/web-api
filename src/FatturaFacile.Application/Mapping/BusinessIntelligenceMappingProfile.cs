// <copyright file="BusinessIntelligenceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the business intelligence records.</summary>
public sealed class BusinessIntelligenceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="BusinessIntelligenceMappingProfile"/> class.</summary>
    public BusinessIntelligenceMappingProfile()
    {
        _ = CreateMap<BiDashboard, DashboardDto>()
            .ForMember(d => d.Filters, o => o.MapFrom((s, _) => s.FiltersJson ?? "{}"))
            .ForMember(d => d.OwnerName, o => o.Ignore())
            .ForMember(d => d.IsOwner, o => o.Ignore())
            .ForMember(d => d.CanEdit, o => o.Ignore())
            .ForMember(d => d.Widgets, o => o.Ignore());
        _ = CreateMap<BiDashboardWidget, WidgetDto>()
            .ForMember(d => d.Spec, o => o.MapFrom((s, _) => s.SpecJson))
            .ForMember(d => d.CalculatedMeasures, o => o.MapFrom((s, _) => s.CalculatedMeasuresJson ?? "[]"))
            .ForMember(d => d.Config, o => o.MapFrom((s, _) => s.ConfigJson ?? "{}"))
            .ForMember(d => d.Layout, o => o.MapFrom((s, _) => new WidgetLayoutDto(s.LayoutX, s.LayoutY, s.LayoutW, s.LayoutH)));
        _ = CreateMap<BiSnapshot, SnapshotDto>()
            .ForMember(d => d.Payload, o => o.MapFrom((s, _) => s.PayloadJson));
        _ = CreateMap<BiShare, ShareDto>()
            .ForMember(d => d.UserName, o => o.Ignore());
        _ = CreateMap<BiCalculatedMeasure, CalculatedMeasureDto>();
        _ = CreateMap<BiSavedQuery, SavedQueryDto>()
            .ForMember(d => d.Spec, o => o.MapFrom((s, _) => s.SpecJson))
            .ForMember(d => d.CalculatedMeasures, o => o.MapFrom((s, _) => s.CalculatedMeasuresJson ?? "[]"))
            .ForMember(d => d.Pivot, o => o.MapFrom((s, _) => s.PivotJson))
            .ForMember(d => d.OwnerName, o => o.Ignore())
            .ForMember(d => d.IsOwner, o => o.Ignore())
            .ForMember(d => d.CanEdit, o => o.Ignore());
    }
}
