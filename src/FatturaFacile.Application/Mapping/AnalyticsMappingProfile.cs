// <copyright file="AnalyticsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps saved analytics reports.</summary>
public sealed class AnalyticsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="AnalyticsMappingProfile"/> class.</summary>
    public AnalyticsMappingProfile()
    {
        _ = CreateMap<ReportDefinition, ReportDefinitionDto>()
            .ForMember(d => d.Kpis, o => o.MapFrom((s, _) => ReportKpis.Read(s.KpisJson)))
            .ForMember(d => d.IsOwner, o => o.Ignore());
    }
}
