// <copyright file="ListTenantAccessRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Lists the access requests of the users that verified their e-mail address, oldest first.
/// </summary>
/// <param name="Status">The status to list ("pending" when absent).</param>
/// <param name="PerPage">The page size as sent (5 to 100), validated; the grid request carries the effective paging.</param>
/// <param name="Grid">The grid request (paging, sorting, filters).</param>
public sealed record ListTenantAccessRequestsQuery(string? Status, int? PerPage, GridRequest Grid) : IQuery<GridResult<TenantAccessRequestDto>>;
