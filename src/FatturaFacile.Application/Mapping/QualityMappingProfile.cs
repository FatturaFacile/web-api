// <copyright file="QualityMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the quality module.</summary>
public sealed class QualityMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="QualityMappingProfile"/> class.</summary>
    public QualityMappingProfile()
    {
        _ = CreateMap<QualityNonconformity, NonconformityDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.CapaActions, o => o.Ignore())
            .ForMember(d => d.Events, o => o.Ignore())
            .ForMember(d => d.RcaAnalyses, o => o.Ignore());
        _ = CreateMap<QualityRootCauseAnalysis, RcaAnalysisDto>()
            .ForMember(d => d.Content, o => o.Ignore());
        _ = CreateMap<QualityCapaAction, CapaActionDto>()
            .ForMember(d => d.IsOverdue, o => o.Ignore())
            .ForMember(d => d.IsVerificationOverdue, o => o.Ignore());
        _ = CreateMap<QualityNonconformityEvent, NonconformityEventDto>()
            .ForMember(d => d.Payload, o => o.Ignore());
    }
}
