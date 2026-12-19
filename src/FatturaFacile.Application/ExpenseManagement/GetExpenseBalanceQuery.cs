// <copyright file="GetExpenseBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Reads what an employee has open in expense management.</summary>
/// <param name="EmployeeId">The employee; a manager may ask for another one, anybody else always gets the own balance.</param>
public sealed record GetExpenseBalanceQuery(Guid? EmployeeId) : IQuery<ExpenseBalanceDto>;
