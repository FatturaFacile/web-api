// <copyright file="WmsShipmentMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps shipments to their DTOs.
/// </summary>
public sealed class WmsShipmentMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsShipmentMappingProfile"/> class.
    /// </summary>
    public WmsShipmentMappingProfile()
    {
        _ = CreateMap<CarrierService, ShipmentServiceDto>().ForMember(d => d.Carrier, o => o.Ignore());
        _ = CreateMap<DockDoor, ShipmentDockDoorDto>();
        _ = CreateMap<WmsShipmentLoadUnit, ShipmentPackageDto>()
            .ForMember(d => d.Lpn, o => o.Ignore())
            .ForMember(d => d.Sscc, o => o.Ignore());
        _ = CreateMap<WmsShipment, ShipmentDto>()
            .ForMember(d => d.Recipient, o => o.Ignore())
            .ForMember(d => d.TrackingUrl, o => o.Ignore())
            .ForMember(d => d.WaybillData, o => o.Ignore())
            .ForMember(d => d.Service, o => o.Ignore())
            .ForMember(d => d.DockDoor, o => o.Ignore())
            .ForMember(d => d.Packages, o => o.Ignore());
    }
}
