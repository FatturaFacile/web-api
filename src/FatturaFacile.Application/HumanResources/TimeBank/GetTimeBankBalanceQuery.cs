// <copyright file="GetTimeBankBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Reads the balance of a time bank.</summary>
/// <param name="EmployeeId">The user; the own one when it is null.</param>
public sealed record GetTimeBankBalanceQuery(Guid? EmployeeId) : IRequest<TimeBankBalanceDto>;
