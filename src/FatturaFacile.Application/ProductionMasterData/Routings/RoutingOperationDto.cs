// <copyright file="RoutingOperationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>An operation of a routing.</summary>
public sealed record RoutingOperationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the code.</summary>
    public string OperationCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the preferred machine.</summary>
    public Guid? MachineCenterId { get; init; }

    /// <summary>Gets the kind of operation.</summary>
    public string OperationType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the operation is subcontracted.</summary>
    public bool IsSubcontracted { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public decimal SetupTimeMinutes { get; init; }

    /// <summary>Gets the run minutes per unit.</summary>
    public decimal RunTimeMinutesPerUnit { get; init; }

    /// <summary>Gets the labor minutes per unit.</summary>
    public decimal LaborTimeMinutesPerUnit { get; init; }

    /// <summary>Gets the queue minutes.</summary>
    public decimal QueueTimeMinutes { get; init; }

    /// <summary>Gets the wait minutes.</summary>
    public decimal WaitTimeMinutes { get; init; }

    /// <summary>Gets the teardown minutes.</summary>
    public decimal TeardownTimeMinutes { get; init; }

    /// <summary>Gets the post operation wait minutes.</summary>
    public decimal PostOperationWaitMinutes { get; init; }

    /// <summary>Gets the move minutes.</summary>
    public decimal MoveTimeMinutes { get; init; }

    /// <summary>Gets the overlap transfer batch.</summary>
    public decimal? OverlapTransferBatchQty { get; init; }

    /// <summary>Gets the number of operators.</summary>
    public int RequiredOperators { get; init; }

    /// <summary>Gets the alternate work centers.</summary>
    public IReadOnlyList<Guid> AlternateWorkCenterIds { get; init; } = [];

    /// <summary>Gets the subcontractor.</summary>
    public Guid? SubcontractorContactId { get; init; }

    /// <summary>Gets the subcontract cost per unit.</summary>
    public decimal SubcontractUnitCost { get; init; }

    /// <summary>Gets the consumed bill of materials lines.</summary>
    public IReadOnlyList<RoutingStepComponentDto> BomComponents { get; init; } = [];
}
