// <copyright file="ListConsortiumRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortium runs query.</summary>
/// <param name="ConsortiumId">The consortium id.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListConsortiumRunsQuery(Guid ConsortiumId, int? Page, int? PerPage) : IRequest<GridPagedResult<ConsortiumRunDto>>;
