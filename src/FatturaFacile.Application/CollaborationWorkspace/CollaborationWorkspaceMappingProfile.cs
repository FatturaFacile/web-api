// <copyright file="CollaborationWorkspaceMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The maps of the workspace rows.</summary>
public sealed class CollaborationWorkspaceMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="CollaborationWorkspaceMappingProfile"/> class.</summary>
    public CollaborationWorkspaceMappingProfile()
    {
        _ = CreateMap<WorkspaceIntegration, WorkspaceIntegrationDto>()
            .ForMember(d => d.ExternalTenantOrWorkspaceId, o => o.MapFrom(s => s.ExternalWorkspaceId))
            .ForMember(d => d.HasCredentials, o => o.MapFrom(s => s.ProtectedTokens != null));
        _ = CreateMap<WorkspaceUserIdentity, WorkspaceIdentityDto>();
        _ = CreateMap<CalendarSyncBinding, CalendarBindingDto>();
        _ = CreateMap<ApprovalCardDelivery, ApprovalCardDeliveryDto>()
            .ForMember(d => d.RecipientName, o => o.Ignore());
    }
}
