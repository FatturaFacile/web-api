// <copyright file="ManufacturingCostingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Rules;
using FatturaFacile.Application.ManufacturingCosting.Versions;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of manufacturing costing.</summary>
public sealed class ManufacturingCostingMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ManufacturingCostingMappingProfile"/> class.</summary>
    public ManufacturingCostingMappingProfile()
    {
        _ = CreateMap<StandardCostRollupVersion, RollupVersionDto>();
        _ = CreateMap<StandardCostItemBreakdown, ItemBreakdownDto>();
        _ = CreateMap<StandardCostRollupNode, RollupNodeDto>();
        _ = CreateMap<CoProductAllocationRule, CoProductRuleDto>();
        _ = CreateMap<ProductionOrderCostLedger, OrderCostLedgerDto>().ForMember(d => d.OrderStatus, o => o.Ignore());
        _ = CreateMap<ProductionCostLedgerEntry, LedgerEntryDto>();
        _ = CreateMap<ProductionCostVarianceBreakdown, VarianceBreakdownDto>();
    }
}
