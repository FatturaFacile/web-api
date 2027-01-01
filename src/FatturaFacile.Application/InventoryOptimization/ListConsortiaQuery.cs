// <copyright file="ListConsortiaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list consortia query.</summary>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListConsortiaQuery(int? Page, int? PerPage) : IRequest<GridPagedResult<ConsortiumDto>>;
