// <copyright file="DossierHistoryEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>One entry of the history of an employee dossier.</summary>
public sealed class DossierHistoryEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the contract opened by the change.</summary>
    public Guid? ContractId { get; set; }

    /// <summary>Gets or sets the kind of change.</summary>
    public string ChangeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the date the change applies from.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets when the change was recorded.</summary>
    public DateTime RecordedAt { get; set; }

    /// <summary>Gets or sets who recorded the change.</summary>
    public Guid? RecordedByUserId { get; set; }

    /// <summary>Gets or sets the protected snapshot before the change.</summary>
    public string? PreviousSnapshot { get; set; }

    /// <summary>Gets or sets the protected snapshot after the change.</summary>
    public string? NewSnapshot { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
