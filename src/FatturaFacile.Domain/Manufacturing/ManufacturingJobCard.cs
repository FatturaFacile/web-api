// <copyright file="ManufacturingJobCard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A shop floor job card on a production order operation.</summary>
public sealed class ManufacturingJobCard : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The job card is being worked.</summary>
    public const string Active = "active";

    /// <summary>The job card is completed.</summary>
    public const string Completed = "completed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the job card number.</summary>
    public string ExecutionNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the operation of the order.</summary>
    public Guid ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid WorkCenterId { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid? MachineId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Active;

    /// <summary>Gets or sets the good units.</summary>
    public decimal GoodUnits { get; set; }

    /// <summary>Gets or sets the scrapped units.</summary>
    public decimal ScrapUnits { get; set; }

    /// <summary>Gets or sets the downtime reported.</summary>
    public decimal DowntimeMinutes { get; set; }

    /// <summary>Gets or sets the reasons of the downtime, one per line.</summary>
    public string? DowntimeReason { get; set; }

    /// <summary>Gets or sets the operation confirmation posted on completion.</summary>
    public Guid? ConfirmationId { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the completion.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
