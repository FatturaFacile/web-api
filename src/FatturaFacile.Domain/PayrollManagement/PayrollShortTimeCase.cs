// <copyright file="PayrollShortTimeCase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A short-time work case: the notice of a loss of work to the authorities, for a department or for the company.</summary>
public sealed class PayrollShortTimeCase : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind (see <see cref="PayrollShortTimeCaseKinds"/>).</summary>
    public string Kind { get; set; } = PayrollShortTimeCaseKinds.Economic;

    /// <summary>Gets or sets the department concerned, none for the whole company.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the cause of the loss of work.</summary>
    public string Cause { get; set; } = string.Empty;

    /// <summary>Gets or sets the day the authorities were notified.</summary>
    public DateOnly? NotifiedOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the case is urgent.</summary>
    public bool IsUrgent { get; set; }

    /// <summary>Gets or sets the first day of the short-time work.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day of the short-time work.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the reference the authorities gave to the case.</summary>
    public string? AuthorityReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
