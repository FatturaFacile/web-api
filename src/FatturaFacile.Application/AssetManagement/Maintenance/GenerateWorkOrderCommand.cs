// <copyright file="GenerateWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Opens the work order of a plan.</summary>
public sealed record GenerateWorkOrderCommand : ICommand<MaintenanceWorkOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; init; }

    /// <summary>Gets the planned date; the next due date of the plan when not given.</summary>
    public Optional<DateOnly?> ScheduledDate { get; init; }
}
