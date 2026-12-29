// <copyright file="GetFundBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>The balances of the funds.</summary>
/// <param name="Year">The year to close at; all time when null.</param>
public sealed record GetFundBalancesQuery(int? Year) : IRequest<FundBalancesDto>;
