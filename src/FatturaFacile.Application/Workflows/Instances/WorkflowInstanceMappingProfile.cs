// <copyright file="WorkflowInstanceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Mappings of the instances, steps, decisions and audit entries; names and labels are added by the presenter.</summary>
public sealed class WorkflowInstanceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="WorkflowInstanceMappingProfile"/> class.</summary>
    public WorkflowInstanceMappingProfile()
    {
        _ = CreateMap<WorkflowInstance, WorkflowInstanceDto>()
            .ForMember(d => d.ContextSnapshot, o => o.MapFrom(s => WorkflowJson.Element(s.ContextSnapshotJson)))
            .ForMember(d => d.Context, o => o.MapFrom(s => WorkflowJson.Element(s.ContextSnapshotJson)))
            .ForMember(d => d.CreatedBy, o => o.MapFrom(s => s.InitiatorUserId))
            .ForMember(d => d.InitiatorId, o => o.MapFrom(s => s.InitiatorUserId))
            .ForMember(d => d.LockedFiscalDocument, o => o.MapFrom(_ => false))
            .ForMember(d => d.WorkflowCode, o => o.Ignore())
            .ForMember(d => d.WorkflowName, o => o.Ignore())
            .ForMember(d => d.ApprovableLabel, o => o.Ignore())
            .ForMember(d => d.CurrentStepId, o => o.Ignore())
            .ForMember(d => d.InitiatorName, o => o.Ignore())
            .ForMember(d => d.Definition, o => o.Ignore())
            .ForMember(d => d.Steps, o => o.Ignore());
        _ = CreateMap<WorkflowInstanceStep, WorkflowInstanceStepDto>()
            .ForMember(d => d.NodeId, o => o.MapFrom(s => s.WorkflowNodeId))
            .ForMember(d => d.AssignedToUserId, o => o.MapFrom(s => s.AssignedUserId))
            .ForMember(d => d.AssignedToRole, o => o.MapFrom(s => s.AssignedRole))
            .ForMember(d => d.StepIndex, o => o.MapFrom(s => s.TierLevel))
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Decisions, o => o.Ignore());
        _ = CreateMap<WorkflowApprovalDecision, WorkflowDecisionDto>()
            .ForMember(d => d.StepId, o => o.MapFrom(s => s.WorkflowInstanceStepId))
            .ForMember(d => d.UserName, o => o.Ignore());
        _ = CreateMap<WorkflowAuditEntry, WorkflowAuditEntryDto>()
            .ForMember(d => d.EventPayload, o => o.MapFrom(s => WorkflowJson.Element(s.EventPayloadJson)))
            .ForMember(d => d.Payload, o => o.MapFrom(s => WorkflowJson.Element(s.EventPayloadJson)))
            .ForMember(d => d.ActorId, o => o.MapFrom(s => s.ActorUserId))
            .ForMember(d => d.Hash, o => o.MapFrom(s => s.HmacSignature))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.OccurredAt))
            .ForMember(d => d.ActorName, o => o.Ignore());
    }
}
