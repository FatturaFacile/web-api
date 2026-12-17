// <copyright file="CmmsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Cmms.Meters;
using FatturaFacile.Application.Cmms.Reorders;
using FatturaFacile.Application.Cmms.WorkOrders;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.Application.Mapping;

/// <summary>The mappings of the CMMS module.</summary>
public sealed class CmmsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CmmsMappingProfile"/> class.</summary>
    public CmmsMappingProfile()
    {
        _ = CreateMap<AssetMeterReading, CmmsReadingDto>()
            .ForMember(d => d.RecordedAt, o => o.MapFrom(s => s.ReadAt))
            .ForMember(d => d.RecordedBy, o => o.MapFrom(s => s.RecordedByUserId))
            .ForMember(d => d.ExternalRef, o => o.MapFrom(s => s.ExternalReference));
        _ = CreateMap<CmmsWorkOrderTimeLog, CmmsWorkOrderTimeLogDto>();
        _ = CreateMap<CmmsReorderRequest, CmmsReorderRequestDto>()
            .ForMember(d => d.Product, o => o.Ignore());
        _ = CreateMap<CmmsWorkOrderPlannedPart, CmmsWorkOrderMaterialDto>()
            .ForMember(d => d.QuantityPlanned, o => o.MapFrom(s => s.Quantity))
            .ForMember(d => d.Sku, o => o.Ignore())
            .ForMember(d => d.Name, o => o.Ignore());
    }
}
