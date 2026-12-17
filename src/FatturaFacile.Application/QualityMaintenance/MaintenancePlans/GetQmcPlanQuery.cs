// <copyright file="GetQmcPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Reads a maintenance plan.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetQmcPlanQuery(Guid Id) : IRequest<QmcMaintenancePlanDto>;
