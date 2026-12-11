// <copyright file="AdvanceRepairOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Moves a repair to the next status and records its notes (the legacy "RepairOrderController::advance").
/// </summary>
/// <param name="Id">The repair.</param>
public sealed record AdvanceRepairOrderCommand(Guid Id) : ICommand<RepairOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the new status (required).
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets the diagnosis; it stays as it is when missing.
    /// </summary>
    public Optional<string?> Diagnosis { get; init; }

    /// <summary>
    /// Gets the resolution; it stays as it is when missing.
    /// </summary>
    public Optional<string?> Resolution { get; init; }

    /// <summary>
    /// Gets the labour amount; it stays as it is when missing.
    /// </summary>
    public Optional<decimal?> LabourAmount { get; init; }
}
