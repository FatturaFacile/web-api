// <copyright file="ListToolDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Tools;

/// <summary>Lists the drafts of the current user for a tool, the most recent first.</summary>
/// <param name="Tool">The tool.</param>
/// <param name="Grid">Paging, sorting and filters.</param>
public sealed record ListToolDocumentsQuery(string Tool, GridRequest Grid) : IRequest<GridResult<ToolDocumentSummaryDto>>;
