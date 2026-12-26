// <copyright file="RefreshKpiCubesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Asks for the figures of the company to be rebuilt.</summary>
public sealed record RefreshKpiCubesCommand : IRequest<KpiCubeRefreshDto>;
