// <copyright file="ListKpiAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Lists the threshold rules and the latest breaches.</summary>
public sealed record ListKpiAlertsQuery : IRequest<KpiAlertsDto>;
