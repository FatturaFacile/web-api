// <copyright file="CreateWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Creates a maintenance work order.</summary>
public sealed record CreateWorkOrderCommand : ICommand<MaintenanceWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the plan.</summary>
    public Optional<Guid?> PlanId { get; init; }

    /// <summary>Gets the maintenance type.</summary>
    public Optional<string?> MaintenanceType { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the planned date.</summary>
    public Optional<DateOnly?> ScheduledDate { get; init; }

    /// <summary>Gets the technician.</summary>
    public Optional<Guid?> AssignedTechnicianId { get; init; }

    /// <summary>Gets the problem.</summary>
    public Optional<string?> ProblemDescription { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }
}
