// <copyright file="ListNightWorkBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Lists the night work compensation banks of a calendar year.</summary>
/// <param name="Year">The year; the current one when it is null.</param>
/// <param name="UserId">The user: their balance is evaluated from the recorded working time first. Without it the stored balances are listed.</param>
public sealed record ListNightWorkBalancesQuery(int? Year, Guid? UserId) : IRequest<IReadOnlyList<NightWorkBalanceDto>>;
