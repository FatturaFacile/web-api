// <copyright file="WorkflowMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>The maps of the workflow module.</summary>
public sealed class WorkflowMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="WorkflowMappingProfile"/> class.</summary>
    public WorkflowMappingProfile()
    {
        _ = CreateMap<WorkflowDefinition, WorkflowDefinitionDto>()
            .ForMember(d => d.Configuration, o => o.MapFrom(s => WorkflowJson.Element(s.ConfigurationJson)))
            .ForMember(d => d.Nodes, o => o.Ignore())
            .ForMember(d => d.Transitions, o => o.Ignore());
        _ = CreateMap<WorkflowNode, WorkflowNodeDto>()
            .ForMember(d => d.UiMetadata, o => o.MapFrom(s => WorkflowJson.Element(s.UiMetadataJson)))
            .ForMember(d => d.Config, o => o.MapFrom(s => WorkflowJson.Element(s.ConfigJson)))
            .ForMember(d => d.PositionX, o => o.MapFrom(s => WorkflowJson.Number(s.UiMetadataJson, "position_x")))
            .ForMember(d => d.PositionY, o => o.MapFrom(s => WorkflowJson.Number(s.UiMetadataJson, "position_y")));
        _ = CreateMap<WorkflowTransition, WorkflowTransitionDto>()
            .ForMember(d => d.ConditionRules, o => o.MapFrom(s => WorkflowJson.Element(s.ConditionRulesJson)));
    }
}
