// <copyright file="MultiBranchMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the multi-branch entities to their DTOs.</summary>
public sealed class MultiBranchMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="MultiBranchMappingProfile"/> class.</summary>
    public MultiBranchMappingProfile()
    {
        _ = CreateMap<Branch, CompanyBranchDto>()
            .ForMember(d => d.BranchType, o => o.MapFrom(s => BranchTypeCodes.ToCode(s.BranchType)))
            .ForMember(d => d.SeparateVatActivityCode, o => o.Ignore());
        _ = CreateMap<Branch, BranchContextBranchDto>()
            .ForMember(d => d.BranchType, o => o.MapFrom(s => BranchTypeCodes.ToCode(s.BranchType)));
        _ = CreateMap<UserBranchAssignment, BranchAssignmentDto>()
            .ForMember(d => d.BranchCode, o => o.Ignore());
        _ = CreateMap<SeparateVatActivityArt36, VatActivityDto>();
        _ = CreateMap<SectionalDocumentSequence, SectionalSequenceDto>()
            .ForMember(d => d.BranchCode, o => o.Ignore())
            .ForMember(d => d.ActivityCode, o => o.Ignore())
            .ForMember(d => d.LastFormattedNumber, o => o.Ignore())
            .ForMember(d => d.NextFormattedNumber, o => o.Ignore());
        _ = CreateMap<Art36InternalTransfer, InternalTransferDto>()
            .ForMember(d => d.DocumentTypeCode, o => o.MapFrom(_ => "TD27"))
            .ForMember(d => d.FromActivityCode, o => o.Ignore())
            .ForMember(d => d.ToActivityCode, o => o.Ignore());
        _ = CreateMap<GeographicRegionalPriceList, GeoPriceListDto>()
            .ForMember(d => d.RegionCantonOrBranchList, o => o.MapFrom(s => s.Zones))
            .ForMember(d => d.TransportZoneWeightTiers, o => o.MapFrom(s => s.TransportZoneWeightTiers))
            .ForMember(d => d.OverridesCount, o => o.Ignore())
            .ForMember(d => d.Overrides, o => o.Ignore());
        _ = CreateMap<GeographicPriceListItemOverride, GeoPriceOverrideDto>();
    }
}
