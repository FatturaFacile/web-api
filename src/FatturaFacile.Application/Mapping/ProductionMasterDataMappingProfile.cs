// <copyright file="ProductionMasterDataMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Items;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the production master data.</summary>
public sealed class ProductionMasterDataMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProductionMasterDataMappingProfile"/> class.</summary>
    public ProductionMasterDataMappingProfile()
    {
        _ = CreateMap<ManufacturingItem, ItemDto>()
            .ForMember(d => d.ProcurementType, o => o.MapFrom(s => s.EffectiveProcurementType));
        _ = CreateMap<ManufacturingWorkCenter, WorkCenterDto>();
        _ = CreateMap<BillOfMaterialsComponent, BomComponentDto>()
            .ForMember(d => d.ComponentItemCode, o => o.Ignore());
        _ = CreateMap<BillOfMaterials, BomDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.ComponentsCount, o => o.Ignore())
            .ForMember(d => d.Components, o => o.Ignore());
    }
}
