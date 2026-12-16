// <copyright file="GetReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Gets the board and bank report (EBA aligned).</summary>
public sealed record GetReportQuery : OverviewFields, IQuery<ReportDto>;
