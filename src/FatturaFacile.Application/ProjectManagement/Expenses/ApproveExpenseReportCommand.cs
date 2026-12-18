// <copyright file="ApproveExpenseReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Approves a submitted expense report: books its lines on their projects.</summary>
/// <param name="Id">The report.</param>
public sealed record ApproveExpenseReportCommand(Guid Id) : ICommand<ExpenseReportDto>, ITransactionalRequest;
