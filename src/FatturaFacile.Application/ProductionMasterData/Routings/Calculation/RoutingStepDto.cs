// <copyright file="RoutingStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The times and costs of one step.</summary>
public sealed record RoutingStepDto
{
    /// <summary>Gets the operation.</summary>
    public Guid OperationId { get; init; }

    /// <summary>Gets the sequence.</summary>
    public int OperationSeq { get; init; }

    /// <summary>Gets the code.</summary>
    public string OperationCode { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string OperationType { get; init; } = string.Empty;

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the queue minutes.</summary>
    public decimal QueueMinutes { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public decimal SetupMinutes { get; init; }

    /// <summary>Gets the effective run minutes.</summary>
    public decimal RunMinutes { get; init; }

    /// <summary>Gets the post operation wait minutes.</summary>
    public decimal PostOperationWaitMinutes { get; init; }

    /// <summary>Gets the move minutes.</summary>
    public decimal MoveMinutes { get; init; }

    /// <summary>Gets the total minutes.</summary>
    public decimal DurationMinutes { get; init; }

    /// <summary>Gets the start from the first operation.</summary>
    public decimal StartOffsetMinutes { get; init; }

    /// <summary>Gets the end from the first operation.</summary>
    public decimal EndOffsetMinutes { get; init; }

    /// <summary>Gets a value indicating whether the next step overlaps this one.</summary>
    public bool OverlapApplied { get; init; }

    /// <summary>Gets the cost.</summary>
    public required RoutingCostDto Cost { get; init; }

    /// <summary>Gets the start instant.</summary>
    public DateTime? StartAt { get; init; }

    /// <summary>Gets the end instant.</summary>
    public DateTime? EndAt { get; init; }
}
