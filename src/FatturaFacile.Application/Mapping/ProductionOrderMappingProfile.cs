// <copyright file="ProductionOrderMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps production orders.</summary>
public sealed class ProductionOrderMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProductionOrderMappingProfile"/> class.</summary>
    public ProductionOrderMappingProfile()
    {
        _ = CreateMap<ManufacturingProductionOrder, ProductionOrderDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.WipBalance, o => o.MapFrom(s => s.Status == ManufacturingProductionOrder.Closed ? 0m : s.WipBalance))
            .ForMember(d => d.ItemCode, o => o.Ignore())
            .ForMember(d => d.ItemName, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.Operations, o => o.Ignore());
        _ = CreateMap<ProductionOrderLine, ProductionOrderLineDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.ReservedQuantity, o => o.MapFrom(s => s.AllocatedQuantity))
            .ForMember(d => d.IssuedQuantity, o => o.MapFrom(s => s.ConsumedQuantity))
            .ForMember(d => d.StandardUnitCost, o => o.MapFrom(s => s.UnitCost));
        _ = CreateMap<ProductionOrderOperation, ProductionOrderOperationDto>();
        _ = CreateMap<ProductionMaterialMovement, MaterialMovementDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId));
        _ = CreateMap<ProductionOperationConfirmation, OperationConfirmationDto>();
    }
}
