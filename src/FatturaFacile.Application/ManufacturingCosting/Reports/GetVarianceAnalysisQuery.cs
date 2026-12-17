// <copyright file="GetVarianceAnalysisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Reads the production variance analysis.</summary>
/// <param name="Filter">The filters.</param>
public sealed record GetVarianceAnalysisQuery(CostingReportFilter Filter) : IQuery<VarianceReport>;
