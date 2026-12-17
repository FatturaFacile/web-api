// <copyright file="NewControlPlanVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Copies a plan into its next version and deactivates the previous ones.</summary>
/// <param name="Id">The plan.</param>
public sealed record NewControlPlanVersionCommand(Guid Id) : ICommand<ControlPlanDto>, ITransactionalRequest;
