// <copyright file="SubmitExpenseReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Sends an expense report for approval.</summary>
/// <param name="Id">The report.</param>
public sealed record SubmitExpenseReportCommand(Guid Id) : ICommand<ExpenseReportDto>;
