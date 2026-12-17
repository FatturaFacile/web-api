// <copyright file="JobCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>A shop floor job card.</summary>
public sealed record JobCardDto
{
    /// <summary>Gets the job card.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ExecutionNumber { get; init; } = string.Empty;

    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the operation.</summary>
    public Guid ProductionOrderOperationId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Guid? MachineId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the good units.</summary>
    public decimal GoodUnits { get; init; }

    /// <summary>Gets the scrapped units.</summary>
    public decimal ScrapUnits { get; init; }

    /// <summary>Gets the downtime.</summary>
    public decimal DowntimeMinutes { get; init; }

    /// <summary>Gets the downtime reasons.</summary>
    public string? DowntimeReason { get; init; }

    /// <summary>Gets the confirmation.</summary>
    public Guid? ConfirmationId { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the completion.</summary>
    public DateTime? CompletedAt { get; init; }
}
