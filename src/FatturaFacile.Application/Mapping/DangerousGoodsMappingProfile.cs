// <copyright file="DangerousGoodsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.Application.Mapping;

/// <summary>The views of the dangerous goods entities.</summary>
public sealed class DangerousGoodsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DangerousGoodsMappingProfile"/> class.</summary>
    public DangerousGoodsMappingProfile()
    {
        _ = CreateMap<AdrUnCatalogEntry, AdrUnCatalogEntryDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<AdrMixedLoadingRule, AdrMixedLoadingRuleDto>()
            .ForMember(d => d.IsGlobal, o => o.MapFrom(s => s.TenantId == null));
        _ = CreateMap<ProductDangerousProfile, ProductDangerousProfileDto>()
            .ForMember(d => d.CatalogEntry, o => o.Ignore());
        _ = CreateMap<SdsDocumentRevision, SdsRevisionDto>();
        _ = CreateMap<CustomerSdsDelivery, SdsDeliveryDto>()
            .ForMember(d => d.RevisionVersion, o => o.Ignore());
        _ = CreateMap<AdrDriverCertificate, AdrDriverCertificateDto>()
            .ForMember(d => d.IsExpired, o => o.Ignore());
        _ = CreateMap<AdrVehicleProfile, AdrVehicleProfileDto>();
    }
}
