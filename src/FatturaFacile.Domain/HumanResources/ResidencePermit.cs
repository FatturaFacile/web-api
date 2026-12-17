// <copyright file="ResidencePermit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A residence and work permit of an employee who is not an EU, EEA or Swiss citizen.</summary>
public sealed class ResidencePermit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the kind of permit.</summary>
    public string PermitType { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected permit number.</summary>
    public string? PermitNumber { get; set; }

    /// <summary>Gets or sets the day of issue.</summary>
    public DateOnly? IssuedOn { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the renewal was requested.</summary>
    public bool RenewalRequested { get; set; }

    /// <summary>Gets or sets the day the renewal was requested.</summary>
    public DateOnly? RenewalRequestedOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
