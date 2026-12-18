// <copyright file="RejectExpenseReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Sends a submitted expense report back to the employee.</summary>
public sealed record RejectExpenseReportCommand : ICommand<ExpenseReportDto>
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Reason { get; init; }
}
