// <copyright file="ListAccessLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Lists the access log.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="AreaId">Only this area.</param>
/// <param name="MemberId">Only this member.</param>
/// <param name="Decision">Only this decision.</param>
public sealed record ListAccessLogsQuery(GridRequest Grid, Guid? AreaId, Guid? MemberId, string? Decision) : IRequest<GridResult<AccessLogDto>>;
