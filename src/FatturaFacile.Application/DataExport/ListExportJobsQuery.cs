// <copyright file="ListExportJobsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the export history, newest first.</summary>
/// <param name="Grid">The paging, sorting and filtering.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Dataset">The dataset filter.</param>
public sealed record ListExportJobsQuery(GridRequest Grid, string? Status, string? Dataset) : IRequest<GridResult<ExportJobDto>>;
