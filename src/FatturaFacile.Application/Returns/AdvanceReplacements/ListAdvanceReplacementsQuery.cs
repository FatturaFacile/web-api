// <copyright file="ListAdvanceReplacementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Lists the advance replacements, the latest shipment first ("GET /api/v1/returns/advance-replacements").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the replacements in this status.</param>
public sealed record ListAdvanceReplacementsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<AdvanceReplacementDto>>;
