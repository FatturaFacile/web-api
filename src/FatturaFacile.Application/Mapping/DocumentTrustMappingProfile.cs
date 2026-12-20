// <copyright file="DocumentTrustMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the preservation archive to its views.</summary>
public sealed class DocumentTrustMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DocumentTrustMappingProfile"/> class.</summary>
    public DocumentTrustMappingProfile()
    {
        _ = CreateMap<PreservationRecord, PreservationRecordDto>();
        _ = CreateMap<PreservationAccessLog, PreservationAccessLogDto>()
            .ForMember(d => d.Details, o => o.MapFrom(s => PreservationJson.ReadObject(s.DetailsJson)));
        _ = CreateMap<PreservationItem, PreservationItemDto>()
            .ForMember(d => d.Size, o => o.MapFrom(s => s.SizeBytes))
            .ForMember(d => d.PackageStatus, o => o.Ignore());
        _ = CreateMap<PreservationDisposalProposal, DisposalProposalDto>()
            .ForMember(d => d.PackageName, o => o.Ignore());
        _ = CreateMap<PreservationDisposal, DisposalDto>()
            .ForMember(d => d.Files, o => o.Ignore());
    }
}
