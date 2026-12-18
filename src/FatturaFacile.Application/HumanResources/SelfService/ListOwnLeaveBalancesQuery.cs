// <copyright file="ListOwnLeaveBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Lists the own leave balances, latest year first.</summary>
/// <param name="Year">The year, or null for every year.</param>
public sealed record ListOwnLeaveBalancesQuery(int? Year) : IRequest<IReadOnlyList<LeaveBalanceDto>>;
