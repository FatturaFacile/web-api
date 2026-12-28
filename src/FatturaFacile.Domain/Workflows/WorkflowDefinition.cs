// <copyright file="WorkflowDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Workflows;

/// <summary>A version of a workflow: a draft that can be edited or a published, frozen graph.</summary>
public sealed class WorkflowDefinition : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the business code, shared by the versions of one workflow.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the kind of document the workflow approves.</summary>
    public string TargetEntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the code, starting at 1.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets or sets the state, one of <see cref="WorkflowDefinitionStatuses"/>.</summary>
    public string Status { get; set; } = WorkflowDefinitionStatuses.Draft;

    /// <summary>Gets or sets a value indicating whether the engine starts this version.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the free configuration, as JSON.</summary>
    public string ConfigurationJson { get; set; } = "{}";

    /// <summary>Gets or sets when the definition was published.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
