// <copyright file="WmsPackingMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.PackingWorkbench;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps packing sessions, parcels and their content.
/// </summary>
public sealed class WmsPackingMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsPackingMappingProfile"/> class.
    /// </summary>
    public WmsPackingMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<PackingSession, PackingSessionDto>()
            .ForMember(d => d.ResolvedVia, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore())
            .ForMember(d => d.WaveOrder, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore())
            .ForMember(d => d.PackagingTypes, o => o.Ignore())
            .ForMember(d => d.NextOrder, o => o.Ignore())
            .ForMember(d => d.Parcels, o => o.Ignore());
        _ = CreateMap<ShipmentParcel, ShipmentParcelDto>()
            .ForMember(d => d.Items, o => o.Ignore());
        _ = CreateMap<ShipmentParcelItem, ParcelItemDto>()
            .ForMember(d => d.SalesOrderLineId, o => o.MapFrom(s => s.SalesOrderItemId));
    }
}
