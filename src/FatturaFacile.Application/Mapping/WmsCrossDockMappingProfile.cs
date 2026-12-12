// <copyright file="WmsCrossDockMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// The maps of the cross-dock orders.
/// </summary>
public sealed class WmsCrossDockMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsCrossDockMappingProfile"/> class.
    /// </summary>
    public WmsCrossDockMappingProfile()
    {
        _ = CreateMap<StockItem, CrossDockStockItemDto>();
        _ = CreateMap<CrossDockLine, CrossDockLineDto>()
            .ForMember(d => d.StockItem, o => o.Ignore());
        _ = CreateMap<CrossDockOrder, CrossDockOrderDto>()
            .ForMember(d => d.Warehouse, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.MatchStatus, o => o.Ignore())
            .ForMember(d => d.Adr, o => o.Ignore());
    }
}
