// <copyright file="GetPlanLimitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads the limits of the tenant.</summary>
public sealed record GetPlanLimitsQuery : IRequest<PlanLimitsDto>;
