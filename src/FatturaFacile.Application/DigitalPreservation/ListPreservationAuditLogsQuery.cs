// <copyright file="ListPreservationAuditLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the access log of the preservation archive, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Action">Only this action.</param>
/// <param name="BatchId">Only the accesses to this batch.</param>
public sealed record ListPreservationAuditLogsQuery(GridRequest Grid, string? Action, Guid? BatchId) : IRequest<GridResult<PreservationAccessLogDto>>;
