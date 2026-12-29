// <copyright file="ListFundsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Lists the funds by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListFundsQuery(GridRequest Grid) : IRequest<GridResult<FundDto>>;
