// <copyright file="UpdateMaintenancePlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Changes a maintenance plan.</summary>
public sealed record UpdateMaintenancePlanCommand : PlanFields, ICommand<MaintenancePlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }
}
