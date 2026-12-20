// <copyright file="ListPreservationAccessLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the access log of the preservation archive, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PackageId">Only the accesses to this package.</param>
/// <param name="Action">Only this action.</param>
public sealed record ListPreservationAccessLogsQuery(GridRequest Grid, Guid? PackageId, string? Action) : IRequest<GridResult<PreservationAccessLogDto>>;
