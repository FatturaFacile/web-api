// <copyright file="GovernanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>Maps the governance records; names, ratings and lateness are added by the presenters.</summary>
public sealed class GovernanceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="GovernanceMappingProfile"/> class.</summary>
    public GovernanceMappingProfile()
    {
        _ = CreateMap<GovRisk, GovRiskDto>()
            .ForMember(d => d.InherentRating, o => o.MapFrom((s, _) => GovRiskRating.Of(s.InherentScore)))
            .ForMember(d => d.ResidualRating, o => o.MapFrom((s, _) => s.ResidualScore is { } score ? GovRiskRating.Of(score) : null))
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.IsReviewOverdue, o => o.Ignore())
            .ForMember(d => d.Controls, o => o.Ignore());
        _ = CreateMap<GovControl, GovControlDto>()
            .ForMember(d => d.Owner, o => o.Ignore())
            .ForMember(d => d.IsTestOverdue, o => o.Ignore())
            .ForMember(d => d.RiskIds, o => o.Ignore());
        _ = CreateMap<GovControlTestRun, GovControlTestDto>()
            .ForMember(d => d.Tester, o => o.Ignore())
            .ForMember(d => d.EvidenceDocumentIds, o => o.MapFrom((s, _) => (IReadOnlyList<Guid>)[.. s.EvidenceDocumentIds]));
    }
}
