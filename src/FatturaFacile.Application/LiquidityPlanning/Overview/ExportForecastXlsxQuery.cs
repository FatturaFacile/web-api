// <copyright file="ExportForecastXlsxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Exports the forecast and simulation data as an Excel workbook.</summary>
public sealed record ExportForecastXlsxQuery : OverviewFields, IQuery<LiquidityFileDto>;
