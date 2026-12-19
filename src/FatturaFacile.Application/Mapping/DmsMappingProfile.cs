// <copyright file="DmsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the document manager entities.</summary>
public sealed class DmsMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DmsMappingProfile"/> class.</summary>
    public DmsMappingProfile()
    {
        _ = CreateMap<DmsApprovalTemplateStep, DmsApprovalStepDto>();
        _ = CreateMap<DmsApprovalDecision, DmsApprovalDecisionDto>();
        _ = CreateMap<DmsApprovalTemplate, DmsApprovalTemplateDto>()
            .ForMember(d => d.Steps, o => o.Ignore());
        _ = CreateMap<DmsApprovalRequest, DmsApprovalRequestDto>()
            .ForMember(d => d.DocumentTitle, o => o.Ignore())
            .ForMember(d => d.CurrentStepDetail, o => o.Ignore())
            .ForMember(d => d.Decisions, o => o.Ignore());
    }
}
