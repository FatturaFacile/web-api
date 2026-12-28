// <copyright file="ListRetailSyncConflictsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the sync conflicts, open ones first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRetailSyncConflictsQuery(GridRequest Grid) : IRequest<GridResult<RetailSyncConflictDto>>;
