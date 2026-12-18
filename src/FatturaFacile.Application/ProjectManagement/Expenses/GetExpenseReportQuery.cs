// <copyright file="GetExpenseReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Reads an expense report.</summary>
/// <param name="Id">The report.</param>
public sealed record GetExpenseReportQuery(Guid Id) : IQuery<ExpenseReportDto>;
