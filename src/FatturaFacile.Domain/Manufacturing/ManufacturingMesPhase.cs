// <copyright file="ManufacturingMesPhase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The MES phase of one production order operation, worked from the operator board.</summary>
public sealed class ManufacturingMesPhase : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the operation of the order.</summary>
    public Guid ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid? MachineId { get; set; }

    /// <summary>Gets or sets the operator who holds the phase.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the lifecycle status.</summary>
    public MesPhaseStatus Status { get; set; }

    /// <summary>Gets or sets the status a suspended phase resumes to.</summary>
    public MesPhaseStatus? ResumeTo { get; set; }

    /// <summary>Gets or sets whether the operator attends the running machine.</summary>
    public MesMachineMode MachineMode { get; set; }

    /// <summary>Gets or sets the version, raised by every command.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the instant the operation was taken over.</summary>
    public DateTime TakenOverAt { get; set; }

    /// <summary>Gets or sets the instant the phase was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets the operation confirmation posted on closing.</summary>
    public Guid? ConfirmationId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
