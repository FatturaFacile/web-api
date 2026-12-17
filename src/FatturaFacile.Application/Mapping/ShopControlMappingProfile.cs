// <copyright file="ShopControlMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ShopControl.Oee;
using FatturaFacile.Application.ShopControl.Quality;
using FatturaFacile.Application.ShopControl.Subcontracting;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the subcontracting, production quality and OEE views.</summary>
public sealed class ShopControlMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ShopControlMappingProfile"/> class.</summary>
    public ShopControlMappingProfile()
    {
        _ = CreateMap<ManufacturingSubcontractOrder, SubcontractOrderDto>()
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<ManufacturingSubcontractLine, SubcontractLineDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId));
        _ = CreateMap<ManufacturingQualityPlan, ProductionQualityPlanDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.Characteristics, o => o.Ignore());
        _ = CreateMap<ManufacturingQualityCharacteristic, ProductionQualityCharacteristicDto>();
        _ = CreateMap<ManufacturingNonConformance, ProductionNonConformanceDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId));
        _ = CreateMap<ManufacturingQualityInspection, ProductionInspectionDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.CharacteristicResults, o => o.Ignore())
            .ForMember(d => d.NonConformances, o => o.Ignore());
        _ = CreateMap<ManufacturingOeeLog, ProductionOeeLogDto>()
            .ForMember(d => d.MachineCenterId, o => o.MapFrom(s => s.MachineId));
    }
}
