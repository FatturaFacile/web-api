// <copyright file="ProjectAuditListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>The grid columns of the audit trail.</summary>
public static class ProjectAuditListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrjAuditEntry> Columns { get; } = new GridColumnMap<PrjAuditEntry>()
        .Add("event_type", x => x.EventType)
        .Add("description", x => x.Description)
        .Add("actor_user_id", x => x.ActorUserId)
        .Add("created_at", x => x.CreatedAt);
}
