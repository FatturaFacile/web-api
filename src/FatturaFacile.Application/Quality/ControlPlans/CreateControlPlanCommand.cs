// <copyright file="CreateControlPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Creates a control plan.</summary>
public sealed record CreateControlPlanCommand : ControlPlanFields, ICommand<ControlPlanDto>, ITransactionalRequest;
