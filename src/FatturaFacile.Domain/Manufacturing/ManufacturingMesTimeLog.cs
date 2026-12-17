// <copyright file="ManufacturingMesTimeLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A time interval of a MES phase: setup, run or suspension.</summary>
public sealed class ManufacturingMesTimeLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid PhaseId { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets what the time was spent on.</summary>
    public MesTimeCategory Category { get; set; }

    /// <summary>Gets or sets a value indicating whether an operator attends the time.</summary>
    public bool MachineAttended { get; set; }

    /// <summary>Gets or sets why the phase was suspended.</summary>
    public MesSuspensionReason? SuspensionReason { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the end, or nothing while the interval is open.</summary>
    public DateTime? EndedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
