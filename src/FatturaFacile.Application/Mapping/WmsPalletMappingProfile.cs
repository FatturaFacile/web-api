// <copyright file="WmsPalletMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.Pallets;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps pallet builds to their DTOs.
/// </summary>
public sealed class WmsPalletMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsPalletMappingProfile"/> class.
    /// </summary>
    public WmsPalletMappingProfile()
    {
        _ = CreateMap<PalletBuildParcel, PalletBuildParcelDto>()
            .ForMember(d => d.ParcelNumber, o => o.Ignore())
            .ForMember(d => d.SsccCode, o => o.Ignore())
            .ForMember(d => d.OrderNumber, o => o.Ignore());
        _ = CreateMap<PalletBuild, PalletBuildDto>()
            .ForMember(d => d.Lpn, o => o.Ignore())
            .ForMember(d => d.Sscc, o => o.Ignore())
            .ForMember(d => d.ContainerType, o => o.Ignore())
            .ForMember(d => d.UnitStatus, o => o.Ignore())
            .ForMember(d => d.Parcels, o => o.Ignore());
    }
}
