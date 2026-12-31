// <copyright file="ListFundMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Lists the movements of a fund, newest first.</summary>
/// <param name="FundId">The fund.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListFundMovementsQuery(Guid FundId, GridRequest Grid) : IRequest<GridResult<FundMovementDto>>;
