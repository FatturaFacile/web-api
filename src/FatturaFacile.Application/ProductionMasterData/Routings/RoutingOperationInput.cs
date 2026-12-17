// <copyright file="RoutingOperationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>An operation of a routing form.</summary>
public sealed record RoutingOperationInput
{
    /// <summary>Gets the position.</summary>
    public Optional<int?> Sequence { get; init; }

    /// <summary>Gets the operation code.</summary>
    public Optional<string?> OperationCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the work center.</summary>
    public Optional<Guid?> WorkCenterId { get; init; }

    /// <summary>Gets the kind of operation.</summary>
    public Optional<string?> OperationType { get; init; }

    /// <summary>Gets whether the operation is subcontracted, when no kind is sent.</summary>
    public Optional<bool?> IsSubcontracted { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public Optional<decimal?> SetupTimeMinutes { get; init; }

    /// <summary>Gets the run minutes per unit.</summary>
    public Optional<decimal?> RunTimeMinutesPerUnit { get; init; }

    /// <summary>Gets the labor minutes per unit.</summary>
    public Optional<decimal?> LaborTimeMinutesPerUnit { get; init; }

    /// <summary>Gets the queue minutes.</summary>
    public Optional<decimal?> QueueTimeMinutes { get; init; }

    /// <summary>Gets the wait minutes.</summary>
    public Optional<decimal?> WaitTimeMinutes { get; init; }

    /// <summary>Gets the teardown minutes.</summary>
    public Optional<decimal?> TeardownTimeMinutes { get; init; }

    /// <summary>Gets the post operation wait minutes.</summary>
    public Optional<decimal?> PostOperationWaitMinutes { get; init; }

    /// <summary>Gets the move minutes.</summary>
    public Optional<decimal?> MoveTimeMinutes { get; init; }

    /// <summary>Gets the overlap transfer batch.</summary>
    public Optional<decimal?> OverlapTransferBatchQty { get; init; }

    /// <summary>Gets the number of operators.</summary>
    public Optional<int?> RequiredOperators { get; init; }

    /// <summary>Gets the alternate work centers.</summary>
    public Optional<IReadOnlyList<string>?> AlternateWorkCenterIds { get; init; }

    /// <summary>Gets the subcontractor.</summary>
    public Optional<Guid?> SubcontractorContactId { get; init; }

    /// <summary>Gets the subcontract cost per unit.</summary>
    public Optional<decimal?> SubcontractUnitCost { get; init; }

    /// <summary>Gets the machine, not available yet.</summary>
    public Optional<Guid?> MachineCenterId { get; init; }

    /// <summary>Gets the quality plan, not available yet.</summary>
    public Optional<Guid?> QualityPlanId { get; init; }

    /// <summary>Gets the quality control point, not available yet.</summary>
    public Optional<Guid?> LinkedQualityControlPointId { get; init; }

    /// <summary>Gets the work instruction document, not available yet.</summary>
    public Optional<Guid?> WorkInstructionDocId { get; init; }

    /// <summary>Gets the consumed bill of materials lines.</summary>
    public Optional<IReadOnlyList<RoutingComponentInput>?> BomComponents { get; init; }
}
