// <copyright file="ProjectManagementMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Resources;
using FatturaFacile.Application.ProjectManagement.Schedule;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>The maps of the projects module.</summary>
public sealed class ProjectManagementMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ProjectManagementMappingProfile"/> class.</summary>
    public ProjectManagementMappingProfile()
    {
        _ = CreateMap<PrjProject, ProjectDto>()
            .ForMember(d => d.NonWorkingDates, o => o.Ignore())
            .ForMember(d => d.Phases, o => o.Ignore())
            .ForMember(d => d.Milestones, o => o.Ignore());
        _ = CreateMap<PrjPhase, ProjectPhaseDto>();
        _ = CreateMap<PrjMilestone, ProjectMilestoneDto>();
        _ = CreateMap<PrjTask, TaskDto>()
            .ForMember(d => d.Assignments, o => o.Ignore())
            .ForMember(d => d.Dependencies, o => o.Ignore());
        _ = CreateMap<PrjTaskAssignment, TaskAssignmentDto>();
        _ = CreateMap<PrjTaskDependency, TaskDependencyDto>();
        _ = CreateMap<PrjWbsNode, WbsNodeDto>();
        _ = CreateMap<PrjWbsNode, GanttNodeDto>()
            .ForMember(d => d.Depth, o => o.Ignore())
            .ForMember(d => d.IsSummary, o => o.Ignore())
            .ForMember(d => d.Baseline, o => o.Ignore());
        _ = CreateMap<PrjWbsNode, KanbanItemDto>();
        _ = CreateMap<PrjWbsDependency, WbsDependencyDto>();
        _ = CreateMap<PrjResource, PersonResourceDto>();
    }
}
