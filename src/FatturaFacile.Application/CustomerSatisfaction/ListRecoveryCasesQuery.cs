// <copyright file="ListRecoveryCasesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The recovery queue, most urgent SLA first.
/// </summary>
/// <param name="Status">Status filter.</param>
/// <param name="OpenOnly">Only the cases not yet resolved or closed.</param>
/// <param name="Priority">Priority filter.</param>
/// <param name="CustomerId">Customer filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListRecoveryCasesQuery(string? Status, bool OpenOnly, string? Priority, Guid? CustomerId, int Page, int PerPage)
    : IRequest<GridPagedResult<RecoveryCaseDto>>;
