// <copyright file="EmergencyContact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A person to call for an employee.</summary>
public sealed class EmergencyContact : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the relationship with the employee.</summary>
    public string? Relationship { get; set; }

    /// <summary>Gets or sets the protected phone number.</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected second phone number.</summary>
    public string? AlternatePhone { get; set; }

    /// <summary>Gets or sets the e-mail address.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the calling order, 1 first.</summary>
    public int Priority { get; set; } = 1;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
