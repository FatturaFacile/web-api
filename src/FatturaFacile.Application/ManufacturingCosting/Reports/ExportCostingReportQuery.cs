// <copyright file="ExportCostingReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Exports the variance analysis or the WIP schedule.</summary>
/// <param name="Filter">The filters.</param>
/// <param name="Dataset">variance (default) or wip.</param>
/// <param name="Format">csv (default), xlsx, pdf or json.</param>
/// <param name="Labels">The translated column headings and titles.</param>
public sealed record ExportCostingReportQuery(CostingReportFilter Filter, string? Dataset, string? Format, IReadOnlyDictionary<string, string> Labels) : IQuery<CostingReportFile>;
