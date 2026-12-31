// <copyright file="ListDeadlinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Deadlines by due date.
/// </summary>
/// <param name="UrgencyLevel">Traffic light filter.</param>
/// <param name="Status">Status filter.</param>
/// <param name="MessageId">Message filter.</param>
/// <param name="DueFrom">First due day.</param>
/// <param name="DueTo">Last due day.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListDeadlinesQuery(
    string? UrgencyLevel,
    string? Status,
    string? MessageId,
    string? DueFrom,
    string? DueTo,
    int Page,
    int PerPage) : IRequest<GridPagedResult<DeadlineDto>>;
