// <copyright file="ListCrmLeadsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Lists the leads.</summary>
/// <param name="Grid">The grid.</param>
/// <param name="Status">The status.</param>
/// <param name="Rating">The rating.</param>
/// <param name="Country">The country.</param>
/// <param name="Search">The search.</param>
/// <param name="AssignedUserId">The assigned user id.</param>
/// <param name="Source">The source.</param>
/// <param name="MinScore">The min score.</param>
/// <param name="Sort">The sort.</param>
public sealed record ListCrmLeadsQuery(GridRequest Grid, string? Status, string? Rating, string? Country, string? Search, Guid? AssignedUserId, string? Source, int? MinScore, string? Sort) : IQuery<GridResult<CrmLeadDto>>;
