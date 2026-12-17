// <copyright file="ListComplaintsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Lists complaints, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Severity">The severity filter.</param>
/// <param name="OwnerId">The owner filter.</param>
/// <param name="OpenOnly">Whether only received, investigating and replied complaints are listed.</param>
public sealed record ListComplaintsQuery(GridRequest Grid, string? Status, string? Severity, Guid? OwnerId, bool OpenOnly) : IRequest<GridResult<ComplaintDto>>;
