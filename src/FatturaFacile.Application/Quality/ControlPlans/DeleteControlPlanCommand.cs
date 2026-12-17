// <copyright file="DeleteControlPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Deletes a control plan that no inspection used.</summary>
/// <param name="Id">The plan.</param>
public sealed record DeleteControlPlanCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
