// <copyright file="UpdateQmcPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Changes a maintenance plan.</summary>
public sealed record UpdateQmcPlanCommand : QmcPlanFields, ICommand<QmcMaintenancePlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }
}
