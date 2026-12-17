// <copyright file="GetWipValuationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Reads the statutory WIP valuation schedule.</summary>
/// <param name="Filter">The filters.</param>
public sealed record GetWipValuationQuery(CostingReportFilter Filter) : IQuery<WipSchedule>;
