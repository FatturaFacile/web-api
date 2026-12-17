// <copyright file="ListAuditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Lists the audits by planned date, the latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="AuditType">The type filter.</param>
public sealed record ListAuditsQuery(GridRequest Grid, string? Status, string? AuditType) : IRequest<GridResult<AuditDto>>;
