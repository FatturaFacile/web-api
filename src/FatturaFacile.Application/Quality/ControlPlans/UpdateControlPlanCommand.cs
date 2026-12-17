// <copyright file="UpdateControlPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Changes a control plan.</summary>
public sealed record UpdateControlPlanCommand : ControlPlanFields, ICommand<ControlPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public required Guid Id { get; init; }
}
