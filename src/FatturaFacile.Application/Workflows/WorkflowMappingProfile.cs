// <copyright file="WorkflowMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Workflows.Calendars;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Escalations;
using FatturaFacile.Application.Workflows.Matrices;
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
        _ = CreateMap<WorkflowApprovalMatrix, WorkflowMatrixDto>()
            .ForMember(d => d.FallbackApprover, o => o.MapFrom((s, _) => Fallback(s)))
            .ForMember(d => d.Conditions, o => o.MapFrom((s, _) => Read<WorkflowMatrixCondition>(s.ConditionsJson)))
            .ForMember(d => d.Tiers, o => o.MapFrom((s, _) => Read<WorkflowMatrixTier>(s.TiersJson)));
        _ = CreateMap<WorkflowDelegation, WorkflowDelegationDto>()
            .ForMember(d => d.DocumentTypes, o => o.MapFrom((s, _) => Read<string>(s.DocumentTypesJson)))
            .ForMember(d => d.State, o => o.MapFrom(s => s.IsActive ? "active" : "expired"))
            .ForMember(d => d.DelegatorUserName, o => o.Ignore())
            .ForMember(d => d.DelegateUserName, o => o.Ignore());
        _ = CreateMap<WorkflowEscalationRule, WorkflowEscalationRuleDto>();
        _ = CreateMap<WorkflowBusinessCalendar, WorkflowCalendarDto>()
            .ForMember(d => d.WorkHoursStart, o => o.MapFrom(s => s.WorkHoursStart.ToString(WorkflowCalendarRules.TimeFormat, CultureInfo.InvariantCulture)))
            .ForMember(d => d.WorkHoursEnd, o => o.MapFrom(s => s.WorkHoursEnd.ToString(WorkflowCalendarRules.TimeFormat, CultureInfo.InvariantCulture)))
            .ForMember(d => d.HolidaysCount, o => o.Ignore());
        _ = CreateMap<WorkflowCalendarHoliday, WorkflowHolidayDto>();
    }

    private static List<T> Read<T>(string json) => JsonSerializer.Deserialize<List<T>>(json) ?? [];

    private static WorkflowMatrixFallback? Fallback(WorkflowApprovalMatrix matrix) =>
        matrix.FallbackApproverType is { } type && matrix.FallbackApproverValue is { } value ? new WorkflowMatrixFallback(type, value) : null;
}
