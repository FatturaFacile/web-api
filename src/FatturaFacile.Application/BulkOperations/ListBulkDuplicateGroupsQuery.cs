// <copyright file="ListBulkDuplicateGroupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Lists the duplicate groups of a key.</summary>
/// <param name="Entity">The entity key.</param>
/// <param name="Key">The duplicate key.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListBulkDuplicateGroupsQuery(string? Entity, string? Key, int Page, int PerPage) : IRequest<GridPagedResult<BulkDuplicateGroupDto>>;
