// <copyright file="WorkflowDefinitionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>The grid columns of the definitions.</summary>
public static class WorkflowDefinitionListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<WorkflowDefinition> Columns { get; } = new GridColumnMap<WorkflowDefinition>()
        .Add("id", d => d.Id)
        .Add("code", d => d.Code)
        .Add("name", d => d.Name)
        .Add("target_entity_type", d => d.TargetEntityType)
        .Add("version", d => d.Version)
        .Add("status", d => d.Status)
        .Add("is_active", d => d.IsActive)
        .Add("activity", d => d.IsActive ? "active" : "inactive")
        .Add("published_at", d => d.PublishedAt)
        .Add("created_at", d => d.CreatedAt);
}
