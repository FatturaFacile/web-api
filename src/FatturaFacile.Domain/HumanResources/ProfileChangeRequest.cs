// <copyright file="ProfileChangeRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A change to their own record asked by an employee.</summary>
public sealed class ProfileChangeRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets who asked.</summary>
    public Guid? RequestedByUserId { get; set; }

    /// <summary>Gets or sets the group of fields.</summary>
    public string FieldGroup { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected proposed values.</summary>
    public string ProposedPayload { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ProfileChangeStatuses.Pending;

    /// <summary>Gets or sets who reviewed.</summary>
    public Guid? ReviewedByUserId { get; set; }

    /// <summary>Gets or sets when it was reviewed.</summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
