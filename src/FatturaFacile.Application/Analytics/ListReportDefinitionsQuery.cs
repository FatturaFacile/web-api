// <copyright file="ListReportDefinitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Own and shared saved reports.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListReportDefinitionsQuery(GridRequest Grid) : IQuery<GridResult<ReportDefinitionDto>>;
