// <copyright file="MarkExpenseReportPaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Records that the reimbursable amount of an approved report was paid.</summary>
/// <param name="Id">The report.</param>
public sealed record MarkExpenseReportPaidCommand(Guid Id) : ICommand<ExpenseReportDto>;
