// <copyright file="RemoteWorkLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A day, or part of a day, worked remotely.</summary>
public sealed class RemoteWorkLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the day.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the part of the day.</summary>
    public decimal DayFraction { get; set; } = 1m;

    /// <summary>Gets or sets where the entry comes from.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
