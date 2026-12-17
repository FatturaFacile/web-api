// <copyright file="PlmMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps product lifecycle management.</summary>
public sealed class PlmMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="PlmMappingProfile"/> class.</summary>
    public PlmMappingProfile()
    {
        _ = CreateMap<ItemRevision, RevisionDto>()
            .ForMember(d => d.MfgItemId, o => o.MapFrom(s => s.ItemId))
            .ForMember(d => d.Item, o => o.Ignore())
            .ForMember(d => d.EbomStructureJson, o => o.MapFrom((s, _) => PlmJson.Read(s.EbomStructureJson)))
            .ForMember(d => d.CadDrawingPdfAndStepFileIds, o => o.MapFrom((s, _) => PlmJson.ReadList(s.CadDrawingPdfAndStepFileIds)))
            .ForMember(d => d.RegulatoryMetadataJson, o => o.MapFrom((s, _) => PlmJson.Read(s.RegulatoryMetadataJson)))
            .ForMember(d => d.MesDrawingObsoleteWatermark, o => o.MapFrom(s => s.IsObsoleteForMes));
    }
}
