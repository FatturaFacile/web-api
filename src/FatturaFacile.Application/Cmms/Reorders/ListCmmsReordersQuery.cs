// <copyright file="ListCmmsReordersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Lists the reorder requests, newest first.</summary>
/// <param name="Grid">The page, sort and column filters.</param>
/// <param name="Status">The status.</param>
/// <param name="ProductId">The product.</param>
public sealed record ListCmmsReordersQuery(GridRequest Grid, string? Status, Guid? ProductId) : IRequest<GridResult<CmmsReorderRequestDto>>;
