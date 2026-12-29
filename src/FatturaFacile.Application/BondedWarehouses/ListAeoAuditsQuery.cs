// <copyright file="ListAeoAuditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The AEO audit log, newest first.
/// </summary>
/// <param name="AuthorizationId">Authorization filter.</param>
/// <param name="AuditType">Audit type filter.</param>
/// <param name="DiscrepancyStatus">Status filter.</param>
/// <param name="DateFrom">First day included.</param>
/// <param name="DateTo">Last day included.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListAeoAuditsQuery(
    Guid? AuthorizationId,
    string? AuditType,
    string? DiscrepancyStatus,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int Page,
    int PerPage) : IRequest<GridPagedResult<AeoAuditDto>>;
