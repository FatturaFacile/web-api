// <copyright file="GetCmmsDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the maintenance KPI dashboard.</summary>
/// <param name="Scope">The period and asset.</param>
public sealed record GetCmmsDashboardQuery(CmmsReportScope Scope) : IRequest<CmmsDashboardDto>;
