// <copyright file="GetControlPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Shows a control plan.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetControlPlanQuery(Guid Id) : IRequest<ControlPlanDto>;
