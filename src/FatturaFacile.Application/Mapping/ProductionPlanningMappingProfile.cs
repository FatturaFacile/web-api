// <copyright file="ProductionPlanningMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionPlanning;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the records of manufacturing planning.</summary>
public sealed class ProductionPlanningMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProductionPlanningMappingProfile"/> class.</summary>
    public ProductionPlanningMappingProfile()
    {
        _ = CreateMap<ManufacturingMrpRun, MrpRunDto>()
            .ForMember(d => d.PlannedOrders, o => o.Ignore())
            .ForMember(d => d.Shortages, o => o.Ignore());
        _ = CreateMap<ManufacturingMrpPlannedOrder, MrpPlannedOrderDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore());
        _ = CreateMap<ManufacturingMrpShortage, MrpShortageDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore());
        _ = CreateMap<ManufacturingDemandForecast, DemandForecastDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId));
    }
}
