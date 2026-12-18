// <copyright file="SaveExpenseReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Writes an expense report with all its lines: creates it, or replaces the lines of one the employee may still change.</summary>
public sealed record SaveExpenseReportCommand : ICommand<ExpenseReportDto>
{
    /// <summary>Gets the report to change; none to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets whether the lines were sent.</summary>
    public Optional<bool?> HasItems { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ExpenseLineInput> Items { get; init; } = [];
}
