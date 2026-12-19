// <copyright file="ListPrintTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the print templates of the company and the system templates, default first and then by name.</summary>
/// <param name="Filter">The filters.</param>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListPrintTemplatesQuery(PrintTemplateFilter Filter, GridRequest Grid) : IQuery<GridResult<PrintTemplateSummaryDto>>;
