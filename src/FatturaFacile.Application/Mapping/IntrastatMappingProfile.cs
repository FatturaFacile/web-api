// <copyright file="IntrastatMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the entities of INTRASTAT.</summary>
public sealed class IntrastatMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="IntrastatMappingProfile"/> class.</summary>
    public IntrastatMappingProfile()
    {
        _ = CreateMap<IntrastatDeclaration, IntrastatDeclarationDto>()
            .ForMember(d => d.Model, o => o.MapFrom(s => IntrastatFlows.ModelOf(s.Flow)))
            .ForMember(d => d.GenerationReport, o => o.MapFrom(s => IntrastatJson.Document(s.GenerationReport)))
            .ForMember(d => d.Sections, o => o.Ignore())
            .ForMember(d => d.Lines, o => o.Ignore());
        _ = CreateMap<IntrastatDeclarationLine, IntrastatLineDto>()
            .ForMember(d => d.SourceDocuments, o => o.MapFrom(s => IntrastatJson.Strings(s.SourceDocuments)));
        _ = CreateMap<IntrastatTransmission, IntrastatTransmissionDto>();
        _ = CreateMap<IntrastatProductProfile, IntrastatProductProfileDto>()
            .ForMember(d => d.ProductName, o => o.Ignore());
    }
}
