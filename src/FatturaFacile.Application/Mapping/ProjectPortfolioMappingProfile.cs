// <copyright file="ProjectPortfolioMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the project portfolio.</summary>
public sealed class ProjectPortfolioMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProjectPortfolioMappingProfile"/> class.</summary>
    public ProjectPortfolioMappingProfile()
    {
        _ = CreateMap<PflProject, PflProjectDto>()
            .ForMember(d => d.ProjectManagerId, o => o.MapFrom(s => s.ProjectManagerUserId));
        _ = CreateMap<PflWbsNode, PflWbsNodeDto>();
        _ = CreateMap<PflDependency, PflDependencyDto>();
        _ = CreateMap<PflBaseline, PflBaselineDto>()
            .ForMember(d => d.SnapshotJson, o => o.MapFrom((source, _) => Element(source.Snapshot)));
    }

    private static JsonElement Element(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
